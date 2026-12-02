using System;
using System.Runtime.InteropServices;

namespace ColorPicker
{
    /// <summary>
    /// Temporarily makes the current thread "Per-Monitor DPI aware" so that screen
    /// coordinates and screenshots are in real pixels on every monitor
    /// (otherwise Windows scales them on 125% / 150% displays and colors get blurred).
    /// Does nothing on Windows versions older than Windows 10 1607.
    /// </summary>
    public sealed class DpiScope : IDisposable
    {
        private static readonly IntPtr PerMonitorAwareV2 = new IntPtr(-4);
        private static readonly IntPtr PerMonitorAware = new IntPtr(-3);

        [DllImport("user32.dll")]
        private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr dpiContext);

        private readonly IntPtr _previous;

        private DpiScope(IntPtr previous)
        {
            _previous = previous;
        }

        public static DpiScope EnterPerMonitorAware()
        {
            IntPtr previous = IntPtr.Zero;
            try
            {
                previous = SetThreadDpiAwarenessContext(PerMonitorAwareV2);
                if (previous == IntPtr.Zero)
                {
                    previous = SetThreadDpiAwarenessContext(PerMonitorAware);
                }
            }
            catch (EntryPointNotFoundException)
            {
                // Windows 7 / 8 : not supported
            }

            return new DpiScope(previous);
        }

        public void Dispose()
        {
            if (_previous != IntPtr.Zero)
            {
                SetThreadDpiAwarenessContext(_previous);
            }
        }
    }
}
