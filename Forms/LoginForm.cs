using AIPESAS.Helpers;
using AIPESAS.Services;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AIPESAS.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblError;
        private Label lblDbStatus;
        private Button btnLogin;
        private Button btnExit;
        private AuthService _authService = new AuthService();

        // Window drag variables
        private bool _dragging = false;
        private Point _dragCursorPoint;
        private Point _dragFormPoint;

        public LoginForm()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppTheme.PrimaryBlack;
            this.KeyPreview = true;
            this.KeyDown += LoginForm_KeyDown;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            BuildUI();
            txtUsername.Focus();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            // ============================================================
            // ROOT: TableLayoutPanel – 2 columns: Left hero (42%) | Right login (58%)
            // ============================================================
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.PrimaryBlack,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F)); // Left hero
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F)); // Right card
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.Controls.Add(root);

            // ============================================================
            // LEFT HERO BANNER - AC MILAN BLACK, RED & GOLD IDENTITY
            // ============================================================
            Panel leftBanner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.SidebarBlack,
                Margin = new Padding(0)
            };

            // Paint red/gold top accent and subtle vertical divider
            leftBanner.Paint += (s, e) =>
            {
                int w = leftBanner.Width;
                int h = leftBanner.Height;

                // Top red & gold bar
                using (SolidBrush bRed = new SolidBrush(AppTheme.MilanRed))
                using (SolidBrush bGold = new SolidBrush(AppTheme.Gold))
                {
                    e.Graphics.FillRectangle(bRed, 0, 0, w / 2, 4);
                    e.Graphics.FillRectangle(bGold, w / 2, 0, w / 2, 4);
                }

                // Right edge border
                using (Pen p = new Pen(AppTheme.DarkBorder, 1))
                {
                    e.Graphics.DrawLine(p, w - 1, 0, w - 1, h);
                }
            };

            // Allow dragging from left panel
            leftBanner.MouseDown += Form_MouseDown;
            leftBanner.MouseMove += Form_MouseMove;
            leftBanner.MouseUp += Form_MouseUp;

            // Center content in hero via inner TableLayoutPanel
            TableLayoutPanel heroContent = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.Transparent,
                Padding = new Padding(30, 0, 30, 0)
            };
            heroContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            heroContent.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));  // top spacer
            heroContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // logo
            heroContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // text block
            heroContent.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));  // bottom spacer
            heroContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // version footer

            PictureBox picLogo = new PictureBox
            {
                Size = new Size(90, 90),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = UIHelper.GetLogoImage(),
                Anchor = AnchorStyles.None,
                Margin = new Padding(0, 0, 0, 16)
            };
            heroContent.Controls.Add(picLogo, 0, 1);

            Panel heroText = new Panel
            {
                BackColor = Color.Transparent,
                AutoSize = true,
                Anchor = AnchorStyles.None,
                Size = new Size(380, 200)
            };

            // AIPESAS Branding
            Label lblAipesas = new Label
            {
                Text = "A  I  P  E  S  A  S",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.Gold,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(380, 24),
                Location = new Point(0, 0),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
            heroText.Controls.Add(lblAipesas);

            // Two-tone: SMART (White) + ATTENDANCE (Red) in tall condensed display typography
            Panel titleRow = new Panel
            {
                Size = new Size(380, 42),
                Location = new Point(0, 28),
                BackColor = Color.Transparent
            };
            Label lblSmart = new Label
            {
                Text = "SMART",
                Font = AppTheme.DisplayTitleLarge,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(56, 0),
                UseMnemonic = false
            };
            titleRow.Controls.Add(lblSmart);

            Label lblAttendance = new Label
            {
                Text = "ATTENDANCE",
                Font = AppTheme.DisplayTitleLarge,
                ForeColor = AppTheme.Red,
                AutoSize = true,
                Location = new Point(148, 0),
                UseMnemonic = false
            };
            titleRow.Controls.Add(lblAttendance);
            heroText.Controls.Add(titleRow);

            // Subtitle
            Label lblSubtitle = new Label
            {
                Text = "AI-POWERED FACIAL BIOMETRIC ATTENDANCE",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.SecondaryText,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(380, 22),
                Location = new Point(0, 80),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
            heroText.Controls.Add(lblSubtitle);

            Label lblDesc = new Label
            {
                Text = "Commercial-grade automated biometric verification\npowered by OpenCV, Haar Cascade & MySQL integration.",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.TextMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(380, 44),
                Location = new Point(0, 108),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
            heroText.Controls.Add(lblDesc);

            heroContent.Controls.Add(heroText, 0, 2);

            // Footer version
            Label lblVersion = new Label
            {
                Text = "Version 2.0 Enterprise Edition • 2026",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.TextMuted,
                TextAlign = ContentAlignment.BottomCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 20),
                UseMnemonic = false
            };
            heroContent.Controls.Add(lblVersion, 0, 4);

            leftBanner.Controls.Add(heroContent);
            root.Controls.Add(leftBanner, 0, 0);

            // ============================================================
            // RIGHT LOGIN CARD CONTAINER (Dark Workspace)
            // ============================================================
            Panel rightArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.PrimaryBlack,
                Margin = new Padding(0)
            };
            rightArea.MouseDown += Form_MouseDown;
            rightArea.MouseMove += Form_MouseMove;
            rightArea.MouseUp += Form_MouseUp;

            // Close button – anchored top-right
            btnExit = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = AppTheme.SecondaryText,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.MouseEnter += (s, e) => { btnExit.ForeColor = AppTheme.MilanRed; btnExit.BackColor = AppTheme.CardBg; };
            btnExit.MouseLeave += (s, e) => { btnExit.ForeColor = AppTheme.SecondaryText; btnExit.BackColor = Color.Transparent; };
            btnExit.Click += (s, e) => Application.Exit();
            rightArea.Controls.Add(btnExit);

            rightArea.Layout += (s, e) =>
            {
                btnExit.Location = new Point(rightArea.ClientSize.Width - btnExit.Width - 16, 16);
                btnExit.BringToFront();
            };

            // Center form content via TableLayoutPanel
            TableLayoutPanel loginCenter = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 1,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };
            loginCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            loginCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Centered Card Panel (CardBg #19191F with DarkBorder #303036)
            Panel loginCard = new Panel
            {
                Width = 460,
                Height = 490,
                BackColor = AppTheme.CardBg,
                Anchor = AnchorStyles.None,
                Padding = new Padding(32, 28, 32, 28)
            };
            UIHelper.ApplyCardStyle(loginCard);

            int cardPad = 32;
            int inputW = 460 - (cardPad * 2);

            // Card Header
            Label lblWelcome = new Label
            {
                Text = "Welcome Back",
                Font = AppTheme.DisplayHeader,
                ForeColor = Color.White,
                Location = new Point(cardPad, 26),
                AutoSize = true,
                UseMnemonic = false
            };
            loginCard.Controls.Add(lblWelcome);

            Label lblSignInPrompt = new Label
            {
                Text = "Sign in to access your administrative workspace.",
                Font = AppTheme.BodyRegular,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(cardPad, 64),
                AutoSize = true,
                UseMnemonic = false
            };
            loginCard.Controls.Add(lblSignInPrompt);

            // USERNAME FIELD
            Label lblUser = new Label
            {
                Text = "USERNAME",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(cardPad, 114),
                AutoSize = true,
                UseMnemonic = false
            };
            loginCard.Controls.Add(lblUser);

            Panel userBoxWrapper = new Panel
            {
                Location = new Point(cardPad, 138),
                Size = new Size(inputW, 44),
                BackColor = AppTheme.SecondaryBg
            };
            userBoxWrapper.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, userBoxWrapper.ClientRectangle,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid);
            };

            txtUsername = new TextBox
            {
                Location = new Point(14, 11),
                Size = new Size(inputW - 28, 24),
                BorderStyle = BorderStyle.None,
                BackColor = AppTheme.SecondaryBg,
                Font = AppTheme.BodyBold,
                ForeColor = Color.White
            };
            userBoxWrapper.Controls.Add(txtUsername);
            loginCard.Controls.Add(userBoxWrapper);

            // PASSWORD FIELD
            Label lblPwd = new Label
            {
                Text = "PASSWORD",
                Font = AppTheme.DisplayBadge,
                ForeColor = AppTheme.SecondaryText,
                Location = new Point(cardPad, 202),
                AutoSize = true,
                UseMnemonic = false
            };
            loginCard.Controls.Add(lblPwd);

            Panel pwdBoxWrapper = new Panel
            {
                Location = new Point(cardPad, 226),
                Size = new Size(inputW, 44),
                BackColor = AppTheme.SecondaryBg
            };
            pwdBoxWrapper.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, pwdBoxWrapper.ClientRectangle,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid);
            };

            txtPassword = new TextBox
            {
                Location = new Point(14, 11),
                Size = new Size(inputW - 28, 24),
                BorderStyle = BorderStyle.None,
                BackColor = AppTheme.SecondaryBg,
                Font = AppTheme.BodyBold,
                ForeColor = Color.White,
                PasswordChar = '•'
            };
            pwdBoxWrapper.Controls.Add(txtPassword);
            loginCard.Controls.Add(pwdBoxWrapper);

            // Error label
            lblError = new Label
            {
                Text = "",
                Font = AppTheme.SmallBold,
                ForeColor = AppTheme.Red,
                Location = new Point(cardPad, 280),
                Size = new Size(inputW, 20),
                AutoSize = false,
                UseMnemonic = false
            };
            loginCard.Controls.Add(lblError);

            // SIGN IN BUTTON (Red Primary)
            btnLogin = new Button
            {
                Text = "SIGN IN TO PORTAL",
                Location = new Point(cardPad, 306),
                Size = new Size(inputW, 48),
                BackColor = AppTheme.Red,
                ForeColor = Color.White,
                Font = AppTheme.DisplayButton,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                UseMnemonic = false
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => { btnLogin.BackColor = AppTheme.HoverRed; };
            btnLogin.MouseLeave += (s, e) => { btnLogin.BackColor = AppTheme.Red; };
            loginCard.Controls.Add(btnLogin);

            // DB status badge (Gold for Online, Red for Offline)
            string dbErr;
            bool isDbOnline = Database.Database.TestConnection(out dbErr);
            lblDbStatus = new Label
            {
                Text = isDbOnline ? "● MySQL Database Online (localhost/sas)" : "● MySQL Database Offline (Check Settings)",
                Font = AppTheme.SmallRegular,
                ForeColor = isDbOnline ? AppTheme.Gold : AppTheme.Red,
                Location = new Point(cardPad, 372),
                AutoSize = true,
                UseMnemonic = false
            };
            loginCard.Controls.Add(lblDbStatus);

            Label lblTip = new Label
            {
                Text = "Default Administrator: admin / admin123",
                Font = AppTheme.SmallRegular,
                ForeColor = AppTheme.TextMuted,
                Location = new Point(cardPad, 398),
                AutoSize = true,
                UseMnemonic = false
            };
            loginCard.Controls.Add(lblTip);

            loginCenter.Controls.Add(loginCard, 0, 0);
            rightArea.Controls.Add(loginCenter);
            root.Controls.Add(rightArea, 1, 0);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string user = txtUsername.Text.Trim();
            string pwd = txtPassword.Text.Trim();

            string err;
            if (_authService.Login(user, pwd, out err))
            {
                SoundHelper.PlaySuccess();
                DashboardForm dashboard = new DashboardForm();
                NavigationHelper.SwitchTo(this, dashboard);
            }
            else
            {
                SoundHelper.PlayError();
                lblError.Text = err;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnLogin_Click(btnLogin, EventArgs.Empty);
            }
        }

        // Draggable window support
        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragCursorPoint = Cursor.Position;
                _dragFormPoint = this.Location;
            }
        }

        private void Form_MouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging)
            {
                Point diff = Point.Subtract(Cursor.Position, new Size(_dragCursorPoint));
                this.Location = Point.Add(_dragFormPoint, new Size(diff));
            }
        }

        private void Form_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }
    }
}
