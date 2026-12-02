using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Result of a pick: the color (null if cancelled) and the magnifier settings at closing
    /// </summary>
    public class PickResult
    {
        public Color? Color { get; set; }
        public int PixelSize { get; set; }
        public int SampleSize { get; set; }
    }

    public class OverlayFormControler
    {
        private MainControler _mainControler;

        public OverlayFormControler(MainControler mainControler)
        {
            _mainControler = mainControler;
        }

        /// <summary>
        /// Freeze all the screens, show the overlay with the magnifier and return the selected color
        /// </summary>
        public PickResult PickColor(CopyFormat format, int pixelSize, int sampleSize)
        {
            using (DpiScope.EnterPerMonitorAware())
            {
                // Rectangle containing every monitor (can start at negative coordinates)
                Rectangle virtualScreen = SystemInformation.VirtualScreen;

                using (Bitmap screenshot = CaptureScreen(virtualScreen))
                using (var overlay = new ColorPickerOverlayForm(screenshot, virtualScreen, format, pixelSize, sampleSize))
                {
                    bool picked = overlay.ShowDialog() == DialogResult.OK;
                    return new PickResult
                    {
                        Color = picked ? overlay.SelectedColor : (Color?)null,
                        PixelSize = overlay.PixelSize,
                        SampleSize = overlay.SampleSize
                    };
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
