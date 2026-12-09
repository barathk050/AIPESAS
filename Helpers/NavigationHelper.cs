using AIPESAS.Forms;
using AIPESAS.FaceRecognition;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AIPESAS.Helpers
{
    public static class NavigationHelper
    {
        private static bool _isNavigating = false;

        // Persistent sidebar collapsed state across all forms
        public static bool IsSidebarCollapsed { get; set; } = false;
        public static event Action OnSidebarToggled;

        public static void ToggleSidebar()
        {
            IsSidebarCollapsed = !IsSidebarCollapsed;
            OnSidebarToggled?.Invoke();
        }

        public static void NavigateTo(Form currentForm, string targetModule)
        {
            if (currentForm == null) return;

            Form targetForm = null;

            switch (targetModule.ToLower())
            {
                case "dashboard":
                    if (currentForm is DashboardForm) return;
                    targetForm = new DashboardForm();
                    break;

                case "employee":
                case "employees":
                    if (currentForm is EmployeeForm) return;
                    targetForm = new EmployeeForm();
                    break;

                case "attendance":
                    if (currentForm is AttendanceForm) return;
                    targetForm = new AttendanceForm();
                    break;

                case "facerecognition":
                case "recognize":
                case "kiosk":
                    if (currentForm is FaceRecognizer) return;
                    targetForm = new FaceRecognizer();
                    break;

                case "facecapture":
                case "enroll":
                    if (currentForm is FaceCapture) return;
                    targetForm = new FaceCapture();
                    break;

                case "reports":
                case "report":
                    if (currentForm is ReportForm) return;
                    targetForm = new ReportForm();
                    break;

                case "settings":
                    if (currentForm is SettingsForm) return;
                    targetForm = new SettingsForm();
                    break;

                case "logout":
                    DialogResult res = MessageBox.Show(
                        "Are you sure you want to log out of AIPESAS?",
                        "Confirm Sign Out",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (res == DialogResult.Yes)
                    {
                        Services.AuthService.Logout();
                        targetForm = new LoginForm();
                    }
                    else
                    {
                        return;
                    }
                    break;

                default:
                    return;
            }

            if (targetForm != null)
            {
                SwitchTo(currentForm, targetForm);
            }
        }

        public static void SwitchTo(Form currentForm, Form targetForm)
        {
            if (targetForm == null || currentForm == null) return;

            _isNavigating = true;

            // Preserve maximized state across navigation
            targetForm.WindowState = currentForm.WindowState;
            if (currentForm.WindowState != FormWindowState.Maximized)
            {
                targetForm.StartPosition = FormStartPosition.Manual;
                targetForm.Location = currentForm.Location;
                targetForm.Size = currentForm.Size;
            }
            else
            {
                targetForm.StartPosition = FormStartPosition.CenterScreen;
            }

            if (Program.AppContext != null)
            {
                Program.AppContext.MainForm = targetForm;
            }

            // Hook close event to cleanly exit process when user clicks [X]
            targetForm.FormClosing += (s, e) =>
            {
                if (!_isNavigating && e.CloseReason == CloseReason.UserClosing)
                {
                    Application.Exit();
                }
            };

            targetForm.Show();
            currentForm.Close();

            _isNavigating = false;
        }

        private class NavItemDef
        {
            public string Id { get; set; }
            public string Icon { get; set; }
            public string Label { get; set; }
            public Action Action { get; set; }
            public Button ButtonRef { get; set; }
        }

        public static Panel CreateStandardSidebar(Form form, string activeModule)
        {
            int currentWidth = IsSidebarCollapsed ? AppTheme.SidebarCollapsedWidth : AppTheme.SidebarWidth;

            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = currentWidth,
                BackColor = AppTheme.SidebarBlack
            };

            // ============================================================
            // BRAND PANEL - AIPESAS | SMART ATTENDANCE (102px)
            // Athletic Condensed Sporty Branding
            // ============================================================
            Panel brandPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 102,
                BackColor = AppTheme.SidebarBlack,
                Padding = new Padding(0)
            };

            // Application Logo
            PictureBox picLogo = new PictureBox
            {
                Size = new Size(38, 38),
                Location = IsSidebarCollapsed ? new Point(15, 24) : new Point(14, 24),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = UIHelper.GetLogoImage()
            };
            brandPanel.Controls.Add(picLogo);

            // Subtitle 1: AIPESAS product identity (Gold, condensed athletic tracking)
            Label lblAipesas = new Label
            {
                Text = "A I P E S A S",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                Location = new Point(58, 16),
                AutoSize = true,
                UseMnemonic = false,
                Visible = !IsSidebarCollapsed
            };
            brandPanel.Controls.Add(lblAipesas);

            // Title: SMART (White) + ATTENDANCE (Red) in tall sporty condensed font
            Label lblSmart = new Label
            {
                Text = "SMART",
                Font = AppTheme.DisplaySubheader,
                ForeColor = Color.White,
                Location = new Point(58, 34),
                AutoSize = true,
                UseMnemonic = false,
                Visible = !IsSidebarCollapsed
            };
            brandPanel.Controls.Add(lblSmart);

            Label lblAttendance = new Label
            {
                Text = "ATTENDANCE",
                Font = AppTheme.DisplaySubheader,
                ForeColor = AppTheme.Red,
                Location = new Point(116, 34),
                AutoSize = true,
                UseMnemonic = false,
                Visible = !IsSidebarCollapsed
            };
            brandPanel.Controls.Add(lblAttendance);

            // Subtitle: AI Facial Biometric System
            Label lblAppSub = new Label
            {
                Text = "AI Face Biometric System",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(59, 64),
                AutoSize = true,
                UseMnemonic = false,
                Visible = !IsSidebarCollapsed
            };
            brandPanel.Controls.Add(lblAppSub);

            // Red & Gold accent divider line at bottom of brand panel
            Panel div = new Panel
            {
                Height = 2,
                Dock = DockStyle.Bottom,
                BackColor = AppTheme.DarkBorder
            };
            div.Paint += (s, e) =>
            {
                int w = div.Width;
                using (SolidBrush bRed = new SolidBrush(AppTheme.Red))
                using (SolidBrush bGold = new SolidBrush(AppTheme.Gold))
                {
                    e.Graphics.FillRectangle(bRed, 0, 0, w / 2, 2);
                    e.Graphics.FillRectangle(bGold, w / 2, 0, w / 2, 2);
                }
            };
            brandPanel.Controls.Add(div);

            // ============================================================
            // MENU CONTAINER - Clean buttons, sporty condensed typography
            // ============================================================
            Panel menuContainer = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = false,
                BackColor = AppTheme.SidebarBlack,
                Padding = new Padding(0)
            };

            ToolTip navToolTip = new ToolTip
            {
                InitialDelay = 150,
                ReshowDelay = 100,
                AutoPopDelay = 4000
            };

            List<NavItemDef> navItems = new List<NavItemDef>
            {
                new NavItemDef { Id = "Dashboard", Icon = "▣", Label = "Dashboard", Action = () => NavigateTo(form, "dashboard") },
                new NavItemDef { Id = "Employees", Icon = "◆", Label = "Employee Directory", Action = () => NavigateTo(form, "employees") },
                new NavItemDef { Id = "Attendance", Icon = "■", Label = "Attendance Logs", Action = () => NavigateTo(form, "attendance") },
                new NavItemDef { Id = "FaceRecognition", Icon = "◎", Label = "AI Attendance Kiosk", Action = () => NavigateTo(form, "facerecognition") },
                new NavItemDef { Id = "FaceCapture", Icon = "◉", Label = "Face Enrollment", Action = () => NavigateTo(form, "facecapture") },
                new NavItemDef { Id = "Reports", Icon = "▲", Label = "Reports & Analytics", Action = () => NavigateTo(form, "reports") },
                new NavItemDef { Id = "Settings", Icon = "⚙", Label = "Database & Settings", Action = () => NavigateTo(form, "settings") }
            };

            int y = 14;
            foreach (var item in navItems)
            {
                bool isActive = string.Equals(item.Id, activeModule, StringComparison.OrdinalIgnoreCase);

                Button btn = new Button
                {
                    Location = new Point(10, y),
                    Size = IsSidebarCollapsed ? new Size(48, 44) : new Size(220, 44),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = IsSidebarCollapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft,
                    Padding = IsSidebarCollapsed ? new Padding(0) : new Padding(14, 0, 0, 0),
                    Font = AppTheme.DisplayNav,
                    ForeColor = isActive ? Color.White : Color.FromArgb(212, 212, 216),
                    BackColor = isActive ? AppTheme.Red : Color.Transparent,
                    Text = IsSidebarCollapsed ? item.Icon : $"{item.Icon}   {item.Label}",
                    Cursor = Cursors.Hand,
                    UseMnemonic = false
                };
                btn.FlatAppearance.BorderSize = 0;

                if (IsSidebarCollapsed)
                {
                    navToolTip.SetToolTip(btn, item.Label);
                }

                if (!isActive)
                {
                    btn.MouseEnter += (s, e) =>
                    {
                        btn.BackColor = AppTheme.SecondaryBg;
                        btn.ForeColor = AppTheme.HoverRed;
                    };
                    btn.MouseLeave += (s, e) =>
                    {
                        btn.BackColor = Color.Transparent;
                        btn.ForeColor = Color.FromArgb(212, 212, 216);
                    };
                }

                btn.Click += (s, e) => item.Action?.Invoke();
                item.ButtonRef = btn;
                menuContainer.Controls.Add(btn);

                y += 48;
            }

            // ============================================================
            // BOTTOM SIGN OUT PANEL
            // ============================================================
            Panel bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = AppTheme.SidebarBlack,
                Padding = new Padding(10, 12, 10, 12)
            };

            Button btnLogout = new Button
            {
                Text = IsSidebarCollapsed ? "➔" : "➔   Sign Out",
                Size = IsSidebarCollapsed ? new Size(48, 44) : new Size(220, 44),
                Location = new Point(10, 12),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppTheme.DisplayButton,
                BackColor = AppTheme.CardBg,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            btnLogout.FlatAppearance.BorderColor = AppTheme.DarkBorder;
            btnLogout.FlatAppearance.BorderSize = 1;
            if (IsSidebarCollapsed)
            {
                navToolTip.SetToolTip(btnLogout, "Sign Out of AIPESAS");
            }

            btnLogout.Click += (s, e) => NavigateTo(form, "logout");
            btnLogout.MouseEnter += (s, e) =>
            {
                btnLogout.BackColor = AppTheme.Red;
                btnLogout.FlatAppearance.BorderColor = AppTheme.Red;
            };
            btnLogout.MouseLeave += (s, e) =>
            {
                btnLogout.BackColor = AppTheme.CardBg;
                btnLogout.FlatAppearance.BorderColor = AppTheme.DarkBorder;
            };

            bottomPanel.Controls.Add(btnLogout);

            // ============================================================
            // CRUCIAL WINFORMS DOCKING ORDER:
            // 1. menuContainer (DockStyle.Fill) added FIRST
            // 2. bottomPanel (DockStyle.Bottom) added SECOND
            // 3. brandPanel (DockStyle.Top) added THIRD
            // ============================================================
            sidebar.Controls.Add(menuContainer);
            sidebar.Controls.Add(bottomPanel);
            sidebar.Controls.Add(brandPanel);

            // Animation Timer for Smooth Hamburger Toggle
            Timer animTimer = new Timer { Interval = 12 };
            int targetWidth = currentWidth;

            Action applyCollapsedLayout = () =>
            {
                bool collapsed = IsSidebarCollapsed;
                picLogo.Location = collapsed ? new Point(15, 24) : new Point(14, 24);
                lblAipesas.Visible = !collapsed;
                lblSmart.Visible = !collapsed;
                lblAttendance.Visible = !collapsed;
                lblAppSub.Visible = !collapsed;

                foreach (var item in navItems)
                {
                    if (item.ButtonRef != null)
                    {
                        item.ButtonRef.Size = collapsed ? new Size(48, 44) : new Size(220, 44);
                        item.ButtonRef.TextAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                        item.ButtonRef.Padding = collapsed ? new Padding(0) : new Padding(14, 0, 0, 0);
                        item.ButtonRef.Text = collapsed ? item.Icon : $"{item.Icon}   {item.Label}";

                        if (collapsed)
                        {
                            navToolTip.SetToolTip(item.ButtonRef, item.Label);
                        }
                        else
                        {
                            navToolTip.SetToolTip(item.ButtonRef, "");
                        }
                    }
                }

                btnLogout.Size = collapsed ? new Size(48, 44) : new Size(220, 44);
                btnLogout.Text = collapsed ? "➔" : "➔   Sign Out";
                if (collapsed)
                {
                    navToolTip.SetToolTip(btnLogout, "Sign Out of AIPESAS");
                }
                else
                {
                    navToolTip.SetToolTip(btnLogout, "");
                }
            };

            animTimer.Tick += (s, e) =>
            {
                int diff = targetWidth - sidebar.Width;
                if (Math.Abs(diff) <= 28)
                {
                    sidebar.Width = targetWidth;
                    animTimer.Stop();
                    applyCollapsedLayout();
                }
                else
                {
                    sidebar.Width += Math.Sign(diff) * 28;
                }
            };

            Action toggleHandler = () =>
            {
                targetWidth = IsSidebarCollapsed ? AppTheme.SidebarCollapsedWidth : AppTheme.SidebarWidth;
                if (IsSidebarCollapsed)
                {
                    applyCollapsedLayout();
                }
                animTimer.Start();
            };

            OnSidebarToggled += toggleHandler;

            form.FormClosed += (s, e) =>
            {
                OnSidebarToggled -= toggleHandler;
                animTimer.Stop();
                animTimer.Dispose();
            };

            return sidebar;
        }

        public static Panel CreateStandardHeader(string pageTitle, string breadcrumb = "AIPESAS Smart Attendance")
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = AppTheme.HeaderHeight,
                BackColor = AppTheme.SidebarBlack,
                Padding = new Padding(14, 10, 20, 10)
            };

            // Dark border line at bottom
            Panel btmBorder = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = AppTheme.DarkBorder
            };
            header.Controls.Add(btmBorder);

            // Hamburger Menu Button (☰)
            Button btnHamburger = new Button
            {
                Text = "☰",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(12, 13),
                Size = new Size(38, 38),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            btnHamburger.FlatAppearance.BorderSize = 0;
            btnHamburger.MouseEnter += (s, e) =>
            {
                btnHamburger.BackColor = AppTheme.CardBg;
                btnHamburger.ForeColor = AppTheme.Red;
            };
            btnHamburger.MouseLeave += (s, e) =>
            {
                btnHamburger.BackColor = Color.Transparent;
                btnHamburger.ForeColor = Color.White;
            };
            btnHamburger.Click += (s, e) =>
            {
                ToggleSidebar();
            };

            ToolTip tt = new ToolTip();
            tt.SetToolTip(btnHamburger, "Toggle Sidebar (Collapse / Expand)");
            header.Controls.Add(btnHamburger);

            // Right Info Pills: Live Clock + DB Status + User
            FlowLayoutPanel rightPillPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 14, 0, 0)
            };

            // User Profile Pill - Premium Gold Crown/User Detail
            Label lblUser = new Label
            {
                Text = $"★  {Services.AuthService.CurrentUser?.Username ?? "Administrator"}",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(12, 6, 12, 6),
                AutoSize = true,
                Margin = new Padding(8, 0, 0, 0),
                BorderStyle = BorderStyle.FixedSingle,
                UseMnemonic = false
            };
            rightPillPanel.Controls.Add(lblUser);

            // Live Clock Label
            Label lblClock = new Label
            {
                Text = $"●  {DateTime.Now:hh:mm:ss tt}",
                Font = AppTheme.DisplayBadge,
                ForeColor = Color.White,
                BackColor = AppTheme.CardBg,
                Padding = new Padding(10, 6, 10, 6),
                AutoSize = true,
                Margin = new Padding(8, 0, 0, 0),
                BorderStyle = BorderStyle.FixedSingle,
                UseMnemonic = false
            };
            rightPillPanel.Controls.Add(lblClock);

            // Timer to tick clock
            Timer clockTimer = new Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = $"●  {DateTime.Now:hh:mm:ss tt}";
            };
            clockTimer.Start();

            // DB Status Badge - Strictly Gold for Online, Red for Offline
            string dbErr;
            bool isDbOnline = Database.Database.TestConnection(out dbErr);
            Label lblDbStatus = new Label
            {
                Text = isDbOnline ? "●  MySQL Online" : "●  MySQL Offline",
                Font = AppTheme.DisplayBadge,
                ForeColor = isDbOnline ? AppTheme.Gold : AppTheme.Red,
                BackColor = isDbOnline ? AppTheme.GoldBadgeBg : AppTheme.RedBadgeBg,
                Padding = new Padding(10, 6, 10, 6),
                AutoSize = true,
                Margin = new Padding(8, 0, 0, 0),
                BorderStyle = BorderStyle.FixedSingle,
                UseMnemonic = false
            };
            rightPillPanel.Controls.Add(lblDbStatus);

            header.Controls.Add(rightPillPanel);

            // Page Titles: Clean White Title in Tall Sporty Condensed Font + Secondary Text
            Label lblTitle = new Label
            {
                Text = pageTitle,
                Font = AppTheme.DisplayHeader,
                ForeColor = Color.White,
                Location = new Point(58, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            header.Controls.Add(lblTitle);

            Label lblSub = new Label
            {
                Text = breadcrumb,
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(60, 38),
                AutoSize = true,
                UseMnemonic = false
            };
            header.Controls.Add(lblSub);

            return header;
        }

        public static Panel SetupFormShell(Form form, string activeModule, string pageTitle, string breadcrumb, out Panel contentPanel)
        {
            form.Controls.Clear();

            // 1. Main Canvas (DockStyle.Fill) added FIRST
            Panel mainCanvas = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.AppBackground
            };
            form.Controls.Add(mainCanvas);

            // 2. Sidebar (DockStyle.Left) added SECOND
            Panel sidebar = CreateStandardSidebar(form, activeModule);
            form.Controls.Add(sidebar);

            // 3. contentPanel (DockStyle.Fill) inside mainCanvas added FIRST
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.AppBackground
            };
            mainCanvas.Controls.Add(contentPanel);

            // 4. header (DockStyle.Top) inside mainCanvas added SECOND
            Panel header = CreateStandardHeader(pageTitle, breadcrumb);
            mainCanvas.Controls.Add(header);

            return mainCanvas;
        }
    }
}
