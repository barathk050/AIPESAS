using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace AIPESAS.Helpers
{
    public static class UIHelper
    {
        // ============================================================
        // FORM WINDOW STYLING
        // ============================================================
        public static void ApplyWindowStyle(Form form, string title = "Smart Attendance System")
        {
            form.AutoScaleMode = AutoScaleMode.None;
            form.Text = title;
            form.Font = AppTheme.BodyRegular;
            form.BackColor = AppTheme.AppBackground;
            form.ForeColor = AppTheme.PrimaryText;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.WindowState = FormWindowState.Maximized;
            form.MinimumSize = new Size(AppTheme.StandardWindowWidth, AppTheme.StandardWindowHeight);
            form.MaximizeBox = true;
            form.StartPosition = FormStartPosition.CenterScreen;

            // Load Application Icon if available
            try
            {
                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "app_icon.ico");
                if (!File.Exists(iconPath))
                {
                    iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "app_icon.ico");
                }

                if (File.Exists(iconPath))
                {
                    form.Icon = new Icon(iconPath);
                }
            }
            catch { }
        }

        // ============================================================
        // DATAGRIDVIEW STYLING - Premium Dark Enterprise Grid
        // ============================================================
        public static void ApplyDataGridStyle(DataGridView dgv)
        {
            if (dgv == null) return;

            // Double buffering to eliminate flicker
            try
            {
                typeof(DataGridView).InvokeMember("DoubleBuffered",
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                    null, dgv, new object[] { true });
            }
            catch { }

            dgv.BackgroundColor = AppTheme.CardBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = AppTheme.DarkBorder;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.SidebarBlack;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = AppTheme.DisplayButton;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            dgv.ColumnHeadersHeight = 44;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = AppTheme.CardBg;
            dgv.DefaultCellStyle.ForeColor = AppTheme.PrimaryText;
            dgv.DefaultCellStyle.Font = AppTheme.BodyRegular;
            dgv.DefaultCellStyle.SelectionBackColor = AppTheme.MilanRed;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.SecondaryBg;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = AppTheme.PrimaryText;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = AppTheme.MilanRed;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            dgv.RowTemplate.Height = 40;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static void ApplyTableStyle(DataGridView dgv)
        {
            ApplyDataGridStyle(dgv);
        }

        // ============================================================
        // BUTTON STYLING - Athletic Condensed Typography
        // ============================================================
        public static void ApplyButtonStyle(Button btn, Color? backColor = null, Color? foreColor = null)
        {
            if (btn == null) return;

            Color baseColor = backColor ?? AppTheme.MilanRed;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = baseColor;
            btn.ForeColor = foreColor ?? Color.White;
            btn.Font = AppTheme.DisplayButton;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.UseMnemonic = false;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = baseColor == AppTheme.MilanRed ? AppTheme.HoverRed : ControlPaint.Light(baseColor, 0.15f);
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = baseColor;
            };
        }

        public static void ApplySecondaryButtonStyle(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = AppTheme.DarkBorder;
            btn.FlatAppearance.BorderSize = 1;
            btn.BackColor = AppTheme.SecondaryBg;
            btn.ForeColor = Color.White;
            btn.Font = AppTheme.DisplayButton;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.UseMnemonic = false;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(45, 45, 54);
                btn.FlatAppearance.BorderColor = AppTheme.Gold;
                btn.ForeColor = AppTheme.Gold;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = AppTheme.SecondaryBg;
                btn.FlatAppearance.BorderColor = AppTheme.DarkBorder;
                btn.ForeColor = Color.White;
            };
        }

        public static void ApplyGoldButtonStyle(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = AppTheme.Gold;
            btn.ForeColor = Color.Black;
            btn.Font = AppTheme.DisplayButton;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.UseMnemonic = false;

            btn.MouseEnter += (s, e) => { btn.BackColor = AppTheme.GoldHover; };
            btn.MouseLeave += (s, e) => { btn.BackColor = AppTheme.Gold; };
        }

        public static void ApplyDangerButtonStyle(Button btn)
        {
            ApplyButtonStyle(btn, AppTheme.MilanRed, Color.White);
        }

        public static void ApplySuccessButtonStyle(Button btn)
        {
            ApplyButtonStyle(btn, AppTheme.StatusPresent, Color.White);
        }

        // ============================================================
        // CARD PANEL STYLING - Dark Charcoal with Subtle Borders
        // ============================================================
        public static void ApplyCardStyle(Panel panel)
        {
            if (panel == null) return;
            panel.BackColor = AppTheme.CardBg;
            panel.BorderStyle = BorderStyle.None;
            panel.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid,
                    AppTheme.DarkBorder, 1, ButtonBorderStyle.Solid);
            };
        }

        // ============================================================
        // TEXTBOX INPUT STYLING
        // ============================================================
        public static void ApplyInputStyle(TextBox txt)
        {
            if (txt == null) return;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = AppTheme.BodyRegular;
            txt.BackColor = AppTheme.SecondaryBg;
            txt.ForeColor = Color.White;

            txt.Enter += (s, e) =>
            {
                txt.BackColor = Color.FromArgb(42, 42, 50);
            };
            txt.Leave += (s, e) =>
            {
                txt.BackColor = AppTheme.SecondaryBg;
            };
        }

        // ============================================================
        // IMAGE ASSET RETRIEVAL
        // ============================================================
        public static Image GetLogoImage()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");
                if (!File.Exists(path))
                {
                    path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "logo.png");
                }

                if (File.Exists(path))
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        return Image.FromStream(fs);
                    }
                }
            }
            catch { }
            return null;
        }
    }
}
