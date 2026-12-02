using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Full-screen overlay covering every monitor. It displays a frozen screenshot,
    /// a magnifier that follows the mouse and the color under the cursor.
    ///   - Left click / Enter : pick the color
    ///   - Arrows (+ Shift)   : move the cursor 1 px (10 px)
    ///   - Escape / right click : cancel
    /// </summary>
    public partial class ColorPickerOverlayForm : Form
    {
        private const int PixelSize = 10;   // zoom factor of the magnifier
        private const int GridCells = 13;   // odd number so there is a center pixel
        private const int LensSize = PixelSize * GridCells;
        private const int InfoHeight = 26;
        private const int CursorOffset = 24;

        private readonly Bitmap _screenshot;
        private readonly Rectangle _virtualScreen;
        private readonly Font _infoFont = new Font("Consolas", 9F, FontStyle.Bold);

        private Point _cursor;          // in client coordinates (= screenshot coordinates)
        private Rectangle _lastLensRect;

        public Color SelectedColor { get; private set; } = Color.Empty;

        public ColorPickerOverlayForm(Bitmap screenshot, Rectangle virtualScreen)
        {
            InitializeComponent();

            _screenshot = screenshot;
            _virtualScreen = virtualScreen;

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Bounds = virtualScreen;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.Cursor = Cursors.Cross;
            this.KeyPreview = true;

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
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
            Rectangle zoomArea = new Rectangle(lens.X, lens.Y, LensSize, LensSize);
            int half = GridCells / 2;

            // Zoomed pixels (only the part that is inside the screenshot)
            g.FillRectangle(Brushes.Black, zoomArea);

            Rectangle source = new Rectangle(_cursor.X - half, _cursor.Y - half, GridCells, GridCells);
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

            // Grid
            using (var gridPen = new Pen(Color.FromArgb(40, 255, 255, 255)))
            {
                for (int i = 1; i < GridCells; i++)
                {
                    int offset = i * PixelSize;
                    g.DrawLine(gridPen, zoomArea.X + offset, zoomArea.Y, zoomArea.X + offset, zoomArea.Bottom);
                    g.DrawLine(gridPen, zoomArea.X, zoomArea.Y + offset, zoomArea.Right, zoomArea.Y + offset);
                }
            }

            // Center pixel
            Rectangle center = new Rectangle(zoomArea.X + half * PixelSize, zoomArea.Y + half * PixelSize, PixelSize, PixelSize);
            g.DrawRectangle(Pens.Black, center.X - 1, center.Y - 1, center.Width + 1, center.Height + 1);
            g.DrawRectangle(Pens.White, center.X, center.Y, center.Width - 1, center.Height - 1);

            // Info bar: swatch + hex + rgb
            Rectangle info = new Rectangle(lens.X, zoomArea.Bottom, LensSize, InfoHeight);
            using (var infoBrush = new SolidBrush(Color.FromArgb(235, 30, 30, 30)))
            {
                g.FillRectangle(infoBrush, info);
            }

            Color color = GetColorAt(_cursor);
            Rectangle swatch = new Rectangle(info.X + 5, info.Y + 5, InfoHeight - 10, InfoHeight - 10);
            using (var swatchBrush = new SolidBrush(color))
            {
                g.FillRectangle(swatchBrush, swatch);
            }
            g.DrawRectangle(Pens.White, swatch);

            string text = ColorFormatter.Format(color, CopyFormat.Hex);
            g.DrawString(text, _infoFont, Brushes.White, swatch.Right + 6, info.Y + 5);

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
            Size size = new Size(LensSize, LensSize + InfoHeight);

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
            }

            return base.ProcessCmdKey(ref msg, keyData);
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

            // Only repaint the old and the new magnifier area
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

        private void Pick(Point location)
        {
            SelectedColor = GetColorAt(location);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Cancel()
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        private Color GetColorAt(Point location)
        {
            if (location.X < 0 || location.Y < 0 || location.X >= _screenshot.Width || location.Y >= _screenshot.Height)
            {
                return Color.Black;
            }

            Color c = _screenshot.GetPixel(location.X, location.Y);
            return Color.FromArgb(255, c.R, c.G, c.B);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _infoFont.Dispose();
            base.OnFormClosed(e);
        }
    }
}
