using OpenCvSharp;
using System;
using System.IO;
using System.Windows.Forms;

namespace AIPESAS.FaceRecognition
{
    public class FaceDetector : IDisposable
    {
        private CascadeClassifier _cascade;
        private readonly string _cascadePath;

        public static readonly Scalar CvRed = new Scalar(35, 27, 227);   // #E31B23 (BGR)
        public static readonly Scalar CvGold = new Scalar(55, 175, 212); // #D4AF37 (BGR)

        public bool IsLoaded => _cascade != null && !_cascade.Empty();

        public FaceDetector()
        {
            _cascadePath = FindCascadeFile();
            if (File.Exists(_cascadePath))
            {
                try
                {
                    _cascade = new CascadeClassifier(_cascadePath);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error loading CascadeClassifier: " + ex.Message);
                }
            }
        }

        private string FindCascadeFile()
        {
            string fileName = "haarcascade_frontalface_default.xml";
            string asmDir = "";
            try { asmDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location); } catch { }

            string[] searchPaths = new string[]
            {
                Path.Combine(asmDir, fileName),
                Path.Combine(asmDir, "Assets", fileName),
                Path.Combine(asmDir, "..", "..", "Assets", fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", fileName),
                Path.Combine(Application.StartupPath, fileName),
                Path.Combine(Application.StartupPath, "Assets", fileName)
            };

            foreach (var path in searchPaths)
            {
                if (File.Exists(path)) return Path.GetFullPath(path);
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        public Rect[] DetectFaces(Mat frame, double scaleFactor = 1.15, int minNeighbors = 4, Size? minSize = null)
        {
            if (_cascade == null || _cascade.Empty() || frame == null || frame.Empty())
            {
                return new Rect[0];
            }

            using (Mat gray = new Mat())
            {
                if (frame.Channels() == 3)
                    Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
                else
                    frame.CopyTo(gray);

                Cv2.EqualizeHist(gray, gray);

                Size minFaceSize = minSize ?? new Size(60, 60);
                return _cascade.DetectMultiScale(
                    gray,
                    scaleFactor,
                    minNeighbors,
                    HaarDetectionTypes.ScaleImage,
                    minFaceSize);
            }
        }

        public Mat ExtractNormalizedFace(Mat frame, Rect faceRect, int targetSize = 200)
        {
            if (frame == null || frame.Empty()) return null;

            // Ensure rect stays within frame boundaries
            int x = Math.Max(0, faceRect.X);
            int y = Math.Max(0, faceRect.Y);
            int width = Math.Min(faceRect.Width, frame.Width - x);
            int height = Math.Min(faceRect.Height, frame.Height - y);

            if (width <= 0 || height <= 0) return null;

            Rect boundedRect = new Rect(x, y, width, height);

            using (Mat cropped = new Mat(frame, boundedRect))
            using (Mat gray = new Mat())
            {
                if (cropped.Channels() == 3)
                    Cv2.CvtColor(cropped, gray, ColorConversionCodes.BGR2GRAY);
                else
                    cropped.CopyTo(gray);

                Mat normalized = new Mat();
                Cv2.Resize(gray, normalized, new Size(targetSize, targetSize));
                Cv2.EqualizeHist(normalized, normalized);

                return normalized;
            }
        }

        public void DrawFaceBox(Mat frame, Rect face, Scalar color, string label = null)
        {
            if (frame == null || frame.Empty()) return;

            // Stylish corner bracket indicators
            int len = Math.Min(20, Math.Min(face.Width, face.Height) / 4);
            int thickness = 2;

            // Corners: Top-Left
            Cv2.Line(frame, new Point(face.X, face.Y), new Point(face.X + len, face.Y), color, thickness);
            Cv2.Line(frame, new Point(face.X, face.Y), new Point(face.X, face.Y + len), color, thickness);

            // Top-Right
            Cv2.Line(frame, new Point(face.X + face.Width, face.Y), new Point(face.X + face.Width - len, face.Y), color, thickness);
            Cv2.Line(frame, new Point(face.X + face.Width, face.Y), new Point(face.X + face.Width, face.Y + len), color, thickness);

            // Bottom-Left
            Cv2.Line(frame, new Point(face.X, face.Y + face.Height), new Point(face.X + len, face.Y + face.Height), color, thickness);
            Cv2.Line(frame, new Point(face.X, face.Y + face.Height), new Point(face.X, face.Y + face.Height - len), color, thickness);

            // Bottom-Right
            Cv2.Line(frame, new Point(face.X + face.Width, face.Y + face.Height), new Point(face.X + face.Width - len, face.Y + face.Height), color, thickness);
            Cv2.Line(frame, new Point(face.X + face.Width, face.Y + face.Height), new Point(face.X + face.Width, face.Y + face.Height - len), color, thickness);

            // Optional subtle full rectangle
            Cv2.Rectangle(frame, face, color, 1, LineTypes.AntiAlias);

            if (!string.IsNullOrEmpty(label))
            {
                int baseline = 0;
                Size textSize = Cv2.GetTextSize(label, HersheyFonts.HersheySimplex, 0.55, 1, out baseline);
                Point textOrigin = new Point(face.X, Math.Max(20, face.Y - 8));

                // Background tag behind text
                Rect tagRect = new Rect(textOrigin.X, textOrigin.Y - textSize.Height - 4, textSize.Width + 8, textSize.Height + 8);
                Cv2.Rectangle(frame, tagRect, Scalar.Black, -1);
                Cv2.PutText(frame, label, new Point(textOrigin.X + 4, textOrigin.Y), HersheyFonts.HersheySimplex, 0.55, color, 1, LineTypes.AntiAlias);
            }
        }

        public void Dispose()
        {
            if (_cascade != null)
            {
                _cascade.Dispose();
                _cascade = null;
            }
        }
    }
}
