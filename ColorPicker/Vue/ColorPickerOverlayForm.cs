using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Full-screen overlay covering every monitor. It displays a frozen screenshot,
    /// a magnifier that follows the mouse and the color under the cursor.
    ///   - Left click / Enter / Space : pick the color
    ///   - Arrows (+ Shift)           : move the cursor 1 px (10 px)
    ///   - Mouse wheel / + -          : zoom
    ///   - 1 / 3 / 5                  : sampled area (1 pixel, 3×3 or 5×5 average)
    ///   - Escape / right click       : cancel
    /// </summary>
    public partial class ColorPickerOverlayForm : Form
    {
        private const int LensBox = 180;     // size of the magnifier area
        private const int InfoHeight = 46;
        private const int CursorOffset = 24;

        private readonly Bitmap _screenshot;
        private readonly Rectangle _virtualScreen;
        private readonly CopyFormat _format;
        private readonly Font _infoFont = new Font("Consolas", 10F, FontStyle.Bold);
        private readonly Font _hintFont = new Font("Segoe UI", 8.25F);

        private Point _cursor;          // in client coordinates (= screenshot coordinates)
        private Rectangle _lastLensRect;

        public Color SelectedColor { get; private set; } = Color.Empty;

        /// <summary>
        /// Zoom when the overlay was closed (the user can change it with the wheel)
        /// </summary>
        public int PixelSize { get; private set; }

        /// <summary>
        /// Sampled area when the overlay was closed (1, 3 or 5)
        /// </summary>
        public int SampleSize { get; private set; }

        public ColorPickerOverlayForm(Bitmap screenshot, Rectangle virtualScreen, CopyFormat format, int pixelSize, int sampleSize)
        {
            InitializeComponent();

            _screenshot = screenshot;
            _virtualScreen = virtualScreen;
            _format = format;
            PixelSize = pixelSize;
            SampleSize = sampleSize;

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Bounds = virtualScreen;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.Cursor = Cursors.Cross;
            this.KeyPreview = true;

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        /// <summary>
        /// Number of pixels shown in the magnifier (odd so there is a center pixel)
        /// </summary>
        private int GridCells
        {
            get
            {
                int cells = LensBox / PixelSize;
                return cells % 2 == 0 ? cells - 1 : cells;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Set again once the handle exists (WinForms can adjust the size during creation)
            this.Bounds = _virtualScreen;
            _cursor = PointToClient(Cursor.Position);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Activate();
            Invalidate();
        }

        #region Painting

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Everything is drawn in OnPaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.CompositingMode = CompositingMode.SourceCopy;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.DrawImage(_screenshot, e.ClipRectangle, e.ClipRectangle, GraphicsUnit.Pixel);
            g.CompositingMode = CompositingMode.SourceOver;

            DrawLens(g);
        }

        private void DrawLens(Graphics g)
        {
            Rectangle lens = GetLensRect(_cursor);
            Rectangle box = new Rectangle(lens.X, lens.Y, LensBox, LensBox);

            int cells = GridCells;
            int half = cells / 2;
            int zoomSize = cells * PixelSize;
            Rectangle zoomArea = new Rectangle(
                box.X + (LensBox - zoomSize) / 2,
                box.Y + (LensBox - zoomSize) / 2,
                zoomSize,
                zoomSize);

            g.FillRectangle(Brushes.Black, box);

            // Zoomed pixels (only the part that is inside the screenshot)
            Rectangle source = new Rectangle(_cursor.X - half, _cursor.Y - half, cells, cells);
            Rectangle clipped = Rectangle.Intersect(source, new Rectangle(Point.Empty, _screenshot.Size));
            if (!clipped.IsEmpty)
            {
                Rectangle destination = new Rectangle(
                    zoomArea.X + (clipped.X - source.X) * PixelSize,
                    zoomArea.Y + (clipped.Y - source.Y) * PixelSize,
                    clipped.Width * PixelSize,
                    clipped.Height * PixelSize);

                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(_screenshot, destination, clipped, GraphicsUnit.Pixel);
                g.PixelOffsetMode = PixelOffsetMode.Default;
            }

            // Grid (only when the pixels are big enough)
            if (PixelSize >= 8)
            {
                using (var gridPen = new Pen(Color.FromArgb(40, 255, 255, 255)))
                {
                    for (int i = 1; i < cells; i++)
                    {
                        int offset = i * PixelSize;
                        g.DrawLine(gridPen, zoomArea.X + offset, zoomArea.Y, zoomArea.X + offset, zoomArea.Bottom);
                        g.DrawLine(gridPen, zoomArea.X, zoomArea.Y + offset, zoomArea.Right, zoomArea.Y + offset);
                    }
                }
            }

            // Sampled area around the center pixel
            int sampleHalf = SampleSize / 2;
            Rectangle center = new Rectangle(
                zoomArea.X + (half - sampleHalf) * PixelSize,
                zoomArea.Y + (half - sampleHalf) * PixelSize,
                SampleSize * PixelSize,
                SampleSize * PixelSize);
            g.DrawRectangle(Pens.Black, center.X - 1, center.Y - 1, center.Width + 1, center.Height + 1);
            g.DrawRectangle(Pens.White, center.X, center.Y, center.Width - 1, center.Height - 1);

            // Info bar: swatch + value in the chosen format + zoom / area
            Rectangle info = new Rectangle(lens.X, box.Bottom, LensBox, InfoHeight);
            using (var infoBrush = new SolidBrush(Color.FromArgb(240, 28, 29, 32)))
            {
                g.FillRectangle(infoBrush, info);
            }

            Color color = GetSampledColor(_cursor);
            Rectangle swatch = new Rectangle(info.X + 8, info.Y + 8, 30, 30);
            using (var swatchBrush = new SolidBrush(color))
            {
                g.FillRectangle(swatchBrush, swatch);
            }
            g.DrawRectangle(Pens.White, swatch);

            string text = ColorFormatter.Format(color, _format);
            TextRenderer.DrawText(g, text, _infoFont, new Rectangle(swatch.Right + 8, info.Y + 6, info.Right - swatch.Right - 12, 18),
                Color.White, TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

            string hint = "×" + PixelSize + "  ·  " + (SampleSize == 1 ? "1 pixel" : "moyenne " + SampleSize + "×" + SampleSize);
            TextRenderer.DrawText(g, hint, _hintFont, new Rectangle(swatch.Right + 8, info.Y + 24, info.Right - swatch.Right - 12, 16),
                Color.FromArgb(170, 170, 175), TextFormatFlags.Left | TextFormatFlags.SingleLine);

            // Border
            g.DrawRectangle(Pens.White, lens.X, lens.Y, lens.Width - 1, lens.Height - 1);
            g.DrawRectangle(Pens.Black, lens.X - 1, lens.Y - 1, lens.Width + 1, lens.Height + 1);
        }

        /// <summary>
        /// Magnifier position: bottom-right of the cursor, flipped when near the edge
        /// of the monitor that contains the cursor.
        /// </summary>
        private Rectangle GetLensRect(Point cursor)
        {
            Size size = new Size(LensBox, LensBox + InfoHeight);

            Rectangle monitor = Screen.FromPoint(PointToScreen(cursor)).Bounds;
            monitor.Offset(-_virtualScreen.X, -_virtualScreen.Y); // to client coordinates

            int x = cursor.X + CursorOffset;
            int y = cursor.Y + CursorOffset;

            if (x + size.Width > monitor.Right) x = cursor.X - CursorOffset - size.Width;
            if (y + size.Height > monitor.Bottom) y = cursor.Y - CursorOffset - size.Height;

            x = Math.Max(monitor.Left, x);
            y = Math.Max(monitor.Top, y);

            return new Rectangle(new Point(x, y), size);
        }

        private void InvalidateLens()
        {
            Rectangle newLens = GetLensRect(_cursor);
            Invalidate(Inflate(_lastLensRect));
            Invalidate(Inflate(newLens));
            _lastLensRect = newLens;
        }

        private static Rectangle Inflate(Rectangle rect)
        {
            rect.Inflate(2, 2);
            return rect;
        }

        #endregion

        #region Input

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            MoveTo(e.Location);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left)
            {
                Pick(e.Location);
            }
            else if (e.Button == MouseButtons.Right)
            {
                Cancel();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ChangeZoom(e.Delta > 0 ? 1 : -1);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            int step = (keyData & Keys.Shift) == Keys.Shift ? 10 : 1;

            switch (keyData & Keys.KeyCode)
            {
                case Keys.Escape:
                    Cancel();
                    return true;

                case Keys.Enter:
                case Keys.Space:
                    Pick(_cursor);
                    return true;

                case Keys.Left:
                    MoveCursorBy(-step, 0);
                    return true;

                case Keys.Right:
                    MoveCursorBy(step, 0);
                    return true;

                case Keys.Up:
                    MoveCursorBy(0, -step);
                    return true;

                case Keys.Down:
                    MoveCursorBy(0, step);
                    return true;

                case Keys.Add:
                case Keys.Oemplus:
                    ChangeZoom(1);
                    return true;

                case Keys.Subtract:
                case Keys.OemMinus:
                    ChangeZoom(-1);
                    return true;

                case Keys.D1:
                case Keys.NumPad1:
                    ChangeSampleSize(1);
                    return true;

                case Keys.D3:
                case Keys.NumPad3:
                    ChangeSampleSize(3);
                    return true;

                case Keys.D5:
                case Keys.NumPad5:
                    ChangeSampleSize(5);
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ChangeZoom(int direction)
        {
            int[] levels = AppSettings.LensZoomLevels;
            int index = Array.IndexOf(levels, PixelSize);
            if (index < 0)
            {
                index = Array.IndexOf(levels, 10);
            }

            index = Math.Max(0, Math.Min(levels.Length - 1, index + direction));
            if (levels[index] != PixelSize)
            {
                PixelSize = levels[index];
                InvalidateLens();
            }
        }

        private void ChangeSampleSize(int size)
        {
            if (SampleSize != size)
            {
                SampleSize = size;
                InvalidateLens();
            }
        }

        private void MoveCursorBy(int dx, int dy)
        {
            Point target = new Point(_cursor.X + dx, _cursor.Y + dy);
            target.X = Math.Max(0, Math.Min(ClientSize.Width - 1, target.X));
            target.Y = Math.Max(0, Math.Min(ClientSize.Height - 1, target.Y));

            Cursor.Position = PointToScreen(target);
            MoveTo(target);
        }

        private void MoveTo(Point location)
        {
            if (location == _cursor)
            {
                return;
            }

            _cursor = location;
            InvalidateLens();
        }

        private void Pick(Point location)
        {
            SelectedColor = GetSampledColor(location);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Cancel()
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        /// <summary>
        /// Color under the cursor, averaged over the sampled area
        /// </summary>
        private Color GetSampledColor(Point location)
        {
            int half = SampleSize / 2;
            long r = 0, g = 0, b = 0;
            int count = 0;

            for (int y = location.Y - half; y <= location.Y + half; y++)
            {
                for (int x = location.X - half; x <= location.X + half; x++)
                {
                    if (x < 0 || y < 0 || x >= _screenshot.Width || y >= _screenshot.Height)
                    {
                        continue;
                    }

                    Color c = _screenshot.GetPixel(x, y);
                    r += c.R;
                    g += c.G;
                    b += c.B;
                    count++;
                }
            }

            return ColorMath.Average(r, g, b, count);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _infoFont.Dispose();
            _hintFont.Dispose();
            base.OnFormClosed(e);
        }
    }
}
