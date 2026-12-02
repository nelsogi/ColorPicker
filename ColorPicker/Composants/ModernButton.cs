using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ColorPicker
{
    public enum ButtonKind
    {
        /// <summary>Main action (accent color)</summary>
        Primary,
        /// <summary>Normal button (card with border)</summary>
        Secondary,
        /// <summary>Transparent button (toolbar, navigation)</summary>
        Ghost,
        /// <summary>Destructive action</summary>
        Danger
    }

    /// <summary>
    /// Flat button with rounded corners that follows the theme
    /// </summary>
    [DesignerCategory("Code")]
    public class ModernButton : Button
    {
        private bool _hover;
        private bool _pressed;
        private bool _selected;
        private ButtonKind _kind = ButtonKind.Secondary;

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            Font = Theme.BodyFont;
            Size = new Size(90, 32);
        }

        [DefaultValue(ButtonKind.Secondary)]
        public ButtonKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        /// <summary>
        /// Selected state (navigation tabs)
        /// </summary>
        [DefaultValue(false)]
        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        [DefaultValue(6)]
        public int Radius { get; set; } = 6;

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ThemePalette p = Theme.Current;
            Graphics g = e.Graphics;
            g.Clear(Theme.ParentBackColor(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color back;
            Color fore;
            Color border = Color.Empty;

            switch (Kind)
            {
                case ButtonKind.Primary:
                    back = !Enabled ? p.Border : (_hover || _pressed ? p.AccentHover : p.Accent);
                    fore = p.AccentText;
                    break;

                case ButtonKind.Ghost:
                    back = _selected ? p.Surface : (_hover ? p.SurfaceHover : Color.Empty);
                    fore = _selected ? p.Accent : (_hover ? p.Text : p.TextMuted);
                    break;

                case ButtonKind.Danger:
                    back = _hover ? p.Danger : p.Surface;
                    fore = _hover ? Color.White : p.Danger;
                    border = _hover ? p.Danger : p.Border;
                    break;

                default:
                    back = _pressed ? p.Border : (_hover ? p.SurfaceHover : p.Surface);
                    fore = p.Text;
                    border = p.Border;
                    break;
            }

            if (!Enabled && Kind != ButtonKind.Primary)
            {
                fore = p.TextMuted;
            }

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.RoundedRect(rect, Radius))
            {
                if (!back.IsEmpty)
                {
                    using (var brush = new SolidBrush(back))
                    {
                        g.FillPath(brush, path);
                    }
                }

                Color outline = Focused && ShowFocusCues ? p.Accent : border;
                if (!outline.IsEmpty)
                {
                    using (var pen = new Pen(outline))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }

            if (_selected && Kind == ButtonKind.Ghost)
            {
                using (var accent = new SolidBrush(p.Accent))
                {
                    g.FillRectangle(accent, Width / 2 - 12, Height - 3, 24, 2);
                }
            }

            TextRenderer.DrawText(g, Text, Font, new Rectangle(4, 0, Width - 8, Height), fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }
}
