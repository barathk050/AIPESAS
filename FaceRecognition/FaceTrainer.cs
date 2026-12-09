using Newtonsoft.Json;
using OpenCvSharp;
using OpenCvSharp.Face;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AIPESAS.FaceRecognition
{
    public class FaceTrainer
    {
        private static string AppRoot
        {
            get
            {
                try
                {
                    string asm = System.Reflection.Assembly.GetExecutingAssembly().Location;
                    if (!string.IsNullOrEmpty(asm)) return Path.GetDirectoryName(asm);
                }
                catch { }

                try
                {
                    if (!string.IsNullOrEmpty(Application.StartupPath)) return Application.StartupPath;
                }
                catch { }

                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        public static string DatasetDirectory
        {
            get
            {
                try
                {
                    string projectRoot = Path.GetFullPath(Path.Combine(AppRoot, "..", "..", "Dataset"));
                    if (Directory.Exists(projectRoot)) return projectRoot;
                }
                catch { }

                string dir = Path.Combine(AppRoot, "Dataset");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return dir;
            }
        }

        public static string TrainedModelDirectory
        {
            get
            {
                try
                {
                    string projectRoot = Path.GetFullPath(Path.Combine(AppRoot, "..", "..", "TrainedModel"));
                    if (Directory.Exists(projectRoot)) return projectRoot;
                }
                catch { }

                string dir = Path.Combine(AppRoot, "TrainedModel");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return dir;
            }
        }

        public static string ModelFilePath => Path.Combine(TrainedModelDirectory, "trained_model.yml");
        public static string LabelMapFilePath => Path.Combine(TrainedModelDirectory, "label_map.json");

        public bool TrainModel(out int trainedEmployeesCount, out int totalSampleCount, out string errorMessage)
        {
            trainedEmployeesCount = 0;
            totalSampleCount = 0;
            errorMessage = string.Empty;

            try
            {
                List<Mat> faceImages = new List<Mat>();
                List<int> faceLabels = new List<int>();
                Dictionary<int, string> labelMap = new Dictionary<int, string>();

                string datasetDir = DatasetDirectory;
                string[] employeeDirs = Directory.GetDirectories(datasetDir);

                // Also check for flat images in dataset or "Faces" folder (backwards compatibility)
                int currentLabel = 1;

                foreach (string empDir in employeeDirs)
                {
                    string empCode = Path.GetFileName(empDir);
                    string[] imageFiles = Directory.GetFiles(empDir, "*.*");

                    int samplesForThisEmployee = 0;
                    foreach (string imgFile in imageFiles)
                    {
                        string ext = Path.GetExtension(imgFile).ToLower();
                        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp")
                            continue;

                        Mat img = Cv2.ImRead(imgFile, ImreadModes.Grayscale);
                        if (img != null && !img.Empty())
                        {
                            if (img.Width != 200 || img.Height != 200)
                            {
                                Mat resized = new Mat();
                                Cv2.Resize(img, resized, new Size(200, 200));
                                img.Dispose();
                                img = resized;
                            }
                            Cv2.EqualizeHist(img, img);

                            faceImages.Add(img);
                            faceLabels.Add(currentLabel);
                            samplesForThisEmployee++;
                        }
                    }

                    if (samplesForThisEmployee > 0)
                    {
                        labelMap[currentLabel] = empCode;
                        currentLabel++;
                    }
                }

                // Check "Faces" directory for any legacy images
                string legacyFacesDir = Path.Combine(AppRoot, "Faces");
                if (Directory.Exists(legacyFacesDir))
                {
                    string[] legacyImages = Directory.GetFiles(legacyFacesDir, "*.*");
                    foreach (string legacyImg in legacyImages)
                    {
                        string empCode = Path.GetFileNameWithoutExtension(legacyImg);
                        if (labelMap.ContainsValue(empCode)) continue; // Already added

                        Mat img = Cv2.ImRead(legacyImg, ImreadModes.Grayscale);
                        if (img != null && !img.Empty())
                        {
                            if (img.Width != 200 || img.Height != 200)
                            {
                                Mat resized = new Mat();
                                Cv2.Resize(img, resized, new Size(200, 200));
                                img.Dispose();
                                img = resized;
                            }
                            Cv2.EqualizeHist(img, img);

                            faceImages.Add(img);
                            faceLabels.Add(currentLabel);
                            labelMap[currentLabel] = empCode;
                            currentLabel++;
                        }
                    }
                }

                if (faceImages.Count == 0)
                {
                    errorMessage = "No face image samples found in Dataset folder. Please capture employee faces first.";
                    return false;
                }

                // Train LBPH Recognizer
                using (var recognizer = LBPHFaceRecognizer.Create(radius: 1, neighbors: 8, gridX: 8, gridY: 8, threshold: 100.0))
                {
                    recognizer.Train(faceImages, faceLabels.ToArray());
                    recognizer.Write(ModelFilePath);
                }

                // Save Label Map JSON
                string json = JsonConvert.SerializeObject(labelMap, Formatting.Indented);
                File.WriteAllText(LabelMapFilePath, json);

                try
                {
                    string binModel = Path.GetFullPath(Path.Combine(AppRoot, "TrainedModel", "trained_model.yml"));
                    if (!string.Equals(Path.GetFullPath(ModelFilePath), binModel, StringComparison.OrdinalIgnoreCase))
                    {
                        string binDir = Path.GetDirectoryName(binModel);
                        if (!Directory.Exists(binDir)) Directory.CreateDirectory(binDir);
                        File.Copy(ModelFilePath, binModel, true);
                        File.Copy(LabelMapFilePath, Path.Combine(binDir, "label_map.json"), true);
                    }
                }
                catch { }

                // Cleanup memory
                foreach (var img in faceImages)
                {
                    img.Dispose();
                }

                trainedEmployeesCount = labelMap.Count;
                totalSampleCount = faceLabels.Count;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Training Error: " + ex.Message;
                return false;
            }
        }

        public static Dictionary<int, string> LoadLabelMap()
        {
            if (File.Exists(LabelMapFilePath))
            {
                try
                {
                    string json = File.ReadAllText(LabelMapFilePath);
                    return JsonConvert.DeserializeObject<Dictionary<int, string>>(json) ?? new Dictionary<int, string>();
                }
                catch { }
            }
            return new Dictionary<int, string>();
        }
    }
}
