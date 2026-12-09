using System;
using System.Drawing;

namespace AIPESAS.Helpers
{
    public static class AppTheme
    {
        // ============================================================
        // STRICT FOUR-COLOR PALETTE (RED, BLACK, GOLD, WHITE)
        // Strictly zero blue, cyan, green, purple, orange.
        // ============================================================

        // 1. Black & Deep Charcoal Shades
        public static readonly Color Black = Color.FromArgb(11, 11, 13);              // #0B0B0D - Main App Background
        public static readonly Color SidebarBlack = Color.FromArgb(16, 16, 20);       // #101014 - Sidebar & Main Top Headers
        public static readonly Color CardBg = Color.FromArgb(25, 25, 31);             // #19191F - Content Cards, Panels & Containers
        public static readonly Color SecondaryBg = Color.FromArgb(34, 34, 40);         // #222228 - Inputs, Alternating Grid Rows
        public static readonly Color DarkBorder = Color.FromArgb(48, 48, 54);          // #303036 - Card & Field Borders, Dividers

        // 2. Red (#E31B23) & Tonal Shades
        public static readonly Color Red = Color.FromArgb(227, 27, 35);               // #E31B23 - Primary Actions, Active Nav, Danger/Absent
        public static readonly Color HoverRed = Color.FromArgb(255, 48, 56);          // #FF3038 - Button Hover State
        public static readonly Color DarkRed = Color.FromArgb(185, 20, 27);           // #B9141B - Pressed / Deep Accent
        public static readonly Color RedBadgeBg = Color.FromArgb(62, 18, 20);          // Red Container / Badge Fill

        // 3. Gold (#D4AF37) & Tonal Shades
        public static readonly Color Gold = Color.FromArgb(212, 175, 55);             // #D4AF37 - Premium Accents, Key Stats, Present/Online
        public static readonly Color GoldHover = Color.FromArgb(235, 198, 78);        // Brighter Gold for Hover
        public static readonly Color GoldBadgeBg = Color.FromArgb(50, 42, 16);        // Dark Gold Badge Fill

        // 4. White (#FFFFFF) & Tonal Shades
        public static readonly Color White = Color.FromArgb(255, 255, 255);          // #FFFFFF - Primary Headings, Text & Icons
        public static readonly Color SecondaryText = Color.FromArgb(161, 161, 170);  // #A1A1AA - Clean Light-Grey for Subtitles & Meta
        public static readonly Color TextMuted = Color.FromArgb(113, 113, 122);       // #71717A - Muted Metadata

        // Standard Theme Aliases
        public static readonly Color AppBackground = Black;
        public static readonly Color PrimaryBlack = Black;
        public static readonly Color CardBackground = CardBg;
        public static readonly Color CardHover = SecondaryBg;
        public static readonly Color BorderColor = DarkBorder;
        public static readonly Color MilanRed = Red;
        public static readonly Color PrimaryRed = Red;
        public static readonly Color PrimaryText = White;
        public static readonly Color TextPrimary = White;
        public static readonly Color TextSecondary = SecondaryText;
        public static readonly Color TextWhite = White;
        public static readonly Color TextGold = Gold;

        // Legacy compatibility mappings (re-routed strictly to 4 colors)
        public static readonly Color NavyDark = SidebarBlack;
        public static readonly Color NavyMedium = CardBg;
        public static readonly Color NavyLight = DarkBorder;
        public static readonly Color PrimaryCyan = Gold;
        public static readonly Color PrimaryBlue = Red;
        public static readonly Color PrimaryDark = DarkRed;
        public static readonly Color AccentGlow = Gold;

        // Status & Functional Colors (strictly restricted to Gold, Red, White, Black)
        public static readonly Color StatusPresent = Gold;                            // Present / Success uses Gold (#D4AF37)
        public static readonly Color StatusPresentBg = GoldBadgeBg;
        public static readonly Color StatusAbsent = Red;                              // Absent / Danger uses Red (#E31B23)
        public static readonly Color StatusAbsentBg = RedBadgeBg;
        public static readonly Color StatusWarning = Gold;                            // Warning uses Gold (#D4AF37)
        public static readonly Color StatusLeave = Gold;
        public static readonly Color StatusLeaveBg = GoldBadgeBg;
        public static readonly Color StatusLate = Red;

        // Table Selection
        public static readonly Color TableSelection = RedBadgeBg;
        public static readonly Color TableSelectionText = White;

        // ============================================================
        // SPORTY CONDENSED TYPOGRAPHY HIERARCHY
        // Inspired by AC Milan 125th Anniversary Kit Specimen
        // Display: Agency FB (tall, condensed, bold geometric athletic lettering)
        // Body: Segoe UI (clean, highly readable interface typography)
        // ============================================================
        private static readonly string DisplayFontFamily = ResolveDisplayFont();

        private static string ResolveDisplayFont()
        {
            try
            {
                using (var test = new Font("Agency FB", 12F, FontStyle.Bold))
                {
                    if (test.Name.Equals("Agency FB", StringComparison.OrdinalIgnoreCase))
                        return "Agency FB";
                }
            }
            catch { }

            try
            {
                using (var test = new Font("Bahnschrift Condensed", 12F, FontStyle.Bold))
                {
                    if (test.Name.Equals("Bahnschrift Condensed", StringComparison.OrdinalIgnoreCase))
                        return "Bahnschrift Condensed";
                }
            }
            catch { }

            return "Segoe UI";
        }

        // Display Typography (Headings, Stats, Buttons, Navigation)
        public static readonly Font DisplayTitleLarge = new Font(DisplayFontFamily, 22F, FontStyle.Bold);     // Large Portal / Brand Titles
        public static readonly Font DisplayHeader = new Font(DisplayFontFamily, 17F, FontStyle.Bold);         // Page Headers
        public static readonly Font DisplaySubheader = new Font(DisplayFontFamily, 14F, FontStyle.Bold);      // Section / Card Headers
        public static readonly Font DisplayStatNumber = new Font(DisplayFontFamily, 28F, FontStyle.Bold);    // Tall Metric Numbers
        public static readonly Font DisplayButton = new Font(DisplayFontFamily, 13F, FontStyle.Bold);         // Action Buttons
        public static readonly Font DisplayNav = new Font(DisplayFontFamily, 12.5F, FontStyle.Bold);          // Sidebar Navigation Buttons
        public static readonly Font DisplayBadge = new Font(DisplayFontFamily, 10F, FontStyle.Bold);          // Uppercase Tag Badges

        // Body & Data Typography (Readability Preserved)
        public static readonly Font HeaderLarge = DisplayHeader;
        public static readonly Font HeaderMedium = DisplaySubheader;
        public static readonly Font Subheader = DisplaySubheader;
        public static readonly Font BodyRegular = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BodyBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font SmallRegular = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font SmallBold = new Font("Segoe UI", 8.5F, FontStyle.Bold);

        // Standard Dimensions
        public const int StandardWindowWidth = 1280;
        public const int StandardWindowHeight = 780;
        public const int SidebarWidth = 240;
        public const int SidebarCollapsedWidth = 68;
        public const int HeaderHeight = 65;
    }
}
