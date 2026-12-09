using AIPESAS.Database;
using AIPESAS.Helpers;
using AIPESAS.Models;
using AIPESAS.Services;
using MySql.Data.MySqlClient;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace AIPESAS.FaceRecognition
{
    public partial class FaceRecognizer : Form
    {
        private VideoCapture _capture;
        private Mat _frame = new Mat();
        private Timer _cameraTimer;
        private FaceDetector _detector;
        private FaceRecognitionEngine _recEngine;

        // UI Controls
        private PictureBox picCamera;
        private PictureBox picRecognizedFace;
        private Label lblCameraStatus;
        private Label lblKioskStatus;
        private Label lblEmpCodeVal;
        private Label lblEmpNameVal;
        private Label lblDepartmentVal;
        private Label lblConfidenceVal;
        private Label lblAttendanceMessage;
        private DataGridView dgvRecognitionHistory;
        private CheckBox chkAutoMarkAttendance;

        private readonly AttendanceService _attService = new AttendanceService();
        private readonly EmployeeService _empService = new EmployeeService();
        private readonly Database.Database _db = new Database.Database();

        // Anti-spam scan cooldown tracker
        private DateTime _lastScanTime = DateTime.MinValue;
        private string _lastRecognizedCode = string.Empty;

        public FaceRecognizer()
        {
            InitializeComponent();
            UIHelper.ApplyWindowStyle(this, "AI Face Recognition Attendance Kiosk - Smart Attendance System");

            _detector = new FaceDetector();
            _recEngine = new FaceRecognitionEngine();

            _cameraTimer = new Timer { Interval = 33 }; // ~30 FPS
            _cameraTimer.Tick += CameraTimer_Tick;
        }

        private void FaceRecognizer_Load(object sender, EventArgs e)
        {
            BuildUI();
            LoadRecognitionHistory();
            StartCamera();
        }

        private void BuildUI()
        {
            Panel content;
            NavigationHelper.SetupFormShell(
                this,
                "FaceRecognition",
                "AI Facial Biometric Attendance Station",
                "Face Recognition / Live Automated Verification",
                out content);

            content.Padding = new Padding(24, 18, 24, 18);

            // ============================================================
            // LEFT PANEL: LIVE CAMERA STREAM (510px)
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
                Text = "◎   Live Facial Biometric Scanner",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(16, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            leftPanel.Controls.Add(lblCamTitle);

            lblCameraStatus = new Label
            {
                Text = "● Ready",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                Location = new Point(360, 14),
                AutoSize = true,
                UseMnemonic = false
            };
            leftPanel.Controls.Add(lblCameraStatus);

            picCamera = new PictureBox
            {
                Location = new Point(16, 40),
                Size = new Size(476, 357),
                BackColor = Color.Black,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(picCamera);

            // Controls Bar
            Panel bar = new Panel
            {
                Location = new Point(16, 406),
                Size = new Size(476, 42),
                BackColor = Color.Transparent
            };

            Button btnToggleCam = new Button
            {
                Text = "Pause / Play",
                Size = new Size(120, 34),
                Location = new Point(0, 4),
                UseMnemonic = false
            };
            UIHelper.ApplySecondaryButtonStyle(btnToggleCam);
            btnToggleCam.Click += (s, e) =>
            {
                if (_cameraTimer.Enabled) StopCamera(); else StartCamera();
            };

            Button btnManualRecognize = new Button
            {
                Text = "Scan & Recognize",
                Size = new Size(170, 34),
                Location = new Point(128, 4),
                UseMnemonic = false
            };
            UIHelper.ApplyButtonStyle(btnManualRecognize, AppTheme.MilanRed);
            btnManualRecognize.Click += (s, e) => PerformFaceRecognition(manualTrigger: true);

            chkAutoMarkAttendance = new CheckBox
            {
                Text = "Auto-Mark Attendance",
                Location = new Point(306, 11),
                Font = AppTheme.BodyBold,
                ForeColor = Color.White,
                Checked = true,
                AutoSize = true
            };

            bar.Controls.AddRange(new Control[] { btnToggleCam, btnManualRecognize, chkAutoMarkAttendance });
            leftPanel.Controls.Add(bar);

            // Banner for recognition result
            Panel banner = new Panel
            {
                Location = new Point(16, 458),
                Size = new Size(476, 175),
                BackColor = AppTheme.SecondaryBg,
                Padding = new Padding(12)
            };
            UIHelper.ApplyCardStyle(banner);

            lblKioskStatus = new Label
            {
                Text = "STANDBY: Looking for registered employee...",
                Font = AppTheme.BodyBold,
                ForeColor = AppTheme.Gold,
                Location = new Point(14, 12),
                AutoSize = true
            };
            banner.Controls.Add(lblKioskStatus);

            lblAttendanceMessage = new Label
            {
                Text = "Please position your face squarely in front of the camera.",
                Font = AppTheme.BodyRegular,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(14, 40),
                Size = new Size(448, 55)
            };
            banner.Controls.Add(lblAttendanceMessage);

            Button btnEnrollLink = new Button
            {
                Text = "+   New Employee? Enroll Face Here",
                Location = new Point(14, 110),
                Size = new Size(280, 34),
                UseMnemonic = false
            };
            UIHelper.ApplySecondaryButtonStyle(btnEnrollLink);
            btnEnrollLink.Click += (s, e) => NavigationHelper.NavigateTo(this, "facecapture");
            banner.Controls.Add(btnEnrollLink);

            leftPanel.Controls.Add(banner);

            // ============================================================
            // RIGHT PANEL: VERIFIED PROFILE CARD & LOGS
            // ============================================================
            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(16, 14, 16, 14),
                Margin = new Padding(18, 0, 0, 0)
            };
            UIHelper.ApplyCardStyle(rightPanel);

            // Spacer
            Panel midSpacer = new Panel { Dock = DockStyle.Left, Width = 18, BackColor = Color.Transparent };
            content.Controls.Add(midSpacer);
            content.Controls.Add(rightPanel);
            rightPanel.BringToFront();

            Label lblIdTitle = new Label
            {
                Text = "✓   Recognized Identity Verification",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(16, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            rightPanel.Controls.Add(lblIdTitle);

            // Profile Container
            Panel profBox = new Panel
            {
                Location = new Point(16, 40),
                Size = new Size(rightPanel.Width - 32, 165),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.SecondaryBg,
                Padding = new Padding(14)
            };
            UIHelper.ApplyCardStyle(profBox);

            picRecognizedFace = new PictureBox
            {
                Location = new Point(14, 18),
                Size = new Size(125, 125),
                BackColor = AppTheme.CardBg,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            profBox.Controls.Add(picRecognizedFace);

            int infoX = 150;
            int infoY = 16;

            Label l1 = new Label { Text = "EMPLOYEE CODE:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(infoX, infoY), AutoSize = true, UseMnemonic = false };
            lblEmpCodeVal = new Label { Text = "---", Font = AppTheme.DisplaySubheader, ForeColor = Color.White, Location = new Point(infoX + 130, infoY - 2), AutoSize = true, UseMnemonic = false };
            infoY += 30;

            Label l2 = new Label { Text = "EMPLOYEE NAME:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(infoX, infoY), AutoSize = true, UseMnemonic = false };
            lblEmpNameVal = new Label { Text = "---", Font = AppTheme.DisplaySubheader, ForeColor = Color.White, Location = new Point(infoX + 130, infoY - 2), AutoSize = true, UseMnemonic = false };
            infoY += 30;

            Label l3 = new Label { Text = "DEPARTMENT:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(infoX, infoY), AutoSize = true, UseMnemonic = false };
            lblDepartmentVal = new Label { Text = "---", Font = AppTheme.DisplaySubheader, ForeColor = Color.White, Location = new Point(infoX + 130, infoY - 2), AutoSize = true, UseMnemonic = false };
            infoY += 30;

            Label l4 = new Label { Text = "AI CONFIDENCE:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(infoX, infoY), AutoSize = true, UseMnemonic = false };
            lblConfidenceVal = new Label { Text = "---", Font = AppTheme.DisplayStatNumber, ForeColor = AppTheme.Gold, Location = new Point(infoX + 130, infoY - 8), AutoSize = true, UseMnemonic = false };

            profBox.Controls.AddRange(new Control[] { l1, lblEmpCodeVal, l2, lblEmpNameVal, l3, lblDepartmentVal, l4, lblConfidenceVal });
            rightPanel.Controls.Add(profBox);

            // Recognition Log Table
            Label lblHistHeader = new Label
            {
                Text = "Live Recognition Activity History (Audit Trail):",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(16, 218),
                AutoSize = true,
                UseMnemonic = false
            };
            rightPanel.Controls.Add(lblHistHeader);

            dgvRecognitionHistory = new DataGridView
            {
                Location = new Point(16, 242),
                Size = new Size(rightPanel.Width - 32, rightPanel.Height - 258),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            UIHelper.ApplyDataGridStyle(dgvRecognitionHistory);
            rightPanel.Controls.Add(dgvRecognitionHistory);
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
                        lblCameraStatus.Text = "● Camera Unavailable";
                        lblCameraStatus.ForeColor = AppTheme.StatusAbsent;
                        return;
                    }
                }

                _cameraTimer.Start();
                lblCameraStatus.Text = "● Camera Online";
                lblCameraStatus.ForeColor = AppTheme.StatusPresent;
            }
            catch (Exception ex)
            {
                lblCameraStatus.Text = "● Camera Error";
                lblCameraStatus.ForeColor = AppTheme.StatusAbsent;
                System.Diagnostics.Debug.WriteLine(ex.Message);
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

                picCamera.Image = null;
                lblCameraStatus.Text = "● Camera Paused";
                lblCameraStatus.ForeColor = AppTheme.TextMuted;
            }
            catch { }
        }

        private void CameraTimer_Tick(object sender, EventArgs e)
        {
            if (_capture == null || !_capture.IsOpened()) return;

            _capture.Read(_frame);
            if (_frame == null || _frame.Empty()) return;

            using (Mat display = _frame.Clone())
            {
                Rect[] faces = _detector.DetectFaces(display);

                foreach (Rect face in faces)
                {
                    // Render stylish bracket
                    _detector.DrawFaceBox(display, face, FaceDetector.CvGold, "Face Detected");
                }

                Bitmap oldBmp = picCamera.Image as Bitmap;
                picCamera.Image = BitmapConverter.ToBitmap(display);
                if (oldBmp != null) oldBmp.Dispose();

                // Periodic recognition scan (every 1 second)
                if (chkAutoMarkAttendance.Checked && faces.Length > 0)
                {
                    if ((DateTime.Now - _lastScanTime).TotalMilliseconds >= 1000)
                    {
                        PerformFaceRecognition(manualTrigger: false);
                    }
                }
            }
        }

        private void PerformFaceRecognition(bool manualTrigger)
        {
            if (_frame == null || _frame.Empty())
            {
                if (manualTrigger) MessageBox.Show("Please ensure camera is running.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Rect[] faces = _detector.DetectFaces(_frame);
            if (faces.Length == 0)
            {
                if (manualTrigger)
                {
                    SoundHelper.PlayWarning();
                    MessageBox.Show("No face detected! Please look directly at the webcam.", "Face Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            _lastScanTime = DateTime.Now;

            // Extract 200x200 normalized face
            using (Mat faceCrop = _detector.ExtractNormalizedFace(_frame, faces[0], 200))
            {
                if (faceCrop == null) return;

                string employeeCode;
                double confidence;
                double distance;

                bool isRecognized = _recEngine.Predict(faceCrop, out employeeCode, out confidence, out distance);

                if (isRecognized && !string.IsNullOrEmpty(employeeCode))
                {
                    // Retrieve full employee details
                    Employee emp = _empService.GetEmployeeByCode(employeeCode);
                    string empName = emp != null ? emp.EmployeeName : employeeCode;
                    string dept = emp != null ? emp.Department : "General";

                    // Update UI details
                    lblEmpCodeVal.Text = employeeCode;
                    lblEmpNameVal.Text = empName;
                    lblDepartmentVal.Text = dept;
                    lblConfidenceVal.Text = $"{confidence:F1}% (Distance: {distance:F1})";
                    lblConfidenceVal.ForeColor = AppTheme.StatusPresent;

                    // Update cropped face preview
                    Bitmap oldCrop = picRecognizedFace.Image as Bitmap;
                    picRecognizedFace.Image = BitmapConverter.ToBitmap(faceCrop);
                    if (oldCrop != null) oldCrop.Dispose();

                    // Mark Attendance with duplicate protection
                    var punchResult = _attService.MarkFaceAttendance(employeeCode, empName, dept);

                    if (punchResult.Success)
                    {
                        SoundHelper.PlaySuccess();
                        lblKioskStatus.Text = $"✓ VERIFIED: {empName} ({employeeCode})";
                        lblKioskStatus.ForeColor = AppTheme.StatusPresent;
                        lblAttendanceMessage.Text = punchResult.Message;
                        lblAttendanceMessage.ForeColor = AppTheme.NavyDark;

                        // Log into RecognitionHistory table
                        LogRecognitionAudit(employeeCode, empName, dept, $"{confidence:F1}%");
                        LoadRecognitionHistory();
                    }
                    else if (punchResult.PunchType == "Cooldown")
                    {
                        lblKioskStatus.Text = $"● COOLDOWN: {empName}";
                        lblKioskStatus.ForeColor = AppTheme.StatusLeave;
                        lblAttendanceMessage.Text = punchResult.Message;
                        lblAttendanceMessage.ForeColor = AppTheme.TextSecondary;
                    }
                    else
                    {
                        lblKioskStatus.Text = "● ATTENDANCE COMPLETED";
                        lblKioskStatus.ForeColor = AppTheme.PrimaryBlue;
                        lblAttendanceMessage.Text = punchResult.Message;
                    }
                }
                else
                {
                    // Unknown Face
                    if (manualTrigger || (DateTime.Now - _lastScanTime).TotalSeconds > 2)
                    {
                        lblKioskStatus.Text = "✗ UNRECOGNIZED FACE";
                        lblKioskStatus.ForeColor = AppTheme.StatusAbsent;
                        lblAttendanceMessage.Text = "Face not recognized in registered dataset. Please enroll employee first.";
                        lblEmpCodeVal.Text = "Unknown";
                        lblEmpNameVal.Text = "Unknown Person";
                        lblDepartmentVal.Text = "---";
                        lblConfidenceVal.Text = $"0.0% (Distance: {distance:F1})";
                        lblConfidenceVal.ForeColor = AppTheme.StatusAbsent;
                    }
                }
            }
        }

        private void LogRecognitionAudit(string empCode, string empName, string dept, string confidence)
        {
            try
            {
                string query = @"INSERT INTO RecognitionHistory 
                                 (EmployeeID, EmployeeName, Department, Confidence, RecognitionTime) 
                                 VALUES 
                                 (@id, @name, @dept, @conf, NOW())";

                _db.ExecuteNonQuery(query,
                    new MySqlParameter("@id", empCode),
                    new MySqlParameter("@name", empName),
                    new MySqlParameter("@dept", dept),
                    new MySqlParameter("@conf", confidence));
            }
            catch { }
        }

        private void LoadRecognitionHistory()
        {
            try
            {
                string query = @"SELECT 
                                    RecognitionID, 
                                    EmployeeID AS EmployeeCode, 
                                    EmployeeName, 
                                    Department, 
                                    Confidence, 
                                    RecognitionTime 
                                 FROM RecognitionHistory 
                                 ORDER BY RecognitionTime DESC 
                                 LIMIT 25";

                DataTable dt = _db.GetData(query);
                dgvRecognitionHistory.DataSource = dt;

                if (dgvRecognitionHistory.Columns.Contains("RecognitionID"))
                    dgvRecognitionHistory.Columns["RecognitionID"].Visible = false;
            }
            catch { }
        }

        private void FaceRecognizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
            if (_detector != null)
            {
                _detector.Dispose();
                _detector = null;
            }
            if (_recEngine != null)
            {
                _recEngine.Dispose();
                _recEngine = null;
            }
        }
    }
}