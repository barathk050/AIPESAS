using AIPESAS.Helpers;
using AIPESAS.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIPESAS.Forms
{
    public partial class ReportForm : Form
    {
        private ComboBox cmbReportType;
        private Label lblParam;
        private DateTimePicker dtDate;
        private ComboBox cmbMonth;
        private NumericUpDown numYear;
        private TextBox txtEmpCode;
        private DataGridView dgvReports;
        private Label lblTotalRecords;
        private Label lblPresentCount;
        private Label lblAbsentCount;
        private Label lblAttendanceRate;

        private readonly ReportService _reportService = new ReportService();

        public ReportForm()
        {
            InitializeComponent();
            UIHelper.ApplyWindowStyle(this, "Reports & Analytics - Smart Attendance System");
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            BuildUI();
            GenerateReport();
        }

        private void BuildUI()
        {
            Panel contentPanel;
            NavigationHelper.SetupFormShell(
                this,
                "Reports",
                "Attendance Reports & Analytics",
                "Reports / Historical Trends, Aggregations & Export",
                out contentPanel);

            contentPanel.Padding = new Padding(24, 16, 24, 18);
            contentPanel.BackColor = AppTheme.AppBackground;

            // In WinForms, controls dock in reverse order of addition:
            // 1. Add tableCard (DockStyle.Fill) first so it docks last and fills remaining space
            Panel tableCard = BuildReportTable(contentPanel);

            // 2. Add statGrid (DockStyle.Top) second
            TableLayoutPanel statGrid = BuildStatCards(contentPanel);

            // 3. Add filterCard (DockStyle.Top) third so it docks at the very top of contentPanel
            Panel filterCard = BuildFilterCard(contentPanel);
        }

        #region Modular Sub-Components

        private Panel BuildFilterCard(Panel parent)
        {
            Panel filterCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 84,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(18, 12, 18, 12),
                Margin = new Padding(0, 0, 0, 14)
            };
            UIHelper.ApplyCardStyle(filterCard);

            // Report Type Label + ComboBox
            Label lType = new Label
            {
                Text = "REPORT TYPE:",
                Font = AppTheme.SmallBold,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(18, 14),
                AutoSize = true
            };
            filterCard.Controls.Add(lType);

            cmbReportType = new ComboBox
            {
                Location = new Point(18, 38),
                Size = new Size(210, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.BodyRegular,
                BackColor = AppTheme.SecondaryBg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbReportType.Items.AddRange(new object[] { "Daily Attendance Report", "Monthly Attendance Summary", "Individual Employee Report" });
            cmbReportType.SelectedIndex = 0;
            cmbReportType.SelectedIndexChanged += CmbReportType_SelectedIndexChanged;
            filterCard.Controls.Add(cmbReportType);

            // Parameter Label
            lblParam = new Label
            {
                Text = "SELECT DATE:",
                Font = AppTheme.SmallBold,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(246, 14),
                AutoSize = true
            };
            filterCard.Controls.Add(lblParam);

            // Date picker
            dtDate = new DateTimePicker
            {
                Location = new Point(246, 38),
                Size = new Size(150, 28),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Font = AppTheme.BodyRegular
            };
            filterCard.Controls.Add(dtDate);

            // Month picker
            cmbMonth = new ComboBox
            {
                Location = new Point(246, 38),
                Size = new Size(130, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.BodyRegular,
                BackColor = AppTheme.SecondaryBg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            cmbMonth.Items.AddRange(new object[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" });
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;
            filterCard.Controls.Add(cmbMonth);

            // Year picker
            numYear = new NumericUpDown
            {
                Location = new Point(386, 38),
                Size = new Size(80, 28),
                Minimum = 2020,
                Maximum = 2035,
                Value = DateTime.Now.Year,
                Font = AppTheme.BodyRegular,
                BackColor = AppTheme.SecondaryBg,
                ForeColor = Color.White,
                Visible = false
            };
            filterCard.Controls.Add(numYear);

            // EmpCode input
            txtEmpCode = new TextBox
            {
                Location = new Point(246, 38),
                Size = new Size(180, 28),
                Font = AppTheme.BodyRegular,
                Visible = false
            };
            UIHelper.ApplyInputStyle(txtEmpCode);
            filterCard.Controls.Add(txtEmpCode);

            // Right Action Buttons Flow
            FlowLayoutPanel rightBtnFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };

            Button btnExportCsv = new Button
            {
                Text = "↓   Export to CSV",
                Size = new Size(150, 40),
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.BodyBold,
                BackColor = AppTheme.SecondaryBg,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 0, 0, 0),
                UseMnemonic = false
            };
            btnExportCsv.FlatAppearance.BorderColor = AppTheme.Gold;
            btnExportCsv.FlatAppearance.BorderSize = 1;
            btnExportCsv.Click += BtnExportCsv_Click;
            btnExportCsv.MouseEnter += (s, e) =>
            {
                btnExportCsv.BackColor = Color.FromArgb(45, 45, 54);
                btnExportCsv.ForeColor = AppTheme.Gold;
            };
            btnExportCsv.MouseLeave += (s, e) =>
            {
                btnExportCsv.BackColor = AppTheme.SecondaryBg;
                btnExportCsv.ForeColor = Color.White;
            };
            rightBtnFlow.Controls.Add(btnExportCsv);

            Button btnGenerate = new Button
            {
                Text = "▶   Generate Report",
                Size = new Size(160, 40),
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.BodyBold,
                BackColor = AppTheme.MilanRed,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 0, 0, 0),
                UseMnemonic = false
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += (s, e) => GenerateReport();
            btnGenerate.MouseEnter += (s, e) => { btnGenerate.BackColor = AppTheme.HoverRed; };
            btnGenerate.MouseLeave += (s, e) => { btnGenerate.BackColor = AppTheme.MilanRed; };
            rightBtnFlow.Controls.Add(btnGenerate);

            filterCard.Controls.Add(rightBtnFlow);

            parent.Controls.Add(filterCard);
            return filterCard;
        }

        private TableLayoutPanel BuildStatCards(Panel parent)
        {
            TableLayoutPanel statGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 94,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 12, 0, 14),
                Padding = new Padding(0),
                BackColor = Color.Transparent
            };

            statGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            statGrid.Controls.Add(CreateReportStatCard("TOTAL RECORDS", "0", out lblTotalRecords, AppTheme.Gold), 0, 0);
            statGrid.Controls.Add(CreateReportStatCard("PRESENT LOGS", "0", out lblPresentCount, AppTheme.Gold), 1, 0);
            statGrid.Controls.Add(CreateReportStatCard("ABSENT LOGS", "0", out lblAbsentCount, AppTheme.Red), 2, 0);
            statGrid.Controls.Add(CreateReportStatCard("ATTENDANCE RATE", "0%", out lblAttendanceRate, AppTheme.Gold), 3, 0);

            parent.Controls.Add(statGrid);
            return statGrid;
        }

        private Panel CreateReportStatCard(string title, string initialVal, out Label valLabel, Color accent)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBg,
                Margin = new Padding(4, 0, 4, 0)
            };
            UIHelper.ApplyCardStyle(card);

            Panel bar = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = accent };
            card.Controls.Add(bar);

            Label lblT = new Label
            {
                Text = title,
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(14, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            card.Controls.Add(lblT);

            valLabel = new Label
            {
                Text = initialVal,
                Font = AppTheme.DisplayStatNumber,
                ForeColor = Color.White,
                Location = new Point(12, 32),
                AutoSize = true,
                UseMnemonic = false
            };
            card.Controls.Add(valLabel);

            return card;
        }

        private Panel BuildReportTable(Panel parent)
        {
            Panel tableCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(18, 14, 18, 16),
                Margin = new Padding(0, 14, 0, 0)
            };
            UIHelper.ApplyCardStyle(tableCard);

            Panel headerBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = AppTheme.CardBg
            };

            Label lblTableTitle = new Label
            {
                Text = "■   Detailed Attendance Records & Analysis",
                Font = AppTheme.Subheader,
                ForeColor = Color.White,
                Location = new Point(0, 4),
                AutoSize = true,
                UseMnemonic = false
            };
            headerBar.Controls.Add(lblTableTitle);
            tableCard.Controls.Add(headerBar);

            dgvReports = new DataGridView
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
            UIHelper.ApplyTableStyle(dgvReports);

            tableCard.Controls.Add(dgvReports);
            dgvReports.BringToFront();

            parent.Controls.Add(tableCard);
            return tableCard;
        }

        #endregion

        #region Business Logic & Export

        private void CmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cmbReportType.SelectedIndex;
            if (idx == 0) // Daily
            {
                lblParam.Text = "SELECT DATE:";
                dtDate.Visible = true;
                cmbMonth.Visible = false;
                numYear.Visible = false;
                txtEmpCode.Visible = false;
            }
            else if (idx == 1) // Monthly
            {
                lblParam.Text = "SELECT MONTH & YEAR:";
                dtDate.Visible = false;
                cmbMonth.Visible = true;
                numYear.Visible = true;
                txtEmpCode.Visible = false;
            }
            else // Employee
            {
                lblParam.Text = "EMPLOYEE CODE:";
                dtDate.Visible = false;
                cmbMonth.Visible = false;
                numYear.Visible = false;
                txtEmpCode.Visible = true;
            }
        }

        private void GenerateReport()
        {
            try
            {
                DataTable dt = null;
                int type = cmbReportType.SelectedIndex;

                if (type == 0) // Daily
                {
                    dt = _reportService.GetDailyReport(dtDate.Value);
                }
                else if (type == 1) // Monthly
                {
                    int month = cmbMonth.SelectedIndex + 1;
                    int year = (int)numYear.Value;
                    dt = _reportService.GetMonthlyReport(month, year);
                }
                else // Employee
                {
                    dt = _reportService.GetEmployeeReport(txtEmpCode.Text);
                }

                dgvReports.DataSource = dt;

                // Update summary metrics
                int total = dt != null ? dt.Rows.Count : 0;
                int present = 0;
                int absent = 0;

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string st = row["Status"]?.ToString() ?? "";
                        if (string.Equals(st, "Present", StringComparison.OrdinalIgnoreCase)) present++;
                        else if (string.Equals(st, "Absent", StringComparison.OrdinalIgnoreCase)) absent++;
                    }
                }

                lblTotalRecords.Text = total.ToString();
                lblPresentCount.Text = present.ToString();
                lblAbsentCount.Text = absent.ToString();

                double rate = total > 0 ? (double)present / total * 100.0 : 0.0;
                lblAttendanceRate.Text = $"{rate:F1}%";

                if (dgvReports.Columns.Contains("AttendanceID"))
                    dgvReports.Columns["AttendanceID"].Visible = false;

                if (dgvReports.Columns.Contains("EmployeeCode"))
                {
                    dgvReports.Columns["EmployeeCode"].HeaderText = "Emp Code";
                    dgvReports.Columns["EmployeeCode"].FillWeight = 80;
                }

                if (dgvReports.Columns.Contains("EmployeeName"))
                {
                    dgvReports.Columns["EmployeeName"].HeaderText = "Employee Name";
                    dgvReports.Columns["EmployeeName"].FillWeight = 130;
                }

                if (dgvReports.Columns.Contains("Department"))
                {
                    dgvReports.Columns["Department"].HeaderText = "Department";
                    dgvReports.Columns["Department"].FillWeight = 100;
                }

                if (dgvReports.Columns.Contains("AttendanceDate"))
                {
                    dgvReports.Columns["AttendanceDate"].HeaderText = "Date";
                    dgvReports.Columns["AttendanceDate"].FillWeight = 85;
                }

                if (dgvReports.Columns.Contains("PunchIn"))
                {
                    dgvReports.Columns["PunchIn"].HeaderText = "Punch In";
                    dgvReports.Columns["PunchIn"].FillWeight = 85;
                }

                if (dgvReports.Columns.Contains("PunchOut"))
                {
                    dgvReports.Columns["PunchOut"].HeaderText = "Punch Out";
                    dgvReports.Columns["PunchOut"].FillWeight = 85;
                }

                if (dgvReports.Columns.Contains("Status"))
                {
                    dgvReports.Columns["Status"].HeaderText = "Status";
                    dgvReports.Columns["Status"].FillWeight = 80;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportCsv_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvReports.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Export Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                sfd.FileName = $"Attendance_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string err;
                    if (_reportService.ExportToCsv(dt, sfd.FileName, out err))
                    {
                        SoundHelper.PlaySuccess();
                        MessageBox.Show("Report exported successfully to:\n" + sfd.FileName, "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        SoundHelper.PlayError();
                        MessageBox.Show(err, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        #endregion
    }
}
