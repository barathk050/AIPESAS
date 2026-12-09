using AIPESAS.FaceRecognition;
using AIPESAS.Helpers;
using AIPESAS.Models;
using AIPESAS.Services;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AIPESAS.Forms
{
    public partial class EmployeeForm : Form
    {
        private TextBox txtEmployeeCode;
        private TextBox txtEmployeeName;
        private ComboBox cmbDepartment;
        private TextBox txtDesignation;
        private ComboBox cmbGender;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtSearch;
        private PictureBox picEmployeePhoto;
        private DataGridView dgvEmployees;
        private Label lblSelectedBadge;

        private readonly EmployeeService _empService = new EmployeeService();

        public EmployeeForm()
        {
            InitializeComponent();
            UIHelper.ApplyWindowStyle(this, "Employee Management - Smart Attendance System");
        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
            BuildUI();
            LoadEmployeeData();
        }

        private void BuildUI()
        {
            Panel bodyContainer;
            NavigationHelper.SetupFormShell(
                this,
                "Employees",
                "Employee Directory & Face Enrollment",
                "Employees / Management & Biometrics",
                out bodyContainer);

            bodyContainer.Padding = new Padding(24, 18, 24, 18);

            // ============================================================
            // LEFT FORM CARD (360px)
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

            Panel leftScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppTheme.CardBg
            };
            leftCard.Controls.Add(leftScroll);

            Label lblFormTitle = new Label
            {
                Text = "Employee Details",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(0, 0),
                AutoSize = true,
                UseMnemonic = false
            };
            leftScroll.Controls.Add(lblFormTitle);

            lblSelectedBadge = new Label
            {
                Text = "Mode: Creating New",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                BackColor = AppTheme.GoldBadgeBg,
                Padding = new Padding(6, 2, 6, 2),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(140, 2),
                AutoSize = true,
                UseMnemonic = false
            };
            leftScroll.Controls.Add(lblSelectedBadge);

            // Photo box & face capture trigger - centered in 300px column
            picEmployeePhoto = new PictureBox
            {
                Location = new Point(100, 32),
                Size = new Size(100, 100),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = AppTheme.SecondaryBg
            };
            leftScroll.Controls.Add(picEmployeePhoto);

            Button btnQuickCapture = new Button
            {
                Text = "◉  Enroll Face",
                Location = new Point(85, 140),
                Size = new Size(130, 30),
                UseMnemonic = false
            };
            UIHelper.ApplyButtonStyle(btnQuickCapture, AppTheme.MilanRed);
            btnQuickCapture.Click += BtnQuickCapture_Click;
            leftScroll.Controls.Add(btnQuickCapture);

            int curY = 178;

            // Employee Code
            curY = AddField(leftScroll, "EMPLOYEE CODE *", out txtEmployeeCode, curY);

            // Full Name
            curY = AddField(leftScroll, "FULL NAME *", out txtEmployeeName, curY);

            // Department (ComboBox)
            Label lblDept = new Label { Text = "DEPARTMENT", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(0, curY), AutoSize = true, UseMnemonic = false };
            cmbDepartment = new ComboBox { Location = new Point(0, curY + 20), Size = new Size(300, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.BodyRegular, BackColor = AppTheme.SecondaryBg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            cmbDepartment.Items.AddRange(new object[] { "AI & ML", "Computer Science", "Information Technology", "Finance", "Human Resources", "Marketing", "Operations", "Administration" });
            cmbDepartment.SelectedIndex = 0;
            leftScroll.Controls.AddRange(new Control[] { lblDept, cmbDepartment });
            curY += 56;

            // Designation
            curY = AddField(leftScroll, "DESIGNATION", out txtDesignation, curY);

            // Gender (ComboBox)
            Label lblG = new Label { Text = "GENDER", Font = AppTheme.DisplayBadge, ForeColor = AppTheme.SecondaryText, Location = new Point(0, curY), AutoSize = true, UseMnemonic = false };
            cmbGender = new ComboBox { Location = new Point(0, curY + 20), Size = new Size(300, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.BodyRegular, BackColor = AppTheme.SecondaryBg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;
            leftScroll.Controls.AddRange(new Control[] { lblG, cmbGender });
            curY += 56;

            // Phone
            curY = AddField(leftScroll, "PHONE NUMBER", out txtPhone, curY);

            // Email
            curY = AddField(leftScroll, "EMAIL ADDRESS", out txtEmail, curY);

            // Button actions grid - perfectly aligned with 300px inputs
            Panel btnPanel = new Panel
            {
                Location = new Point(0, curY + 6),
                Size = new Size(300, 90),
                BackColor = Color.Transparent
            };

            Button btnAdd = new Button { Text = "+ Save New", Size = new Size(145, 36), Location = new Point(0, 0), UseMnemonic = false };
            UIHelper.ApplyButtonStyle(btnAdd, AppTheme.MilanRed);
            btnAdd.Click += BtnAdd_Click;

            Button btnUpdate = new Button { Text = "✎ Update", Size = new Size(145, 36), Location = new Point(155, 0), UseMnemonic = false };
            UIHelper.ApplySecondaryButtonStyle(btnUpdate);
            btnUpdate.Click += BtnUpdate_Click;

            Button btnDelete = new Button { Text = "✕ Delete", Size = new Size(145, 36), Location = new Point(0, 44), UseMnemonic = false };
            UIHelper.ApplyDangerButtonStyle(btnDelete);
            btnDelete.Click += BtnDelete_Click;

            Button btnClear = new Button { Text = "⟳ Reset", Size = new Size(145, 36), Location = new Point(155, 44), UseMnemonic = false };
            UIHelper.ApplySecondaryButtonStyle(btnClear);
            btnClear.Click += (s, e) => ClearForm();

            btnPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            leftScroll.Controls.Add(btnPanel);

            // ============================================================
            // RIGHT LIST CARD
            // ============================================================
            Panel rightCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(18, 0, 0, 0)
            };
            UIHelper.ApplyCardStyle(rightCard);

            // Margin spacer panel between left and right
            Panel spacer = new Panel { Dock = DockStyle.Left, Width = 18, BackColor = Color.Transparent };
            bodyContainer.Controls.Add(spacer);
            bodyContainer.Controls.Add(rightCard);
            rightCard.BringToFront();

            // Search Header in Right Card
            Panel searchHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = AppTheme.CardBg
            };

            Label lblSearchPrompt = new Label
            {
                Text = "Search Directory:",
                Font = AppTheme.DisplayBadge,
                ForeColor = Color.White,
                Location = new Point(8, 14),
                AutoSize = true,
                UseMnemonic = false
            };
            searchHeader.Controls.Add(lblSearchPrompt);

            txtSearch = new TextBox
            {
                Location = new Point(140, 11),
                Size = new Size(320, 28)
            };
            UIHelper.ApplyInputStyle(txtSearch);
            txtSearch.TextChanged += (s, e) => FilterEmployees();
            searchHeader.Controls.Add(txtSearch);

            Button btnRefreshList = new Button
            {
                Text = "⟳ Refresh List",
                Location = new Point(475, 9),
                Size = new Size(130, 32),
                UseMnemonic = false
            };
            UIHelper.ApplySecondaryButtonStyle(btnRefreshList);
            btnRefreshList.Click += (s, e) => LoadEmployeeData();
            searchHeader.Controls.Add(btnRefreshList);

            rightCard.Controls.Add(searchHeader);

            // Grid
            dgvEmployees = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.ApplyDataGridStyle(dgvEmployees);
            dgvEmployees.CellClick += DgvEmployees_CellClick;
            dgvEmployees.CellDoubleClick += (s, e) => BtnQuickCapture_Click(btnQuickCapture, EventArgs.Empty);

            rightCard.Controls.Add(dgvEmployees);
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

        private void LoadEmployeeData()
        {
            try
            {
                DataTable dt = _empService.GetAllEmployees();
                dgvEmployees.DataSource = dt;

                if (dgvEmployees.Columns.Contains("ID"))
                    dgvEmployees.Columns["ID"].Visible = false;

                if (dgvEmployees.Columns.Contains("EmployeeCode"))
                    dgvEmployees.Columns["EmployeeCode"].HeaderText = "Code";

                if (dgvEmployees.Columns.Contains("EmployeeName"))
                    dgvEmployees.Columns["EmployeeName"].HeaderText = "Full Name";

                if (dgvEmployees.Columns.Contains("DateJoined"))
                    dgvEmployees.Columns["DateJoined"].Visible = false;

                if (dgvEmployees.Columns.Contains("Address"))
                    dgvEmployees.Columns["Address"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employee data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterEmployees()
        {
            try
            {
                dgvEmployees.DataSource = _empService.SearchEmployees(txtSearch.Text);
            }
            catch { }
        }

        private void DgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];
                string code = row.Cells["EmployeeCode"].Value?.ToString() ?? "";

                txtEmployeeCode.Text = code;
                txtEmployeeName.Text = row.Cells["EmployeeName"].Value?.ToString() ?? "";

                string dept = row.Cells["Department"].Value?.ToString() ?? "";
                if (cmbDepartment.Items.Contains(dept)) cmbDepartment.SelectedItem = dept;

                txtDesignation.Text = row.Cells["Designation"].Value?.ToString() ?? "";

                string gender = row.Cells["Gender"].Value?.ToString() ?? "Male";
                if (cmbGender.Items.Contains(gender)) cmbGender.SelectedItem = gender;

                txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

                lblSelectedBadge.Text = $"Selected: {code}";
                lblSelectedBadge.ForeColor = AppTheme.StatusPresent;

                LoadEmployeePhoto(code);
            }
        }

        private void LoadEmployeePhoto(string employeeCode)
        {
            picEmployeePhoto.Image = null;
            try
            {
                // Check Dataset folder for registered face
                string datasetDir = Path.Combine(FaceTrainer.DatasetDirectory, employeeCode);
                if (Directory.Exists(datasetDir))
                {
                    string[] files = Directory.GetFiles(datasetDir, "*.jpg");
                    if (files.Length > 0)
                    {
                        using (var fs = new FileStream(files[0], FileMode.Open, FileAccess.Read))
                        {
                            picEmployeePhoto.Image = Image.FromStream(fs);
                            return;
                        }
                    }
                }

                // Check Faces directory (legacy)
                string legacyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Faces", employeeCode + ".jpg");
                if (File.Exists(legacyPath))
                {
                    using (var fs = new FileStream(legacyPath, FileMode.Open, FileAccess.Read))
                    {
                        picEmployeePhoto.Image = Image.FromStream(fs);
                    }
                }
            }
            catch { }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var emp = new Employee
            {
                EmployeeCode = txtEmployeeCode.Text.Trim(),
                EmployeeName = txtEmployeeName.Text.Trim(),
                Department = cmbDepartment.Text.Trim(),
                Designation = txtDesignation.Text.Trim(),
                Gender = cmbGender.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            string err;
            if (_empService.AddEmployee(emp, out err))
            {
                SoundHelper.PlaySuccess();
                MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployeeData();
            }
            else
            {
                SoundHelper.PlayError();
                MessageBox.Show(err, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            var emp = new Employee
            {
                EmployeeCode = txtEmployeeCode.Text.Trim(),
                EmployeeName = txtEmployeeName.Text.Trim(),
                Department = cmbDepartment.Text.Trim(),
                Designation = txtDesignation.Text.Trim(),
                Gender = cmbGender.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            string err;
            if (_empService.UpdateEmployee(emp, out err))
            {
                SoundHelper.PlaySuccess();
                MessageBox.Show("Employee updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployeeData();
            }
            else
            {
                SoundHelper.PlayError();
                MessageBox.Show(err, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            string code = txtEmployeeCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please select an employee first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult res = MessageBox.Show(
                $"Are you sure you want to delete employee '{code}' ({txtEmployeeName.Text})?\nThis action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                string err;
                if (_empService.DeleteEmployee(code, out err))
                {
                    SoundHelper.PlaySuccess();
                    MessageBox.Show("Employee deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadEmployeeData();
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
            txtEmployeeCode.Clear();
            txtEmployeeName.Clear();
            cmbDepartment.SelectedIndex = 0;
            txtDesignation.Clear();
            cmbGender.SelectedIndex = 0;
            txtPhone.Clear();
            txtEmail.Clear();
            picEmployeePhoto.Image = null;
            lblSelectedBadge.Text = "Mode: Creating New";
            lblSelectedBadge.ForeColor = AppTheme.PrimaryCyan;
            txtEmployeeCode.Focus();
        }

        private void BtnQuickCapture_Click(object sender, EventArgs e)
        {
            string code = txtEmployeeCode.Text.Trim();
            string name = txtEmployeeName.Text.Trim();
            string dept = cmbDepartment.Text.Trim();

            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please specify or select an Employee Code first before capturing faces.", "Select Employee", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Open FaceCapture form pre-populated
            FaceCapture captureForm = new FaceCapture();
            captureForm.SetTargetEmployee(code, name, dept);
            captureForm.ShowDialog();

            // Refresh photo after capture dialog closes
            LoadEmployeePhoto(code);
        }
    }
}