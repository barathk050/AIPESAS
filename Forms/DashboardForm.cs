using AIPESAS.FaceRecognition;
using AIPESAS.Helpers;
using AIPESAS.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIPESAS.Forms
{
    public partial class DashboardForm : Form
    {
        // Metric labels
        private Label lblTotalEmpVal;
        private Label lblPresentVal;
        private Label lblAbsentVal;
        private Label lblAiEngineVal;
        private Label lblTotalRecordsBadge;
        private DataGridView dgvRecentAttendance;
        private Timer refreshTimer;

        private readonly EmployeeService _empService = new EmployeeService();
        private readonly AttendanceService _attService = new AttendanceService();
        private readonly FaceRecognitionEngine _faceEngine = new FaceRecognitionEngine();

        public DashboardForm()
        {
            InitializeComponent();
            UIHelper.ApplyWindowStyle(this, "Executive Dashboard - Smart Attendance System");
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            BuildUI();
            LoadDashboardData();

            refreshTimer = new Timer { Interval = 15000 };
            refreshTimer.Tick += (s, ev) => LoadDashboardData();
            refreshTimer.Start();
        }

        private void BuildUI()
        {
            // Setup standard responsive shell with collapsible sidebar & header
            Panel contentPanel;
            NavigationHelper.SetupFormShell(
                this,
                "Dashboard",
                "Executive Attendance Dashboard",
                "Overview / Real-Time Biometric Metrics & Feed",
                out contentPanel);

            contentPanel.Padding = new Padding(24, 18, 24, 18);
            contentPanel.BackColor = AppTheme.AppBackground;

            // In WinForms, controls dock in reverse order of addition:
            // 1. Add tableCard (DockStyle.Fill) first so it docks last and takes all remaining space
            Panel tableCard = BuildAttendanceFeed(contentPanel);

            // 2. Add actionsBar (DockStyle.Top) second
            Panel actionsBar = BuildQuickActions(contentPanel);

            // 3. Add statGrid (DockStyle.Top) last so it docks at the very top of contentPanel
            TableLayoutPanel statGrid = BuildStatCards(contentPanel);
        }

        #region Modular Sub-Components

        private TableLayoutPanel BuildStatCards(Panel parent)
        {
            TableLayoutPanel statGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 112,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 16),
                Padding = new Padding(0),
                BackColor = Color.Transparent
            };

            statGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Card 1: Total Workforce (Gold detailing)
            Panel card1 = CreateMetricCard("TOTAL WORKFORCE", "0", "◆", AppTheme.Gold, out lblTotalEmpVal);
            card1.Click += (s, e) => NavigationHelper.NavigateTo(this, "employees");
            statGrid.Controls.Add(card1, 0, 0);

            // Card 2: Present Today (Gold Highlight)
            Panel card2 = CreateMetricCard("PRESENT TODAY", "0", "✓", AppTheme.Gold, out lblPresentVal);
            card2.Click += (s, e) => NavigationHelper.NavigateTo(this, "attendance");
            statGrid.Controls.Add(card2, 1, 0);

            // Card 3: Absent Today (Red Alert)
            Panel card3 = CreateMetricCard("ABSENT TODAY", "0", "✕", AppTheme.Red, out lblAbsentVal);
            card3.Click += (s, e) => NavigationHelper.NavigateTo(this, "attendance");
            statGrid.Controls.Add(card3, 2, 0);

            // Card 4: AI Model Status (Gold Accent)
            Panel card4 = CreateMetricCard("AI MODEL STATUS", "Checking...", "★", AppTheme.Gold, out lblAiEngineVal);
            card4.Click += (s, e) => NavigationHelper.NavigateTo(this, "settings");
            statGrid.Controls.Add(card4, 3, 0);

            parent.Controls.Add(statGrid);
            return statGrid;
        }

        private Panel CreateMetricCard(string title, string initialVal, string icon, Color accentColor, out Label valLabel)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBg,
                Margin = new Padding(4, 0, 4, 0),
                Cursor = Cursors.Hand
            };
            UIHelper.ApplyCardStyle(card);

            // Left colored accent border
            Panel accentStrip = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = accentColor
            };
            card.Controls.Add(accentStrip);

            // Icon on right
            Label lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 18F, FontStyle.Regular),
                ForeColor = accentColor,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                AutoSize = true
            };
            card.Controls.Add(lblIcon);

            // Title
            Label lblTitle = new Label
            {
                Text = title,
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(16, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            card.Controls.Add(lblTitle);

            // Value (Tall Sporty Condensed Numeral)
            valLabel = new Label
            {
                Text = initialVal,
                Font = AppTheme.DisplayStatNumber,
                ForeColor = Color.White,
                Location = new Point(14, 32),
                AutoSize = true,
                UseMnemonic = false
            };
            card.Controls.Add(valLabel);

            // Subtitle
            Label lblSub = new Label
            {
                Text = "Click to inspect records →",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.TextMuted,
                Location = new Point(16, 82),
                AutoSize = true,
                UseMnemonic = false
            };
            card.Controls.Add(lblSub);

            // Layout handler to position icon on right edge dynamically
            card.Layout += (s, e) =>
            {
                lblIcon.Location = new Point(card.ClientSize.Width - 44, 12);
            };

            // Hover feedback
            card.MouseEnter += (s, e) => { card.BackColor = AppTheme.SecondaryBg; };
            card.MouseLeave += (s, e) => { card.BackColor = AppTheme.CardBg; };

            return card;
        }

        private Panel BuildQuickActions(Panel parent)
        {
            Panel actionsBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Margin = new Padding(0, 10, 0, 12),
                Padding = new Padding(0, 6, 0, 6),
                BackColor = Color.Transparent
            };

            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            actionsBar.Controls.Add(flow);

            // 1. AI Attendance Kiosk Button (Red Primary)
            Button btnKiosk = new Button
            {
                Text = "◎   Launch AI Attendance Kiosk",
                Size = new Size(240, 40),
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.DisplayButton,
                BackColor = AppTheme.Red,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 12, 0),
                UseMnemonic = false
            };
            btnKiosk.FlatAppearance.BorderSize = 0;
            btnKiosk.Click += (s, e) => NavigationHelper.NavigateTo(this, "facerecognition");
            btnKiosk.MouseEnter += (s, e) => { btnKiosk.BackColor = AppTheme.HoverRed; };
            btnKiosk.MouseLeave += (s, e) => { btnKiosk.BackColor = AppTheme.Red; };
            flow.Controls.Add(btnKiosk);

            // 2. Enroll Face Biometrics Button (Secondary Charcoal with Gold Border)
            Button btnEnroll = new Button
            {
                Text = "◉   Enroll Face Biometrics",
                Size = new Size(210, 40),
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.DisplayButton,
                BackColor = AppTheme.SecondaryBg,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 12, 0),
                UseMnemonic = false
            };
            btnEnroll.FlatAppearance.BorderColor = AppTheme.Gold;
            btnEnroll.FlatAppearance.BorderSize = 1;
            btnEnroll.Click += (s, e) => NavigationHelper.NavigateTo(this, "facecapture");
            btnEnroll.MouseEnter += (s, e) =>
            {
                btnEnroll.BackColor = Color.FromArgb(45, 45, 54);
                btnEnroll.ForeColor = AppTheme.Gold;
            };
            btnEnroll.MouseLeave += (s, e) =>
            {
                btnEnroll.BackColor = AppTheme.SecondaryBg;
                btnEnroll.ForeColor = Color.White;
            };
            flow.Controls.Add(btnEnroll);

            // 3. New Employee Button (Charcoal with Subtle Border)
            Button btnAddEmp = new Button
            {
                Text = "+  New Employee",
                Size = new Size(160, 40),
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.DisplayButton,
                BackColor = AppTheme.SecondaryBg,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 12, 0),
                UseMnemonic = false
            };
            btnAddEmp.FlatAppearance.BorderColor = AppTheme.DarkBorder;
            btnAddEmp.FlatAppearance.BorderSize = 1;
            btnAddEmp.Click += (s, e) => NavigationHelper.NavigateTo(this, "employees");
            btnAddEmp.MouseEnter += (s, e) =>
            {
                btnAddEmp.BackColor = Color.FromArgb(45, 45, 54);
                btnAddEmp.FlatAppearance.BorderColor = AppTheme.Red;
                btnAddEmp.ForeColor = AppTheme.HoverRed;
            };
            btnAddEmp.MouseLeave += (s, e) =>
            {
                btnAddEmp.BackColor = AppTheme.SecondaryBg;
                btnAddEmp.FlatAppearance.BorderColor = AppTheme.DarkBorder;
                btnAddEmp.ForeColor = Color.White;
            };
            flow.Controls.Add(btnAddEmp);

            // 4. Refresh Data Button
            Button btnRefresh = new Button
            {
                Text = "⟳  Refresh Data",
                Size = new Size(150, 40),
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.DisplayButton,
                BackColor = AppTheme.SecondaryBg,
                ForeColor = AppTheme.SecondaryText,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 12, 0),
                UseMnemonic = false
            };
            btnRefresh.FlatAppearance.BorderColor = AppTheme.DarkBorder;
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.Click += (s, e) => LoadDashboardData();
            btnRefresh.MouseEnter += (s, e) =>
            {
                btnRefresh.BackColor = Color.FromArgb(45, 45, 54);
                btnRefresh.ForeColor = Color.White;
            };
            btnRefresh.MouseLeave += (s, e) =>
            {
                btnRefresh.BackColor = AppTheme.SecondaryBg;
                btnRefresh.ForeColor = AppTheme.SecondaryText;
            };
            flow.Controls.Add(btnRefresh);

            parent.Controls.Add(actionsBar);
            return actionsBar;
        }

        private Panel BuildAttendanceFeed(Panel parent)
        {
            Panel tableCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(18, 14, 18, 16),
                Margin = new Padding(0, 12, 0, 0)
            };
            UIHelper.ApplyCardStyle(tableCard);

            // Card Header Bar
            Panel headerBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = AppTheme.CardBg
            };

            Label lblTableTitle = new Label
            {
                Text = "■   Today's Attendance Feed",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(0, 8),
                AutoSize = true,
                UseMnemonic = false
            };
            headerBar.Controls.Add(lblTableTitle);

            Label lblSubTitle = new Label
            {
                Text = "(Live Biometric Stream • Auto-refreshes every 15s)",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(230, 11),
                AutoSize = true,
                UseMnemonic = false
            };
            headerBar.Controls.Add(lblSubTitle);

            lblTotalRecordsBadge = new Label
            {
                Text = "0 Records Today",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Red,
                BackColor = AppTheme.RedBadgeBg,
                Padding = new Padding(10, 4, 10, 4),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle,
                UseMnemonic = false
            };
            headerBar.Controls.Add(lblTotalRecordsBadge);

            headerBar.Layout += (s, e) =>
            {
                lblTotalRecordsBadge.Location = new Point(headerBar.ClientSize.Width - lblTotalRecordsBadge.Width - 4, 6);
            };

            tableCard.Controls.Add(headerBar);

            // DataGridView setup
            dgvRecentAttendance = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = AppTheme.CardBg,
                BorderStyle = BorderStyle.None
            };
            UIHelper.ApplyTableStyle(dgvRecentAttendance);

            tableCard.Controls.Add(dgvRecentAttendance);
            dgvRecentAttendance.BringToFront();

            parent.Controls.Add(tableCard);
            return tableCard;
        }

        #endregion

        #region Data Loading & Lifecycle

        private void LoadDashboardData()
        {
            try
            {
                // 1. Stats from DB
                int present, absent, total;
                _attService.GetTodayStats(out present, out absent, out total);

                lblTotalEmpVal.Text = total.ToString();
                lblPresentVal.Text = present.ToString();
                lblAbsentVal.Text = absent.ToString();

                // 2. AI Model Status
                bool isModelReady = _faceEngine.IsModelLoaded;
                int enrolledCount = _faceEngine.EnrolledPersonCount;
                lblAiEngineVal.Text = isModelReady ? $"{enrolledCount} Enrolled" : "Need Train";

                // 3. Live Attendance Feed
                DataTable dt = _attService.GetTodayAttendance();
                dgvRecentAttendance.DataSource = dt;

                int rowCount = dt != null ? dt.Rows.Count : 0;
                lblTotalRecordsBadge.Text = $"{rowCount} Record{(rowCount == 1 ? "" : "s")} Today";

                // Format column headers nicely
                if (dgvRecentAttendance.Columns.Contains("AttendanceID"))
                    dgvRecentAttendance.Columns["AttendanceID"].Visible = false;

                if (dgvRecentAttendance.Columns.Contains("EmployeeCode"))
                {
                    dgvRecentAttendance.Columns["EmployeeCode"].HeaderText = "Emp Code";
                    dgvRecentAttendance.Columns["EmployeeCode"].FillWeight = 80;
                }

                if (dgvRecentAttendance.Columns.Contains("EmployeeName"))
                {
                    dgvRecentAttendance.Columns["EmployeeName"].HeaderText = "Employee Name";
                    dgvRecentAttendance.Columns["EmployeeName"].FillWeight = 130;
                }

                if (dgvRecentAttendance.Columns.Contains("Department"))
                {
                    dgvRecentAttendance.Columns["Department"].HeaderText = "Department";
                    dgvRecentAttendance.Columns["Department"].FillWeight = 100;
                }

                if (dgvRecentAttendance.Columns.Contains("AttendanceDate"))
                {
                    dgvRecentAttendance.Columns["AttendanceDate"].HeaderText = "Date";
                    dgvRecentAttendance.Columns["AttendanceDate"].FillWeight = 85;
                }

                if (dgvRecentAttendance.Columns.Contains("PunchIn"))
                {
                    dgvRecentAttendance.Columns["PunchIn"].HeaderText = "Punch In";
                    dgvRecentAttendance.Columns["PunchIn"].FillWeight = 85;
                }

                if (dgvRecentAttendance.Columns.Contains("PunchOut"))
                {
                    dgvRecentAttendance.Columns["PunchOut"].HeaderText = "Punch Out";
                    dgvRecentAttendance.Columns["PunchOut"].FillWeight = 85;
                }

                if (dgvRecentAttendance.Columns.Contains("Status"))
                {
                    dgvRecentAttendance.Columns["Status"].HeaderText = "Status";
                    dgvRecentAttendance.Columns["Status"].FillWeight = 80;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Dashboard load error: " + ex.Message);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
                refreshTimer = null;
            }
            base.OnFormClosing(e);
        }

        #endregion
    }
}
