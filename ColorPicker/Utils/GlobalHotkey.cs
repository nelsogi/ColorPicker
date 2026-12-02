using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// System-wide keyboard shortcut (works even when the application is not focused)
    /// </summary>
    public sealed class GlobalHotkey : NativeWindow, IDisposable
    {
        private const int WM_HOTKEY = 0x0312;
        private const int HotkeyId = 0xC010;

        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_NOREPEAT = 0x4000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private bool _registered;

        /// <summary>
        /// Raised when the shortcut is pressed
        /// </summary>
        public event EventHandler Pressed;

        public GlobalHotkey()
        {
            CreateHandle(new CreateParams());
        }

        /// <summary>
        /// Register a shortcut (replace the previous one).
        /// Return false if it is already used by another application.
        /// </summary>
        public bool Register(Keys keys)
        {
            Unregister();

            if (keys == Keys.None)
            {
                return true;
            }

            uint modifiers = MOD_NOREPEAT;
            if ((keys & Keys.Control) == Keys.Control) modifiers |= MOD_CONTROL;
            if ((keys & Keys.Alt) == Keys.Alt) modifiers |= MOD_ALT;
            if ((keys & Keys.Shift) == Keys.Shift) modifiers |= MOD_SHIFT;

            uint virtualKey = (uint)(keys & Keys.KeyCode);

            _registered = RegisterHotKey(Handle, HotkeyId, modifiers, virtualKey);
            return _registered;
        }

        public void Unregister()
        {
            if (_registered)
            {
                UnregisterHotKey(Handle, HotkeyId);
                _registered = false;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HotkeyId)
            {
                Pressed?.Invoke(this, EventArgs.Empty);
            }

            base.WndProc(ref m);
        }

        public void Dispose()
        {
            Unregister();
            DestroyHandle();
        }
    }
}
