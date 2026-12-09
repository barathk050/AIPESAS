using AIPESAS.Database;
using AIPESAS.FaceRecognition;
using AIPESAS.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AIPESAS.Forms
{
    public partial class SettingsForm : Form
    {
        private TextBox txtServer;
        private TextBox txtPort;
        private TextBox txtDatabase;
        private TextBox txtUser;
        private TextBox txtPassword;
        private Label lblConnectionStatus;
        private Label lblModelStatus;

        public SettingsForm()
        {
            InitializeComponent();
            UIHelper.ApplyWindowStyle(this, "System Settings - Smart Attendance System");
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            BuildUI();
            LoadCurrentSettings();
        }

        private void BuildUI()
        {
            Panel bodyPanel;
            NavigationHelper.SetupFormShell(
                this,
                "Settings",
                "System Configuration & AI Model",
                "Settings / Database, Security & Model Parameters",
                out bodyPanel);

            bodyPanel.Padding = new Padding(24, 20, 24, 20);
            bodyPanel.AutoScroll = true;

            // ── Card 1: Database Settings Card ──
            Panel cardDb = new Panel
            {
                Dock = DockStyle.Top,
                Height = 300,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(20, 16, 20, 16),
                Margin = new Padding(0, 0, 0, 18)
            };
            UIHelper.ApplyCardStyle(cardDb);
            bodyPanel.Controls.Add(cardDb);

            Label lblDbHeader = new Label
            {
                Text = "■   MySQL Database Configuration",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(20, 16),
                AutoSize = true,
                UseMnemonic = false
            };
            cardDb.Controls.Add(lblDbHeader);

            Label lblDbDesc = new Label
            {
                Text = "Configure the database connection parameters for employee profiles and attendance log persistence.",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(22, 44),
                AutoSize = true,
                UseMnemonic = false
            };
            cardDb.Controls.Add(lblDbDesc);

            Label lblSrv = new Label { Text = "Server Host:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(20, 78), AutoSize = true, UseMnemonic = false };
            txtServer = new TextBox { Location = new Point(20, 102), Size = new Size(260, 28) };
            UIHelper.ApplyInputStyle(txtServer);

            Label lblP = new Label { Text = "Port:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(305, 78), AutoSize = true, UseMnemonic = false };
            txtPort = new TextBox { Location = new Point(305, 102), Size = new Size(110, 28), Text = "3306" };
            UIHelper.ApplyInputStyle(txtPort);

            Label lblDbName = new Label { Text = "Database Name:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(440, 78), AutoSize = true, UseMnemonic = false };
            txtDatabase = new TextBox { Location = new Point(440, 102), Size = new Size(260, 28) };
            UIHelper.ApplyInputStyle(txtDatabase);

            cardDb.Controls.AddRange(new Control[] { lblSrv, txtServer, lblP, txtPort, lblDbName, txtDatabase });

            Label lblU = new Label { Text = "Username:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(20, 145), AutoSize = true, UseMnemonic = false };
            txtUser = new TextBox { Location = new Point(20, 169), Size = new Size(260, 28) };
            UIHelper.ApplyInputStyle(txtUser);

            Label lblPwd = new Label { Text = "Password:", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(305, 145), AutoSize = true, UseMnemonic = false };
            txtPassword = new TextBox { Location = new Point(305, 169), Size = new Size(245, 28), PasswordChar = '•' };
            UIHelper.ApplyInputStyle(txtPassword);

            cardDb.Controls.AddRange(new Control[] { lblU, txtUser, lblPwd, txtPassword });

            Button btnTestDb = new Button
            {
                Text = "Test Connection",
                Location = new Point(20, 225),
                Size = new Size(175, 40),
                Font = AppTheme.DisplayButton,
                UseMnemonic = false
            };
            UIHelper.ApplySecondaryButtonStyle(btnTestDb);
            btnTestDb.Click += BtnTestDb_Click;

            Button btnSaveDb = new Button
            {
                Text = "Save Configuration",
                Location = new Point(208, 225),
                Size = new Size(185, 40),
                Font = AppTheme.DisplayButton,
                UseMnemonic = false
            };
            UIHelper.ApplyButtonStyle(btnSaveDb, AppTheme.MilanRed);
            btnSaveDb.Click += BtnSaveDb_Click;

            lblConnectionStatus = new Label
            {
                Location = new Point(410, 235),
                Size = new Size(560, 24),
                Font = AppTheme.BodyBold,
                Text = ""
            };

            cardDb.Controls.AddRange(new Control[] { btnTestDb, btnSaveDb, lblConnectionStatus });

            // Margin panel
            Panel marginSep = new Panel { Dock = DockStyle.Top, Height = 18, BackColor = Color.Transparent };
            bodyPanel.Controls.Add(marginSep);

            // ── Card 2: AI Face Recognition Model Card ──
            Panel cardModel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 245,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(20, 16, 20, 16)
            };
            UIHelper.ApplyCardStyle(cardModel);
            bodyPanel.Controls.Add(cardModel);

            // Ensure cardDb is docked on top
            cardDb.BringToFront();
            marginSep.BringToFront();

            Label lblModelHeader = new Label
            {
                Text = "★   AI Face Recognition Model Engine",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(20, 16),
                AutoSize = true,
                UseMnemonic = false
            };
            cardModel.Controls.Add(lblModelHeader);

            Label lblModelDesc = new Label
            {
                Text = "The system utilizes OpenCV's Local Binary Patterns Histograms (LBPH) Face Recognizer.\n" +
                       "Whenever new employee faces are enrolled, retrain the model to update the biometric patterns.",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(22, 44),
                AutoSize = true,
                UseMnemonic = false
            };
            cardModel.Controls.Add(lblModelDesc);

            lblModelStatus = new Label
            {
                Location = new Point(22, 95),
                AutoSize = true,
                Font = AppTheme.BodyRegular,
                ForeColor = AppTheme.Gold,
                Text = GetModelStatusText(),
                UseMnemonic = false
            };
            cardModel.Controls.Add(lblModelStatus);

            Button btnTrain = new Button
            {
                Text = "★   Train / Retrain AI Model Now",
                Location = new Point(20, 145),
                Size = new Size(260, 42),
                Font = AppTheme.DisplayButton,
                UseMnemonic = false
            };
            UIHelper.ApplyButtonStyle(btnTrain, AppTheme.MilanRed);
            btnTrain.Click += BtnTrain_Click;

            Button btnOpenDataset = new Button
            {
                Text = "Open Dataset Folder",
                Location = new Point(295, 145),
                Size = new Size(200, 42),
                Font = AppTheme.DisplayButton,
                UseMnemonic = false
            };
            UIHelper.ApplySecondaryButtonStyle(btnOpenDataset);
            btnOpenDataset.Click += (s, e) =>
            {
                try
                {
                    string dir = FaceTrainer.DatasetDirectory;
                    System.Diagnostics.Process.Start("explorer.exe", dir);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };

            cardModel.Controls.AddRange(new Control[] { btnTrain, btnOpenDataset });
        }

        private void LoadCurrentSettings()
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder(Database.Database.ConnectionString);
                txtServer.Text = builder.Server;
                txtPort.Text = builder.Port.ToString();
                txtDatabase.Text = builder.Database;
                txtUser.Text = builder.UserID;
                txtPassword.Text = builder.Password;
            }
            catch
            {
                txtServer.Text = "localhost";
                txtPort.Text = "3306";
                txtDatabase.Text = "sas";
                txtUser.Text = "root";
                txtPassword.Text = "root";
            }
        }

        private void BtnTestDb_Click(object sender, EventArgs e)
        {
            string testConn = BuildConnectionString();
            try
            {
                using (var con = new MySqlConnection(testConn))
                {
                    con.Open();
                    lblConnectionStatus.Text = "✓ Connected Successfully to MySQL Database!";
                    lblConnectionStatus.ForeColor = AppTheme.StatusPresent;
                    SoundHelper.PlaySuccess();
                }
            }
            catch (Exception ex)
            {
                lblConnectionStatus.Text = "✗ Connection Failed: " + ex.Message;
                lblConnectionStatus.ForeColor = AppTheme.StatusAbsent;
                SoundHelper.PlayError();
            }
        }

        private void BtnSaveDb_Click(object sender, EventArgs e)
        {
            string newConn = BuildConnectionString();
            Database.Database.ConnectionString = newConn;

            MessageBox.Show(
                "Database configuration updated successfully for current session.",
                "Settings Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private string BuildConnectionString()
        {
            return $"server={txtServer.Text.Trim()};port={txtPort.Text.Trim()};database={txtDatabase.Text.Trim()};uid={txtUser.Text.Trim()};pwd={txtPassword.Text};charset=utf8mb4;";
        }

        private void BtnTrain_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            FaceTrainer trainer = new FaceTrainer();
            int trainedCount, sampleCount;
            string err;

            bool success = trainer.TrainModel(out trainedCount, out sampleCount, out err);
            Cursor.Current = Cursors.Default;

            if (success)
            {
                SoundHelper.PlaySuccess();
                lblModelStatus.Text = GetModelStatusText();
                MessageBox.Show(
                    $"AI Model Trained Successfully!\n\n" +
                    $"• Enrolled Employees: {trainedCount}\n" +
                    $"• Total Facial Samples: {sampleCount}\n" +
                    $"• Model File: TrainedModel/trained_model.yml",
                    "Training Succeeded",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                SoundHelper.PlayError();
                MessageBox.Show(
                    "Training Error:\n\n" + err,
                    "Training Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private string GetModelStatusText()
        {
            string modelFile = FaceTrainer.ModelFilePath;
            if (File.Exists(modelFile) && new FileInfo(modelFile).Length > 0)
            {
                var map = FaceTrainer.LoadLabelMap();
                var fi = new FileInfo(modelFile);
                return $"● Model Status: READY ({map.Count} employees enrolled, last updated {fi.LastWriteTime:yyyy-MM-dd HH:mm})";
            }
            return "● Model Status: NOT TRAINED (Enrolled face samples required)";
        }
    }
}
