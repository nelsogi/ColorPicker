using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ColorPicker
{
    public class OverlayFormControler
    {
        private MainControler _mainControler;

        public OverlayFormControler(MainControler mainControler)
        {
            _mainControler = mainControler;
        }

        /// <summary>
        /// Freeze all the screens, show the overlay with the magnifier and
        /// return the selected color (null if cancelled)
        /// </summary>
        public Color? PickColor()
        {
            using (DpiScope.EnterPerMonitorAware())
            {
                // Rectangle containing every monitor (can start at negative coordinates)
                Rectangle virtualScreen = SystemInformation.VirtualScreen;

                using (Bitmap screenshot = CaptureScreen(virtualScreen))
                using (var overlay = new ColorPickerOverlayForm(screenshot, virtualScreen))
                {
                    if (overlay.ShowDialog() == DialogResult.OK)
                    {
                        return overlay.SelectedColor;
                    }

                    return null;
                }
            }
        }

        private static Bitmap CaptureScreen(Rectangle bounds)
        {
            var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size, CopyPixelOperation.SourceCopy);
            }
            return bitmap;
        }
    }
}
