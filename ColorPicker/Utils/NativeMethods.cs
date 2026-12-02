using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Windows API used for the look of the windows (rounded corners, dark scrollbars, drag)
    /// </summary>
    internal static class NativeMethods
    {
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_BORDER_COLOR = 34;
        private const int DWMWCP_ROUND = 2;
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 2;

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int left, int top, int right, int bottom, int widthEllipse, int heightEllipse);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr handle);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Windows 11: rounded corners drawn by the system (anti-aliased). Return false on older versions.
        /// </summary>
        public static bool TryUseSystemRoundedCorners(IntPtr hwnd)
        {
            try
            {
                int preference = DWMWCP_ROUND;
                return DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int)) == 0;
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
            {
                return false;
            }
        }

        /// <summary>
        /// Windows 11: color of the 1px border drawn by the system
        /// </summary>
        public static void TrySetBorderColor(IntPtr hwnd, Color color)
        {
            try
            {
                int colorRef = color.R | (color.G << 8) | (color.B << 16);
                DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref colorRef, sizeof(int));
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
            {
                // Not supported
            }
        }

        /// <summary>
        /// Rounded corners for older Windows versions (not anti-aliased)
        /// </summary>
        public static void ApplyRoundRegion(Control control, int radius)
        {
            IntPtr hrgn = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1, radius, radius);
            try
            {
                control.Region = Region.FromHrgn(hrgn);
            }
            finally
            {
                DeleteObject(hrgn);
            }
        }

        /// <summary>
        /// Dark or light scrollbars for a scrollable control (Windows 10 1809+)
        /// </summary>
        public static void SetScrollbarTheme(Control control, bool dark)
        {
            if (!control.IsHandleCreated)
            {
                return;
            }

            try
            {
                SetWindowTheme(control.Handle, dark ? "DarkMode_Explorer" : "Explorer", null);
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
            {
                // Not supported
            }
        }

        /// <summary>
        /// Move a borderless window with the mouse (call from MouseDown)
        /// </summary>
        public static void BeginWindowDrag(Form form)
        {
            ReleaseCapture();
            SendMessage(form.Handle, WM_NCLBUTTONDOWN, new IntPtr(HTCAPTION), IntPtr.Zero);
        }
    }
}
