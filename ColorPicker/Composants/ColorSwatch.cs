using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Rounded color tile with an optional caption (hex, name...).
    /// SwatchColor = Color.Empty draws an empty placeholder.
    /// </summary>
    [DesignerCategory("Code")]
    public class ColorSwatch : Control
    {
        private Color _swatchColor = Color.Empty;
        private string _caption;
        private string _subCaption;
        private bool _hover;
        private Font _captionFont = Theme.BoldFont;

        public ColorSwatch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            Size = new Size(72, 48);
        }

        public Color SwatchColor
        {
            get { return _swatchColor; }
            set { _swatchColor = value; Invalidate(); }
        }

        /// <summary>
        /// Main text (centered, or top-left when SubCaption is set)
        /// </summary>
        public string Caption
        {
            get { return _caption; }
            set { _caption = value; Invalidate(); }
        }

        /// <summary>
        /// Second line (bottom-left)
        /// </summary>
        public string SubCaption
        {
            get { return _subCaption; }
            set { _subCaption = value; Invalidate(); }
        }

        public Font CaptionFont
        {
            get { return _captionFont; }
            set { _captionFont = value; Invalidate(); }
        }

        [DefaultValue(6)]
        public int Radius { get; set; } = 6;

        /// <summary>
        /// Show a hover border (false for non-clickable swatches)
        /// </summary>
        [DefaultValue(true)]
        public bool Interactive { get; set; } = true;

        /// <summary>
        /// Draw a check mark (e.g. current color in a list)
        /// </summary>
        [DefaultValue(false)]
        public bool Marked { get; set; }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ThemePalette p = Theme.Current;
            Graphics g = e.Graphics;
            g.Clear(Theme.ParentBackColor(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool empty = _swatchColor.IsEmpty;
            Color fill = empty ? p.Surface : _swatchColor;
            Color text = empty ? p.TextMuted : ColorMath.ReadableTextOn(_swatchColor);

            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath path = Theme.RoundedRect(rect, Radius))
            {
                using (var brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }

                bool highlight = Interactive && _hover && Enabled;
                using (var pen = new Pen(highlight ? p.Accent : p.Border, highlight ? 2f : 1f))
                {
                    if (empty)
                    {
                        pen.DashStyle = DashStyle.Dash;
                    }
                    g.DrawPath(pen, path);
                }
            }

            var flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

            if (!string.IsNullOrEmpty(_subCaption))
            {
                var top = new Rectangle(10, 4, Width - 20, Height / 2 - 2);
                var bottom = new Rectangle(10, Height / 2, Width - 20, Height / 2 - 4);
                TextRenderer.DrawText(g, _caption, _captionFont, top, text, flags | TextFormatFlags.Bottom | TextFormatFlags.Left);
                TextRenderer.DrawText(g, _subCaption, Theme.SmallFont, bottom, text, flags | TextFormatFlags.Top | TextFormatFlags.Left);
            }
            else if (!string.IsNullOrEmpty(_caption))
            {
                TextRenderer.DrawText(g, _caption, _captionFont, new Rectangle(2, 0, Width - 4, Height), text,
                    flags | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            if (Marked)
            {
                TextRenderer.DrawText(g, "★", Theme.SymbolFont, new Rectangle(Width - 22, 2, 20, 18), text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
