using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ColorPicker
{
    /// <summary>
    /// Colors of a theme
    /// </summary>
    public sealed class ThemePalette
    {
        public bool IsDark { get; set; }
        public Color Background { get; set; }
        public Color Surface { get; set; }
        public Color SurfaceHover { get; set; }
        public Color Border { get; set; }
        public Color Text { get; set; }
        public Color TextMuted { get; set; }
        public Color Accent { get; set; }
        public Color AccentHover { get; set; }
        public Color AccentText { get; set; }
        public Color Danger { get; set; }
        public Color Success { get; set; }
    }

    /// <summary>
    /// How Theme.ApplyTo colors a control
    /// </summary>
    public enum ThemeRole
    {
        /// <summary>Container on the window background / normal text</summary>
        Default,
        /// <summary>Container drawn as a card</summary>
        Surface,
        /// <summary>Secondary text</summary>
        Muted,
        /// <summary>Colors set by the view itself (not touched by the theme)</summary>
        Manual
    }

    /// <summary>
    /// Current theme (light / dark) and shared fonts
    /// </summary>
    public static class Theme
    {
        private class RoleBox
        {
            public ThemeRole Role;
        }

        private static readonly ConditionalWeakTable<Control, RoleBox> Roles = new ConditionalWeakTable<Control, RoleBox>();

        public static readonly ThemePalette DarkPalette = new ThemePalette
        {
            IsDark = true,
            Background = Color.FromArgb(0x1E, 0x1F, 0x22),
            Surface = Color.FromArgb(0x2B, 0x2D, 0x31),
            SurfaceHover = Color.FromArgb(0x36, 0x38, 0x3E),
            Border = Color.FromArgb(0x41, 0x43, 0x4A),
            Text = Color.FromArgb(0xF2, 0xF3, 0xF5),
            TextMuted = Color.FromArgb(0xA0, 0xA4, 0xAB),
            Accent = Color.FromArgb(0x5B, 0x8D, 0xEF),
            AccentHover = Color.FromArgb(0x78, 0xA2, 0xF2),
            AccentText = Color.White,
            Danger = Color.FromArgb(0xF0, 0x6A, 0x63),
            Success = Color.FromArgb(0x4C, 0xC2, 0x5E)
        };

        public static readonly ThemePalette LightPalette = new ThemePalette
        {
            IsDark = false,
            Background = Color.FromArgb(0xF4, 0xF5, 0xF7),
            Surface = Color.White,
            SurfaceHover = Color.FromArgb(0xE8, 0xEA, 0xEE),
            Border = Color.FromArgb(0xD5, 0xD8, 0xDE),
            Text = Color.FromArgb(0x1F, 0x23, 0x28),
            TextMuted = Color.FromArgb(0x65, 0x6D, 0x76),
            Accent = Color.FromArgb(0x2F, 0x6F, 0xEB),
            AccentHover = Color.FromArgb(0x1F, 0x5C, 0xD6),
            AccentText = Color.White,
            Danger = Color.FromArgb(0xCF, 0x22, 0x2E),
            Success = Color.FromArgb(0x1A, 0x7F, 0x37)
        };

        public static readonly Font BodyFont = new Font("Segoe UI", 9F);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.25F);
        public static readonly Font BoldFont = new Font("Segoe UI Semibold", 9F);
        public static readonly Font TitleFont = new Font("Segoe UI Semibold", 11.25F);
        public static readonly Font SectionFont = new Font("Segoe UI Semibold", 9.75F);
        public static readonly Font BigFont = new Font("Segoe UI Semibold", 18F);
        public static readonly Font MonoFont = new Font("Consolas", 10F);
        public static readonly Font SymbolFont = new Font("Segoe UI Symbol", 10F);

        private static ThemeMode _mode = ThemeMode.System;

        public static ThemePalette Current { get; private set; } = DarkPalette;

        /// <summary>
        /// Raised after the palette changed
        /// </summary>
        public static event EventHandler Changed;

        static Theme()
        {
            // Follow Windows when the user switches between light and dark mode
            SystemEvents.UserPreferenceChanged += (s, e) =>
            {
                if (_mode == ThemeMode.System && e.Category == UserPreferenceCategory.General)
                {
                    Apply(ThemeMode.System);
                }
            };
        }

        public static void Apply(ThemeMode mode)
        {
            _mode = mode;
            bool dark = mode == ThemeMode.Dark || (mode == ThemeMode.System && SystemUsesDarkTheme());
            ThemePalette palette = dark ? DarkPalette : LightPalette;

            if (palette != Current)
            {
                Current = palette;
                Changed?.Invoke(null, EventArgs.Empty);
            }
        }

        private static bool SystemUsesDarkTheme()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object value = key?.GetValue("AppsUseLightTheme");
                    return value is int light && light == 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        #region Roles

        public static T WithRole<T>(this T control, ThemeRole role) where T : Control
        {
            Roles.Remove(control);
            Roles.Add(control, new RoleBox { Role = role });
            return control;
        }

        private static ThemeRole RoleOf(Control control)
        {
            return Roles.TryGetValue(control, out RoleBox box) ? box.Role : ThemeRole.Default;
        }

        /// <summary>
        /// Color a control and all its children according to their type and role
        /// </summary>
        public static void ApplyTo(Control root)
        {
            ThemePalette p = Current;
            ThemeRole role = RoleOf(root);

            if (role != ThemeRole.Manual)
            {
                switch (root)
                {
                    case TextBox textBox:
                        textBox.BackColor = p.Surface;
                        textBox.ForeColor = p.Text;
                        textBox.BorderStyle = BorderStyle.FixedSingle;
                        break;

                    case ComboBox comboBox:
                        comboBox.FlatStyle = FlatStyle.Flat;
                        comboBox.BackColor = p.Surface;
                        comboBox.ForeColor = p.Text;
                        comboBox.Invalidate();
                        break;

                    case NumericUpDown numeric:
                        numeric.BackColor = p.Surface;
                        numeric.ForeColor = p.Text;
                        numeric.BorderStyle = BorderStyle.FixedSingle;
                        break;

                    case CheckBox checkBox:
                        checkBox.FlatStyle = FlatStyle.Flat;
                        checkBox.FlatAppearance.BorderColor = p.Border;
                        checkBox.FlatAppearance.CheckedBackColor = p.Surface;
                        checkBox.ForeColor = p.Text;
                        checkBox.BackColor = Color.Transparent;
                        break;

                    case LinkLabel link:
                        link.LinkColor = p.Accent;
                        link.ActiveLinkColor = p.AccentHover;
                        link.ForeColor = p.Text;
                        link.BackColor = Color.Transparent;
                        break;

                    case Label label:
                        label.ForeColor = role == ThemeRole.Muted ? p.TextMuted : p.Text;
                        label.BackColor = Color.Transparent;
                        break;

                    case ModernButton _:
                    case ColorSwatch _:
                        root.Invalidate();
                        break;

                    case HotkeyButton hotkeyButton:
                        hotkeyButton.ApplyTheme();
                        break;

                    case ScrollableControl scrollable:
                        scrollable.BackColor = role == ThemeRole.Surface ? p.Surface : p.Background;
                        scrollable.ForeColor = p.Text;
                        if (scrollable.AutoScroll)
                        {
                            // Hidden pages get their handle later: theme the scrollbars at that moment
                            scrollable.HandleCreated -= ApplyScrollbarTheme;
                            scrollable.HandleCreated += ApplyScrollbarTheme;
                            NativeMethods.SetScrollbarTheme(scrollable, p.IsDark);
                        }
                        break;
                }
            }

            // Composite controls style their own children
            if (root is NumericUpDown || root is HotkeyButton)
            {
                return;
            }

            foreach (Control child in root.Controls)
            {
                ApplyTo(child);
            }
        }

        private static void ApplyScrollbarTheme(object sender, EventArgs e)
        {
            NativeMethods.SetScrollbarTheme((Control)sender, Current.IsDark);
        }

        #endregion

        #region Drawing helpers

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Background color of the first ancestor with an opaque background
        /// </summary>
        public static Color ParentBackColor(Control control)
        {
            for (Control parent = control.Parent; parent != null; parent = parent.Parent)
            {
                if (parent.BackColor.A == 255)
                {
                    return parent.BackColor;
                }
            }
            return Current.Background;
        }

        #endregion
    }

    /// <summary>
    /// Context menus that follow the theme
    /// </summary>
    public sealed class ThemedMenuRenderer : ToolStripProfessionalRenderer
    {
        private sealed class Colors : ProfessionalColorTable
        {
            private static ThemePalette P => Theme.Current;
            public override Color ToolStripDropDownBackground => P.Surface;
            public override Color ImageMarginGradientBegin => P.Surface;
            public override Color ImageMarginGradientMiddle => P.Surface;
            public override Color ImageMarginGradientEnd => P.Surface;
            public override Color MenuBorder => P.Border;
            public override Color MenuItemBorder => P.SurfaceHover;
            public override Color MenuItemSelected => P.SurfaceHover;
            public override Color MenuItemSelectedGradientBegin => P.SurfaceHover;
            public override Color MenuItemSelectedGradientEnd => P.SurfaceHover;
            public override Color SeparatorDark => P.Border;
            public override Color SeparatorLight => P.Border;
        }

        public ThemedMenuRenderer() : base(new Colors())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Theme.Current.Text : Theme.Current.TextMuted;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Theme.Current.Text;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            TextRenderer.DrawText(e.Graphics, "✓", Theme.BodyFont, e.ImageRectangle, Theme.Current.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>
        /// Create an empty context menu using this renderer
        /// </summary>
        public static ContextMenuStrip CreateMenu()
        {
            return new ContextMenuStrip
            {
                Renderer = new ThemedMenuRenderer(),
                Font = Theme.BodyFont,
                ShowImageMargin = false,
                ShowCheckMargin = false
            };
        }
    }
}
