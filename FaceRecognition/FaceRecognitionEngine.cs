using OpenCvSharp;
using OpenCvSharp.Face;
using System;
using System.Collections.Generic;
using System.IO;

namespace AIPESAS.FaceRecognition
{
    public class FaceRecognitionEngine : IDisposable
    {
        private LBPHFaceRecognizer _recognizer;
        private Dictionary<int, string> _labelMap = new Dictionary<int, string>();
        private readonly object _lock = new object();

        public bool IsModelLoaded { get; private set; }
        public int EnrolledPersonCount => _labelMap != null ? _labelMap.Count : 0;

        public FaceRecognitionEngine()
        {
            LoadModel();
        }

        public bool LoadModel()
        {
            lock (_lock)
            {
                IsModelLoaded = false;
                try
                {
                    string modelPath = FaceTrainer.ModelFilePath;
                    if (File.Exists(modelPath) && new FileInfo(modelPath).Length > 0)
                    {
                        if (_recognizer != null)
                        {
                            _recognizer.Dispose();
                            _recognizer = null;
                        }

                        _recognizer = LBPHFaceRecognizer.Create();
                        _recognizer.Read(modelPath);
                        _labelMap = FaceTrainer.LoadLabelMap();
                        IsModelLoaded = _labelMap != null && _labelMap.Count > 0;
                        return IsModelLoaded;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error loading face model: " + ex.Message);
                    IsModelLoaded = false;
                }
                return false;
            }
        }

        public bool Predict(Mat normalizedFace, out string employeeCode, out double confidencePercent, out double distance)
        {
            employeeCode = null;
            confidencePercent = 0.0;
            distance = 999.0;

            if (!IsModelLoaded || _recognizer == null || normalizedFace == null || normalizedFace.Empty())
            {
                return false;
            }

            lock (_lock)
            {
                try
                {
                    int predictedLabel = -1;
                    double dist = 0.0;

                    _recognizer.Predict(normalizedFace, out predictedLabel, out dist);
                    distance = dist;

                    // LBPH Distance scoring:
                    // 0.0 = perfect match
                    // < 50 = very high confidence
                    // 50 - 75 = acceptable match
                    // > 78 = unknown face
                    double confidence = Math.Max(0.0, Math.Min(100.0, 100.0 - (dist * 0.75)));
                    confidencePercent = Math.Round(confidence, 1);

                    if (predictedLabel >= 0 && _labelMap.ContainsKey(predictedLabel))
                    {
                        employeeCode = _labelMap[predictedLabel];
                        // Consider match valid if distance < 75.0 (confidence > 43%)
                        return dist <= 75.0;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Prediction error: " + ex.Message);
                }
            }

            return false;
        }

        public void Dispose()
        {
            lock (_lock)
            {
                if (_recognizer != null)
                {
                    _recognizer.Dispose();
                    _recognizer = null;
                }
                IsModelLoaded = false;
            }
        }
    }
}
