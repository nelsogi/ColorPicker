using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Borderless window with rounded corners, a custom title bar and theme support.
    /// Content goes in <see cref="Body"/>.
    /// </summary>
    [DesignerCategory("Code")]
    public class ThemedWindow : Form
    {
        private bool _systemRoundedCorners;

        protected readonly Panel Header;
        protected readonly Label TitleLabel;
        protected readonly ModernButton CloseButton;
        protected readonly Panel Body;

        public ThemedWindow(string title)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            KeyPreview = true;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            Font = Theme.BodyFont;
            Text = title;
            Padding = new Padding(1); // room for the border
            Icon = AppIcon.Get();

            Header = new Panel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(14, 0, 8, 0) };
            TitleLabel = new Label
            {
                Text = title,
                Font = Theme.TitleFont,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            CloseButton = new ModernButton
            {
                Kind = ButtonKind.Ghost,
                Text = "✕",
                Font = Theme.SymbolFont,
                Size = new Size(34, 30),
                Dock = DockStyle.Right,
                TabStop = false
            };
            CloseButton.Click += (s, e) => OnCloseButtonClick();

            // Wrapper to center the close button vertically
            var closeHolder = new Panel { Dock = DockStyle.Right, Width = 34, Padding = new Padding(0, 8, 0, 8) };
            closeHolder.Controls.Add(CloseButton);
            CloseButton.Dock = DockStyle.Fill;

            Header.Controls.Add(TitleLabel);
            Header.Controls.Add(closeHolder);

            Body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 4, 14, 14) };

            Controls.Add(Body);
            Controls.Add(Header);

            EnableDrag(Header);
            EnableDrag(TitleLabel);

            Theme.Changed += Theme_Changed;
        }

        /// <summary>
        /// Allow moving the window by dragging this control
        /// </summary>
        protected void EnableDrag(Control control)
        {
            control.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && AllowDrag)
                {
                    NativeMethods.BeginWindowDrag(this);
                }
            };
        }

        protected virtual bool AllowDrag => true;

        protected virtual void OnCloseButtonClick()
        {
            Close();
        }

        private void Theme_Changed(object sender, EventArgs e)
        {
            if (!IsDisposed)
            {
                ApplyTheme();
            }
        }

        /// <summary>
        /// Recolor the window. Override to update colors that depend on the state.
        /// </summary>
        public virtual void ApplyTheme()
        {
            Theme.ApplyTo(this);
            BackColor = Theme.Current.Border; // visible in the 1px padding = border
            Body.BackColor = Theme.Current.Background;
            Header.BackColor = Theme.Current.Background;

            if (IsHandleCreated)
            {
                NativeMethods.TrySetBorderColor(Handle, Theme.Current.Border);
            }
            Invalidate(true);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _systemRoundedCorners = NativeMethods.TryUseSystemRoundedCorners(Handle);
            NativeMethods.TrySetBorderColor(Handle, Theme.Current.Border);
            UpdateRegion();
        }

        protected override void OnLoad(EventArgs e)
        {
            ApplyTheme();
            base.OnLoad(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (IsHandleCreated && !_systemRoundedCorners && Width > 0 && Height > 0)
            {
                NativeMethods.ApplyRoundRegion(this, 16);
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x00020000;
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Theme.Changed -= Theme_Changed;
            }
            base.Dispose(disposing);
        }

        #region Layout helpers for subclasses

        protected static Label SectionLabel(string text, int width)
        {
            return new Label
            {
                Text = text,
                Font = Theme.SectionFont,
                AutoSize = false,
                Size = new Size(width, 26),
                TextAlign = ContentAlignment.BottomLeft,
                Margin = new Padding(0, 10, 0, 4)
            };
        }

        protected static Label MutedLabel(string text, int width, int height = 18)
        {
            return new Label
            {
                Text = text,
                Font = Theme.SmallFont,
                AutoSize = false,
                Size = new Size(width, height),
                Margin = new Padding(0, 2, 0, 2)
            }.WithRole(ThemeRole.Muted);
        }

        #endregion
    }

    /// <summary>
    /// Icon of the executable (used by the windows and the tray icon)
    /// </summary>
    public static class AppIcon
    {
        private static Icon _icon;

        public static Icon Get()
        {
            if (_icon == null)
            {
                try
                {
                    _icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                }
                catch (Exception)
                {
                    _icon = SystemIcons.Application;
                }
            }
            return _icon;
        }
    }
}
