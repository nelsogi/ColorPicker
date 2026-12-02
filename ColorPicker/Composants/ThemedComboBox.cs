using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Drop-down list whose border and arrow follow the theme
    /// (the flat ComboBox paints its arrow with the system colors).
    /// </summary>
    [DesignerCategory("Code")]
    public class ThemedComboBox : ComboBox
    {
        private const int WM_PAINT = 0x000F;
        private const int ArrowWidth = 20;

        public ThemedComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            Font = Theme.BodyFont;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_PAINT && IsHandleCreated)
            {
                PaintChrome();
            }
        }

        private void PaintChrome()
        {
            ThemePalette p = Theme.Current;

            using (Graphics g = Graphics.FromHwnd(Handle))
            {
                var arrowArea = new Rectangle(Width - ArrowWidth - 1, 1, ArrowWidth, Height - 2);
                using (var back = new SolidBrush(p.Surface))
                {
                    g.FillRectangle(back, arrowArea);
                }

                // Chevron
                int cx = arrowArea.X + arrowArea.Width / 2;
                int cy = arrowArea.Y + arrowArea.Height / 2;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Enabled ? p.TextMuted : p.Border, 1.6f))
                {
                    g.DrawLines(pen, new[] { new Point(cx - 4, cy - 2), new Point(cx, cy + 2), new Point(cx + 4, cy - 2) });
                }
                g.SmoothingMode = SmoothingMode.None;

                using (var border = new Pen(Focused || DroppedDown ? p.Accent : p.Border))
                {
                    g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
                }
            }
        }

        protected override void OnGotFocus(System.EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(System.EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }
    }
}
