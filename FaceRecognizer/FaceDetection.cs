using AIPESAS.Database;
using AIPESAS.Helpers;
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
    public partial class FaceDetection : Form
    {
        private VideoCapture _capture;
        private Mat _frame = new Mat();
        private Timer _cameraTimer;
        private FaceDetector _detector;

        private PictureBox picCamera;
        private PictureBox picDetected;
        private Label lblStatus;
        private TextBox txtEmpCode;
        private TextBox txtEmpName;
        private DataGridView dgvHistory;

        private readonly Database.Database _db = new Database.Database();

        public FaceDetection()
        {
            InitializeComponent();
            UIHelper.ApplyWindowStyle(this, "Face Detection Diagnostics - Smart Attendance System");

            _detector = new FaceDetector();
            _cameraTimer = new Timer { Interval = 33 };
            _cameraTimer.Tick += CameraTimer_Tick;
        }

        private void FaceDetection_Load(object sender, EventArgs e)
        {
            BuildUI();
            LoadHistory();
            StartCamera();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            // Sidebar
            Panel sidebar = NavigationHelper.CreateStandardSidebar(this, "FaceDetection");
            this.Controls.Add(sidebar);

            // Main Canvas
            Panel mainCanvas = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.AppBackground };
            this.Controls.Add(mainCanvas);

            // Header
            Panel header = NavigationHelper.CreateStandardHeader("Face Detection & Camera Diagnostics", "Diagnostics / Haar Cascade Detection");
            mainCanvas.Controls.Add(header);

            // Body
            Panel content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 18, 24, 18) };
            mainCanvas.Controls.Add(content);

            // Left panel (Camera feed)
            Panel leftPanel = new Panel { Dock = DockStyle.Left, Width = 560, BackColor = Color.White, Padding = new Padding(16) };
            UIHelper.ApplyCardStyle(leftPanel);
            content.Controls.Add(leftPanel);

            Label lblCamTitle = new Label { Text = "📹  Live Haar Cascade Detection Stream", Font = AppTheme.Subheader, ForeColor = AppTheme.TextPrimary, Location = new Point(14, 12), AutoSize = true };
            leftPanel.Controls.Add(lblCamTitle);

            lblStatus = new Label { Text = "● Camera Online", Font = AppTheme.SmallBold, ForeColor = AppTheme.StatusPresent, Location = new Point(440, 14), AutoSize = true };
            leftPanel.Controls.Add(lblStatus);

            picCamera = new PictureBox { Location = new Point(16, 42), Size = new Size(528, 396), BackColor = Color.Black, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
            leftPanel.Controls.Add(picCamera);

            Panel btnBar = new Panel { Location = new Point(16, 448), Size = new Size(528, 45) };
            Button btnToggle = new Button { Text = "⏹ Pause / Play", Size = new Size(130, 36), Location = new Point(0, 4) };
            UIHelper.ApplySecondaryButtonStyle(btnToggle);
            btnToggle.Click += (s, e) => { if (_cameraTimer.Enabled) StopCamera(); else StartCamera(); };

            Button btnDetect = new Button { Text = "📸 Capture Detected Face", Size = new Size(200, 36), Location = new Point(138, 4) };
            UIHelper.ApplyButtonStyle(btnDetect, AppTheme.PrimaryCyan);
            btnDetect.Click += BtnDetect_Click;

            btnBar.Controls.AddRange(new Control[] { btnToggle, btnDetect });
            leftPanel.Controls.Add(btnBar);

            // Right panel (Capture result & history)
            Panel rightPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20, 16, 20, 16), Margin = new Padding(18, 0, 0, 0) };
            UIHelper.ApplyCardStyle(rightPanel);

            Panel spacer = new Panel { Dock = DockStyle.Left, Width = 18, BackColor = Color.Transparent };
            content.Controls.Add(spacer);
            content.Controls.Add(rightPanel);

            Label lblRightTitle = new Label { Text = "🔍  Detection Diagnostics & Test Capture", Font = AppTheme.Subheader, ForeColor = AppTheme.TextPrimary, Location = new Point(16, 12), AutoSize = true };
            rightPanel.Controls.Add(lblRightTitle);

            picDetected = new PictureBox { Location = new Point(20, 42), Size = new Size(110, 110), BackColor = AppTheme.AppBackground, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
            rightPanel.Controls.Add(picDetected);

            int fY = 40;
            Label l1 = new Label { Text = "EMPLOYEE CODE", Font = AppTheme.SmallBold, ForeColor = AppTheme.TextSecondary, Location = new Point(145, fY), AutoSize = true };
            txtEmpCode = new TextBox { Location = new Point(145, fY + 18), Size = new Size(240, 26) };
            UIHelper.ApplyInputStyle(txtEmpCode);
            fY += 46;

            Label l2 = new Label { Text = "EMPLOYEE NAME", Font = AppTheme.SmallBold, ForeColor = AppTheme.TextSecondary, Location = new Point(145, fY), AutoSize = true };
            txtEmpName = new TextBox { Location = new Point(145, fY + 18), Size = new Size(240, 26) };
            UIHelper.ApplyInputStyle(txtEmpName);

            rightPanel.Controls.AddRange(new Control[] { l1, txtEmpCode, l2, txtEmpName });

            Button btnSave = new Button { Text = "💾 Save Detected Sample", Location = new Point(20, 165), Size = new Size(200, 36) };
            UIHelper.ApplyButtonStyle(btnSave, AppTheme.PrimaryBlue);
            btnSave.Click += BtnSave_Click;
            rightPanel.Controls.Add(btnSave);

            Label lblH = new Label { Text = "Saved Detection History:", Font = AppTheme.SmallBold, ForeColor = AppTheme.TextSecondary, Location = new Point(20, 220), AutoSize = true };
            rightPanel.Controls.Add(lblH);

            dgvHistory = new DataGridView { Location = new Point(20, 245), Size = new Size(rightPanel.Width - 40, 400), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            UIHelper.ApplyDataGridStyle(dgvHistory);
            rightPanel.Controls.Add(dgvHistory);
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
                        lblStatus.Text = "● Camera Unavailable";
                        lblStatus.ForeColor = AppTheme.StatusAbsent;
                        return;
                    }
                }

                _cameraTimer.Start();
                lblStatus.Text = "● Camera Online";
                lblStatus.ForeColor = AppTheme.StatusPresent;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "● Camera Error";
                lblStatus.ForeColor = AppTheme.StatusAbsent;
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
                lblStatus.Text = "● Camera Stopped";
                lblStatus.ForeColor = AppTheme.TextMuted;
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
                    _detector.DrawFaceBox(display, face, FaceDetector.CvGold, "Face Detected");
                }

                Bitmap old = picCamera.Image as Bitmap;
                picCamera.Image = BitmapConverter.ToBitmap(display);
                if (old != null) old.Dispose();
            }
        }

        private void BtnDetect_Click(object sender, EventArgs e)
        {
            if (_frame == null || _frame.Empty()) return;

            Rect[] faces = _detector.DetectFaces(_frame);
            if (faces.Length == 0)
            {
                SoundHelper.PlayWarning();
                MessageBox.Show("No face detected in stream.", "Detection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Mat crop = _detector.ExtractNormalizedFace(_frame, faces[0], 200))
            {
                if (crop != null)
                {
                    Bitmap old = picDetected.Image as Bitmap;
                    picDetected.Image = BitmapConverter.ToBitmap(crop);
                    if (old != null) old.Dispose();
                    SoundHelper.PlaySuccess();
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (picDetected.Image == null)
            {
                MessageBox.Show("Please detect a face first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = txtEmpCode.Text.Trim();
            if (string.IsNullOrEmpty(code)) code = "DET_" + DateTime.Now.ToString("HHmmss");

            try
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DetectedFaces");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string filePath = Path.Combine(folder, $"{code}.jpg");
                picDetected.Image.Save(filePath, System.Drawing.Imaging.ImageFormat.Jpeg);

                string sql = @"INSERT INTO FaceImages (EmployeeID, EmployeeName, Department, ImagePath, CaptureDate) 
                               VALUES (@id, @name, 'Diagnostics', @path, NOW())";

                _db.ExecuteNonQuery(sql,
                    new MySqlParameter("@id", code),
                    new MySqlParameter("@name", txtEmpName.Text.Trim()),
                    new MySqlParameter("@path", filePath));

                SoundHelper.PlaySuccess();
                MessageBox.Show("Detected sample saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadHistory();
            }
            catch (Exception ex)
            {
                SoundHelper.PlayError();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHistory()
        {
            try
            {
                string query = "SELECT EmployeeID, EmployeeName, CaptureDate FROM FaceImages ORDER BY CaptureDate DESC LIMIT 20";
                dgvHistory.DataSource = _db.GetData(query);
            }
            catch { }
        }

        private void FaceDetection_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
            if (_detector != null)
            {
                _detector.Dispose();
                _detector = null;
            }
        }
    }
}
