using AIPESAS.Helpers;
using AIPESAS.Models;
using AIPESAS.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIPESAS.Forms
{
    public partial class AttendanceForm : Form
    {
        private int _selectedAttendanceId = 0;
        private TextBox txtEmployeeCode;
        private TextBox txtEmployeeName;
        private TextBox txtDepartment;
        private DateTimePicker dtAttendanceDate;
        private DateTimePicker dtPunchIn;
        private DateTimePicker dtPunchOut;
        private ComboBox cmbStatus;
        private Label lblSelectedBadge;

        // Filter Controls
        private DateTimePicker dtFromFilter;
        private DateTimePicker dtToFilter;
        private TextBox txtSearchFilter;
        private DataGridView dgvAttendance;

        private readonly AttendanceService _attService = new AttendanceService();
        private readonly EmployeeService _empService = new EmployeeService();

        public AttendanceForm()
        {
            InitializeComponent();
            UIHelper.ApplyWindowStyle(this, "Attendance Log - Smart Attendance System");
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            BuildUI();
            LoadAttendanceData();
        }

        private void BuildUI()
        {
            Panel bodyContainer;
            NavigationHelper.SetupFormShell(
                this,
                "Attendance",
                "Attendance Verification & Records Log",
                "Attendance / Logs & Corrections",
                out bodyContainer);

            bodyContainer.Padding = new Padding(24, 18, 24, 18);

            // ============================================================
            // LEFT CARD: ATTENDANCE ADJUSTMENT FORM (360px)
            // ============================================================
            Panel leftCard = new Panel
            {
                Dock = DockStyle.Left,
                Width = 360,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(16, 16, 16, 16)
            };
            UIHelper.ApplyCardStyle(leftCard);
            bodyContainer.Controls.Add(leftCard);

            Panel leftScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = AppTheme.CardBg };
            leftCard.Controls.Add(leftScroll);

            Label lblFormTitle = new Label
            {
                Text = "Attendance Details",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(0, 0),
                AutoSize = true,
                UseMnemonic = false
            };
            leftScroll.Controls.Add(lblFormTitle);

            lblSelectedBadge = new Label
            {
                Text = "Mode: New Manual Record",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                BackColor = AppTheme.GoldBadgeBg,
                Padding = new Padding(6, 2, 6, 2),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(150, 2),
                AutoSize = true,
                UseMnemonic = false
            };
            leftScroll.Controls.Add(lblSelectedBadge);

            int curY = 32;

            // Employee Code
            curY = AddField(leftScroll, "EMPLOYEE CODE *", out txtEmployeeCode, curY);
            txtEmployeeCode.Leave += (s, e) =>
            {
                // Auto-fill employee name & dept if found
                string code = txtEmployeeCode.Text.Trim();
                if (!string.IsNullOrEmpty(code))
                {
                    var emp = _empService.GetEmployeeByCode(code);
                    if (emp != null)
                    {
                        txtEmployeeName.Text = emp.EmployeeName;
                        txtDepartment.Text = emp.Department;
                    }
                }
            };

            // Employee Name
            curY = AddField(leftScroll, "EMPLOYEE NAME", out txtEmployeeName, curY);

            // Department
            curY = AddField(leftScroll, "DEPARTMENT", out txtDepartment, curY);

            // Attendance Date
            Label lblDate = new Label { Text = "ATTENDANCE DATE", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(0, curY), AutoSize = true, UseMnemonic = false };
            dtAttendanceDate = new DateTimePicker { Location = new Point(0, curY + 20), Size = new Size(300, 26), Format = DateTimePickerFormat.Short, Font = AppTheme.BodyRegular };
            leftScroll.Controls.AddRange(new Control[] { lblDate, dtAttendanceDate });
            curY += 56;

            // Punch In Time
            Label lblIn = new Label { Text = "PUNCH IN TIME", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(0, curY), AutoSize = true, UseMnemonic = false };
            dtPunchIn = new DateTimePicker { Location = new Point(0, curY + 20), Size = new Size(300, 26), Format = DateTimePickerFormat.Time, ShowUpDown = true, Font = AppTheme.BodyRegular };
            leftScroll.Controls.AddRange(new Control[] { lblIn, dtPunchIn });
            curY += 56;

            // Punch Out Time
            Label lblOut = new Label { Text = "PUNCH OUT TIME", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(0, curY), AutoSize = true, UseMnemonic = false };
            dtPunchOut = new DateTimePicker { Location = new Point(0, curY + 20), Size = new Size(300, 26), Format = DateTimePickerFormat.Time, ShowUpDown = true, Font = AppTheme.BodyRegular };
            leftScroll.Controls.AddRange(new Control[] { lblOut, dtPunchOut });
            curY += 56;

            // Status ComboBox
            Label lblSt = new Label { Text = "ATTENDANCE STATUS", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(0, curY), AutoSize = true, UseMnemonic = false };
            cmbStatus = new ComboBox { Location = new Point(0, curY + 20), Size = new Size(300, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.BodyRegular, BackColor = AppTheme.SecondaryBg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            cmbStatus.Items.AddRange(new object[] { "Present", "Absent", "Half Day", "Leave", "Late" });
            cmbStatus.SelectedIndex = 0;
            leftScroll.Controls.AddRange(new Control[] { lblSt, cmbStatus });
            curY += 64;

            // Action Buttons - perfectly aligned with 300px inputs
            Panel btnPanel = new Panel { Location = new Point(0, curY), Size = new Size(300, 90), BackColor = Color.Transparent };

            Button btnSave = new Button { Text = "+ Save Record", Size = new Size(145, 36), Location = new Point(0, 0), UseMnemonic = false };
            UIHelper.ApplyButtonStyle(btnSave, AppTheme.MilanRed);
            btnSave.Click += BtnSave_Click;

            Button btnUpdate = new Button { Text = "✎ Update", Size = new Size(145, 36), Location = new Point(155, 0), UseMnemonic = false };
            UIHelper.ApplySecondaryButtonStyle(btnUpdate);
            btnUpdate.Click += BtnUpdate_Click;

            Button btnDelete = new Button { Text = "✕ Delete", Size = new Size(145, 36), Location = new Point(0, 44), UseMnemonic = false };
            UIHelper.ApplyDangerButtonStyle(btnDelete);
            btnDelete.Click += BtnDelete_Click;

            Button btnClear = new Button { Text = "⟳ Reset", Size = new Size(145, 36), Location = new Point(155, 44), UseMnemonic = false };
            UIHelper.ApplySecondaryButtonStyle(btnClear);
            btnClear.Click += (s, e) => ClearForm();

            btnPanel.Controls.AddRange(new Control[] { btnSave, btnUpdate, btnDelete, btnClear });
            leftScroll.Controls.Add(btnPanel);

            // ============================================================
            // RIGHT CARD: ATTENDANCE HISTORY GRID
            // ============================================================
            Panel rightCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(18, 0, 0, 0)
            };
            UIHelper.ApplyCardStyle(rightCard);

            Panel spacer = new Panel { Dock = DockStyle.Left, Width = 18, BackColor = Color.Transparent };
            bodyContainer.Controls.Add(spacer);
            bodyContainer.Controls.Add(rightCard);
            rightCard.BringToFront();

            // Filter Strip
            Panel filterStrip = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = AppTheme.CardBg
            };

            Label lFrom = new Label { Text = "From:", Font = AppTheme.SmallBold, ForeColor = AppTheme.SecondaryText, Location = new Point(4, 15), AutoSize = true };
            dtFromFilter = new DateTimePicker { Location = new Point(48, 11), Size = new Size(115, 26), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30) };

            Label lTo = new Label { Text = "To:", Font = AppTheme.SmallBold, ForeColor = AppTheme.SecondaryText, Location = new Point(175, 15), AutoSize = true };
            dtToFilter = new DateTimePicker { Location = new Point(202, 11), Size = new Size(115, 26), Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            txtSearchFilter = new TextBox { Location = new Point(328, 11), Size = new Size(170, 26) };
            UIHelper.ApplyInputStyle(txtSearchFilter);
            txtSearchFilter.TextChanged += (s, e) => ApplyFilter();

            Button btnApplyFilter = new Button { Text = "Filter", Size = new Size(90, 30), Location = new Point(508, 9), UseMnemonic = false };
            UIHelper.ApplyButtonStyle(btnApplyFilter, AppTheme.MilanRed);
            btnApplyFilter.Click += (s, e) => ApplyFilter();

            Button btnToday = new Button { Text = "Today Only", Size = new Size(115, 30), Location = new Point(608, 9), UseMnemonic = false };
            UIHelper.ApplySecondaryButtonStyle(btnToday);
            btnToday.Click += (s, e) =>
            {
                dtFromFilter.Value = DateTime.Today;
                dtToFilter.Value = DateTime.Today;
                txtSearchFilter.Clear();
                ApplyFilter();
            };

            filterStrip.Controls.AddRange(new Control[] { lFrom, dtFromFilter, lTo, dtToFilter, txtSearchFilter, btnApplyFilter, btnToday });
            rightCard.Controls.Add(filterStrip);

            // DataGridView
            dgvAttendance = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.ApplyDataGridStyle(dgvAttendance);
            dgvAttendance.CellClick += DgvAttendance_CellClick;

            rightCard.Controls.Add(dgvAttendance);
        }

        private int AddField(Panel parent, string labelText, out TextBox txt, int y)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(0, y),
                AutoSize = true,
                UseMnemonic = false
            };

            txt = new TextBox
            {
                Location = new Point(0, y + 20),
                Size = new Size(300, 26)
            };
            UIHelper.ApplyInputStyle(txt);

            parent.Controls.AddRange(new Control[] { lbl, txt });
            return y + 54;
        }

        private void LoadAttendanceData()
        {
            try
            {
                dgvAttendance.DataSource = _attService.GetAttendanceHistory();
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            try
            {
                dgvAttendance.DataSource = _attService.GetAttendanceHistory(
                    dtFromFilter.Value.Date,
                    dtToFilter.Value.Date,
                    txtSearchFilter.Text);
                FormatGrid();
            }
            catch { }
        }

        private void FormatGrid()
        {
            if (dgvAttendance.Columns.Contains("AttendanceID"))
                dgvAttendance.Columns["AttendanceID"].Visible = false;

            if (dgvAttendance.Columns.Contains("EmployeeCode"))
                dgvAttendance.Columns["EmployeeCode"].HeaderText = "Code";

            if (dgvAttendance.Columns.Contains("EmployeeName"))
                dgvAttendance.Columns["EmployeeName"].HeaderText = "Employee Name";

            if (dgvAttendance.Columns.Contains("AttendanceDate"))
                dgvAttendance.Columns["AttendanceDate"].HeaderText = "Date";

            if (dgvAttendance.Columns.Contains("PunchIn"))
                dgvAttendance.Columns["PunchIn"].HeaderText = "Punch In";

            if (dgvAttendance.Columns.Contains("PunchOut"))
                dgvAttendance.Columns["PunchOut"].HeaderText = "Punch Out";
        }

        private void DgvAttendance_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAttendance.Rows[e.RowIndex];
                _selectedAttendanceId = Convert.ToInt32(row.Cells["AttendanceID"].Value);

                txtEmployeeCode.Text = row.Cells["EmployeeCode"].Value?.ToString() ?? "";
                txtEmployeeName.Text = row.Cells["EmployeeName"].Value?.ToString() ?? "";
                txtDepartment.Text = row.Cells["Department"].Value?.ToString() ?? "";

                if (row.Cells["AttendanceDate"].Value != DBNull.Value)
                    dtAttendanceDate.Value = Convert.ToDateTime(row.Cells["AttendanceDate"].Value);

                if (row.Cells["PunchIn"].Value != DBNull.Value && TimeSpan.TryParse(row.Cells["PunchIn"].Value.ToString(), out TimeSpan inTime))
                    dtPunchIn.Value = DateTime.Today.Add(inTime);

                if (row.Cells["PunchOut"].Value != DBNull.Value && TimeSpan.TryParse(row.Cells["PunchOut"].Value.ToString(), out TimeSpan outTime))
                    dtPunchOut.Value = DateTime.Today.Add(outTime);

                string status = row.Cells["Status"].Value?.ToString() ?? "Present";
                if (cmbStatus.Items.Contains(status)) cmbStatus.SelectedItem = status;

                lblSelectedBadge.Text = $"Editing Record #{_selectedAttendanceId}";
                lblSelectedBadge.ForeColor = AppTheme.StatusPresent;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var att = new Attendance
            {
                EmployeeID = txtEmployeeCode.Text.Trim(),
                EmployeeName = txtEmployeeName.Text.Trim(),
                Department = txtDepartment.Text.Trim(),
                AttendanceDate = dtAttendanceDate.Value.Date,
                PunchIn = dtPunchIn.Value.TimeOfDay,
                PunchOut = dtPunchOut.Value.TimeOfDay,
                Status = cmbStatus.Text
            };

            string err;
            if (_attService.SaveManualAttendance(att, out err))
            {
                SoundHelper.PlaySuccess();
                MessageBox.Show("Attendance recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadAttendanceData();
            }
            else
            {
                SoundHelper.PlayError();
                MessageBox.Show(err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedAttendanceId <= 0)
            {
                MessageBox.Show("Please select an attendance record from the table to update.", "Select Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var att = new Attendance
            {
                AttendanceID = _selectedAttendanceId,
                EmployeeID = txtEmployeeCode.Text.Trim(),
                EmployeeName = txtEmployeeName.Text.Trim(),
                Department = txtDepartment.Text.Trim(),
                AttendanceDate = dtAttendanceDate.Value.Date,
                PunchIn = dtPunchIn.Value.TimeOfDay,
                PunchOut = dtPunchOut.Value.TimeOfDay,
                Status = cmbStatus.Text
            };

            string err;
            if (_attService.UpdateAttendance(att, out err))
            {
                SoundHelper.PlaySuccess();
                MessageBox.Show("Attendance record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendanceData();
            }
            else
            {
                SoundHelper.PlayError();
                MessageBox.Show(err, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedAttendanceId <= 0)
            {
                MessageBox.Show("Please select an attendance record to delete.", "Select Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult res = MessageBox.Show(
                $"Are you sure you want to delete attendance record #{_selectedAttendanceId}?\nThis operation is permanent.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                string err;
                if (_attService.DeleteAttendance(_selectedAttendanceId, out err))
                {
                    SoundHelper.PlaySuccess();
                    MessageBox.Show("Record deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadAttendanceData();
                }
                else
                {
                    SoundHelper.PlayError();
                    MessageBox.Show(err, "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ClearForm()
        {
            _selectedAttendanceId = 0;
            txtEmployeeCode.Clear();
            txtEmployeeName.Clear();
            txtDepartment.Clear();
            dtAttendanceDate.Value = DateTime.Today;
            dtPunchIn.Value = DateTime.Now;
            dtPunchOut.Value = DateTime.Now;
            cmbStatus.SelectedIndex = 0;
            lblSelectedBadge.Text = "Mode: New Manual Record";
            lblSelectedBadge.ForeColor = AppTheme.PrimaryCyan;
            txtEmployeeCode.Focus();
        }
    }
}