using AIPESAS.Database;
using AIPESAS.Helpers;
using MySql.Data.MySqlClient;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace AIPESAS.FaceRecognition
{
    public partial class FaceCapture : Form
    {
        private VideoCapture _capture;
        private Mat _currentFrame = new Mat();
        private Timer _cameraTimer;
        private FaceDetector _detector;

        // UI Controls
        private PictureBox picCameraFeed;
        private PictureBox picCroppedFace;
        private Label lblCameraStatus;
        private Button btnStartCamera;
        private Button btnStopCamera;
        private Button btnCaptureSample;
        private Button btnSaveProfile;
        private TextBox txtEmpCode;
        private TextBox txtEmpName;
        private TextBox txtDepartment;
        private Label lblSampleCounter;
        private DataGridView dgvEnrolledHistory;

        // Captured samples buffer
        private List<Mat> _capturedSamples = new List<Mat>();
        private readonly Database.Database _db = new Database.Database();

        public FaceCapture()
        {
            InitializeComponent();
            UIHelper.ApplyWindowStyle(this, "Face Enrollment Studio - Smart Attendance System");

            _detector = new FaceDetector();

            _cameraTimer = new Timer { Interval = 33 }; // ~30 fps
            _cameraTimer.Tick += CameraTimer_Tick;
        }

        public void SetTargetEmployee(string code, string name, string dept)
        {
            if (txtEmpCode != null) txtEmpCode.Text = code;
            if (txtEmpName != null) txtEmpName.Text = name;
            if (txtDepartment != null) txtDepartment.Text = dept;
        }

        private void FaceCapture_Load(object sender, EventArgs e)
        {
            BuildUI();
            LoadEnrolledHistory();
            StartCamera();
        }

        private void BuildUI()
        {
            Panel content;
            NavigationHelper.SetupFormShell(
                this,
                "FaceCapture",
                "Biometric Face Enrollment Studio",
                "Face Recognition / Multi-Sample Profile Registration",
                out content);

            content.Padding = new Padding(24, 18, 24, 18);

            // ============================================================
            // LEFT PANEL: LIVE CAMERA FEED (510px)
            // ============================================================
            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 510,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(16, 14, 16, 14)
            };
            UIHelper.ApplyCardStyle(leftPanel);
            content.Controls.Add(leftPanel);

            Label lblCamTitle = new Label
            {
                Text = "◉   Live Camera Stream (Face Detection)",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(16, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            leftPanel.Controls.Add(lblCamTitle);

            lblCameraStatus = new Label
            {
                Text = "● Initializing Camera...",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                Location = new Point(330, 14),
                AutoSize = true,
                UseMnemonic = false
            };
            leftPanel.Controls.Add(lblCameraStatus);

            picCameraFeed = new PictureBox
            {
                Location = new Point(16, 40),
                Size = new Size(476, 357),
                BackColor = Color.Black,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(picCameraFeed);

            // Camera Controls Bar
            Panel camBar = new Panel
            {
                Location = new Point(16, 406),
                Size = new Size(476, 42)
            };

            btnStartCamera = new Button { Text = "▶ Start", Size = new Size(100, 34), Location = new Point(0, 4), UseMnemonic = false };
            UIHelper.ApplyButtonStyle(btnStartCamera, AppTheme.MilanRed);
            btnStartCamera.Click += (s, e) => StartCamera();

            btnStopCamera = new Button { Text = "Stop", Size = new Size(85, 34), Location = new Point(108, 4), UseMnemonic = false };
            UIHelper.ApplySecondaryButtonStyle(btnStopCamera);
            btnStopCamera.Click += (s, e) => StopCamera();

            btnCaptureSample = new Button { Text = "◉   Capture Face Sample", Size = new Size(265, 34), Location = new Point(201, 4), UseMnemonic = false };
            UIHelper.ApplyGoldButtonStyle(btnCaptureSample);
            btnCaptureSample.Click += BtnCaptureSample_Click;

            camBar.Controls.AddRange(new Control[] { btnStartCamera, btnStopCamera, btnCaptureSample });
            leftPanel.Controls.Add(camBar);

            // Instruction Card on bottom of left
            Panel infoCard = new Panel
            {
                Location = new Point(16, 458),
                Size = new Size(476, 175),
                BackColor = AppTheme.SecondaryBg,
                Padding = new Padding(12)
            };
            UIHelper.ApplyCardStyle(infoCard);

            Label lblHelpTitle = new Label
            {
                Text = "★   Enrollment Best Practices:",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                Location = new Point(14, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            infoCard.Controls.Add(lblHelpTitle);

            Label lblHelpBody = new Label
            {
                Text = "• Look directly at the camera with clear, even lighting.\n" +
                       "• Capture 3 to 5 samples (straight, slight left, slight right, smiling).\n" +
                       "• Multiple samples dramatically increase recognition accuracy.\n" +
                       "• Click 'Save & Retrain Model' when ready to compile the biometric vector.",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(14, 38),
                Size = new Size(448, 115),
                UseMnemonic = false
            };
            infoCard.Controls.Add(lblHelpBody);
            leftPanel.Controls.Add(infoCard);

            // ============================================================
            // RIGHT PANEL: METADATA & ENROLLED LIST
            // ============================================================
            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(16, 14, 16, 14),
                Margin = new Padding(18, 0, 0, 0)
            };
            UIHelper.ApplyCardStyle(rightPanel);

            // Spacer between left and right
            Panel midSpacer = new Panel { Dock = DockStyle.Left, Width = 18, BackColor = Color.Transparent };
            content.Controls.Add(midSpacer);
            content.Controls.Add(rightPanel);
            rightPanel.BringToFront();

            Label lblRegTitle = new Label
            {
                Text = "◆   Employee Profile Enrollment",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(16, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            rightPanel.Controls.Add(lblRegTitle);

            // Crop thumbnail preview
            picCroppedFace = new PictureBox
            {
                Location = new Point(16, 40),
                Size = new Size(110, 110),
                BackColor = AppTheme.SecondaryBg,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            rightPanel.Controls.Add(picCroppedFace);

            // Form inputs on right of thumbnail
            int fY = 40;
            Label l1 = new Label { Text = "EMPLOYEE CODE *", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(142, fY), AutoSize = true, UseMnemonic = false };
            txtEmpCode = new TextBox { Location = new Point(142, fY + 18), Size = new Size(270, 26) };
            UIHelper.ApplyInputStyle(txtEmpCode);
            fY += 48;

            Label l2 = new Label { Text = "FULL NAME", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(142, fY), AutoSize = true, UseMnemonic = false };
            txtEmpName = new TextBox { Location = new Point(142, fY + 18), Size = new Size(270, 26) };
            UIHelper.ApplyInputStyle(txtEmpName);
            fY += 48;

            Label l3 = new Label { Text = "DEPARTMENT", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(142, fY), AutoSize = true, UseMnemonic = false };
            txtDepartment = new TextBox { Location = new Point(142, fY + 18), Size = new Size(270, 26) };
            UIHelper.ApplyInputStyle(txtDepartment);

            rightPanel.Controls.AddRange(new Control[] { l1, txtEmpCode, l2, txtEmpName, l3, txtDepartment });

            // Sample counter & Actions
            lblSampleCounter = new Label
            {
                Text = "Samples Captured: 0 / 5",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                Location = new Point(16, 175),
                AutoSize = true,
                UseMnemonic = false
            };
            rightPanel.Controls.Add(lblSampleCounter);

            btnSaveProfile = new Button
            {
                Text = "★   Save & Retrain AI Model",
                Location = new Point(16, 206),
                Size = new Size(230, 38),
                Font = AppTheme.DisplayButton,
                UseMnemonic = false
            };
            UIHelper.ApplyButtonStyle(btnSaveProfile, AppTheme.MilanRed);
            btnSaveProfile.Click += BtnSaveProfile_Click;

            Button btnClearSamples = new Button
            {
                Text = "⟳   Reset Samples",
                Location = new Point(256, 206),
                Size = new Size(140, 38),
                Font = AppTheme.DisplayButton,
                UseMnemonic = false
            };
            UIHelper.ApplySecondaryButtonStyle(btnClearSamples);
            btnClearSamples.Click += (s, e) => ResetSamples();

            rightPanel.Controls.AddRange(new Control[] { btnSaveProfile, btnClearSamples });

            // History DataGridView
            Label lblHist = new Label
            {
                Text = "Enrolled Biometric Database Records:",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(16, 258),
                AutoSize = true,
                UseMnemonic = false
            };
            rightPanel.Controls.Add(lblHist);

            dgvEnrolledHistory = new DataGridView
            {
                Location = new Point(16, 282),
                Size = new Size(rightPanel.Width - 32, rightPanel.Height - 298),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            UIHelper.ApplyDataGridStyle(dgvEnrolledHistory);
            dgvEnrolledHistory.CellClick += DgvEnrolledHistory_CellClick;

            rightPanel.Controls.Add(dgvEnrolledHistory);
        }

        private void StartCamera()
        {
            try
            {
                if (_capture == null)
                {
                    _capture = new VideoCapture(0);
                    if (!_capture.IsOpened())
                    {
                        lblCameraStatus.Text = "● Camera Offline (No Device)";
                        lblCameraStatus.ForeColor = AppTheme.StatusAbsent;
                        return;
                    }
                }

                _cameraTimer.Start();
                lblCameraStatus.Text = "● Camera Online (Ready)";
                lblCameraStatus.ForeColor = AppTheme.StatusPresent;
            }
            catch (Exception ex)
            {
                lblCameraStatus.Text = "● Camera Error";
                lblCameraStatus.ForeColor = AppTheme.StatusAbsent;
                MessageBox.Show("Unable to access webcam: " + ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopCamera()
        {
            try
            {
                if (_cameraTimer != null) _cameraTimer.Stop();

                if (_capture != null)
                {
                    _capture.Release();
                    _capture.Dispose();
                    _capture = null;
                }

                picCameraFeed.Image = null;
                lblCameraStatus.Text = "● Camera Stopped";
                lblCameraStatus.ForeColor = AppTheme.TextMuted;
            }
            catch { }
        }

        private void CameraTimer_Tick(object sender, EventArgs e)
        {
            if (_capture == null || !_capture.IsOpened()) return;

            _capture.Read(_currentFrame);
            if (_currentFrame == null || _currentFrame.Empty()) return;

            using (Mat display = _currentFrame.Clone())
            {
                // Detect faces
                Rect[] faces = _detector.DetectFaces(display);

                foreach (Rect face in faces)
                {
                    _detector.DrawFaceBox(display, face, FaceDetector.CvGold, "Face Detected");
                }

                // Render to PictureBox
                Bitmap oldBmp = picCameraFeed.Image as Bitmap;
                picCameraFeed.Image = BitmapConverter.ToBitmap(display);
                if (oldBmp != null) oldBmp.Dispose();
            }
        }

        private void BtnCaptureSample_Click(object sender, EventArgs e)
        {
            if (_currentFrame == null || _currentFrame.Empty())
            {
                MessageBox.Show("Please ensure camera is running.", "Capture", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Rect[] faces = _detector.DetectFaces(_currentFrame);
            if (faces.Length == 0)
            {
                SoundHelper.PlayWarning();
                MessageBox.Show("No face detected in camera stream! Please look directly at the webcam.", "Face Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Extract normalized 200x200 grayscale crop
            Mat faceSample = _detector.ExtractNormalizedFace(_currentFrame, faces[0], 200);
            if (faceSample != null)
            {
                _capturedSamples.Add(faceSample);

                Bitmap oldCrop = picCroppedFace.Image as Bitmap;
                picCroppedFace.Image = BitmapConverter.ToBitmap(faceSample);
                if (oldCrop != null) oldCrop.Dispose();

                SoundHelper.PlaySuccess();
                lblSampleCounter.Text = $"Samples Captured: {_capturedSamples.Count} / 5";
            }
        }

        private void BtnSaveProfile_Click(object sender, EventArgs e)
        {
            string code = txtEmpCode.Text.Trim();
            string name = txtEmpName.Text.Trim();
            string dept = txtDepartment.Text.Trim();

            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter or select an Employee Code.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_capturedSamples.Count == 0)
            {
                MessageBox.Show("Please capture at least 1 face sample first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                // 1. Save samples to Dataset/{EmployeeCode}/
                string empFolder = Path.Combine(FaceTrainer.DatasetDirectory, code);
                if (!Directory.Exists(empFolder)) Directory.CreateDirectory(empFolder);

                string primaryImagePath = "";

                for (int i = 0; i < _capturedSamples.Count; i++)
                {
                    string filePath = Path.Combine(empFolder, $"{code}_{i + 1}_{DateTime.Now.Ticks}.jpg");
                    Cv2.ImWrite(filePath, _capturedSamples[i]);
                    if (i == 0) primaryImagePath = filePath;
                }

                // Also copy to legacy Faces/ for compatibility
                string legacyDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Faces");
                if (!Directory.Exists(legacyDir)) Directory.CreateDirectory(legacyDir);
                if (!string.IsNullOrEmpty(primaryImagePath))
                {
                    File.Copy(primaryImagePath, Path.Combine(legacyDir, code + ".jpg"), true);
                }

                // 2. Insert into FaceImages table
                string insertSql = @"INSERT INTO FaceImages 
                                     (EmployeeID, EmployeeName, Department, ImagePath, CaptureDate) 
                                     VALUES 
                                     (@id, @name, @dept, @path, NOW())";

                _db.ExecuteNonQuery(insertSql,
                    new MySqlParameter("@id", code),
                    new MySqlParameter("@name", name),
                    new MySqlParameter("@dept", dept),
                    new MySqlParameter("@path", primaryImagePath));

                // 3. Train LBPH Model
                FaceTrainer trainer = new FaceTrainer();
                int empCount, sampleCount;
                string trainErr;
                trainer.TrainModel(out empCount, out sampleCount, out trainErr);

                SoundHelper.PlaySuccess();
                MessageBox.Show(
                    $"Face biometrics enrolled successfully for '{code}'!\n\n" +
                    $"• Captured Samples: {_capturedSamples.Count}\n" +
                    $"• Model Retrained: {empCount} employees in AI database.\n\n" +
                    $"This employee can now punch attendance at the Face Recognition Kiosk.",
                    "Enrollment Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ResetSamples();
                LoadEnrolledHistory();
            }
            catch (Exception ex)
            {
                SoundHelper.PlayError();
                MessageBox.Show("Error saving enrollment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void ResetSamples()
        {
            foreach (var s in _capturedSamples) s.Dispose();
            _capturedSamples.Clear();
            picCroppedFace.Image = null;
            lblSampleCounter.Text = "Samples Captured: 0 / 5";
        }

        private void LoadEnrolledHistory()
        {
            try
            {
                string query = @"SELECT 
                                    FaceID,
                                    EmployeeID AS EmployeeCode, 
                                    EmployeeName, 
                                    Department, 
                                    CaptureDate,
                                    ImagePath
                                 FROM FaceImages 
                                 ORDER BY CaptureDate DESC";

                DataTable dt = _db.GetData(query);
                dgvEnrolledHistory.DataSource = dt;

                if (dgvEnrolledHistory.Columns.Contains("FaceID"))
                    dgvEnrolledHistory.Columns["FaceID"].Visible = false;

                if (dgvEnrolledHistory.Columns.Contains("ImagePath"))
                    dgvEnrolledHistory.Columns["ImagePath"].Visible = false;
            }
            catch { }
        }

        private void DgvEnrolledHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEnrolledHistory.Rows[e.RowIndex];
                txtEmpCode.Text = row.Cells["EmployeeCode"].Value?.ToString() ?? "";
                txtEmpName.Text = row.Cells["EmployeeName"].Value?.ToString() ?? "";
                txtDepartment.Text = row.Cells["Department"].Value?.ToString() ?? "";

                string imgPath = row.Cells["ImagePath"].Value?.ToString();
                if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                {
                    using (var fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
                    {
                        Bitmap old = picCroppedFace.Image as Bitmap;
                        picCroppedFace.Image = Image.FromStream(fs);
                        if (old != null) old.Dispose();
                    }
                }
            }
        }

        private void FaceCapture_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
            if (_detector != null)
            {
                _detector.Dispose();
                _detector = null;
            }
            ResetSamples();
        }
    }
}
