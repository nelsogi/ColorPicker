using System.Collections.Generic;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Readable text for a keyboard shortcut, e.g. "Ctrl + Alt + P"
    /// </summary>
    public static class HotkeyText
    {
        public static string ToText(Keys keys)
        {
            if (keys == Keys.None)
            {
                return "Aucun";
            }

            var parts = new List<string>();
            if ((keys & Keys.Control) == Keys.Control) parts.Add("Ctrl");
            if ((keys & Keys.Alt) == Keys.Alt) parts.Add("Alt");
            if ((keys & Keys.Shift) == Keys.Shift) parts.Add("Shift");

            Keys keyCode = keys & Keys.KeyCode;
            if (keyCode != Keys.None && !IsModifierKey(keyCode))
            {
                parts.Add(KeyName(keyCode));
            }

            return string.Join(" + ", parts);
        }

        public static bool IsModifierKey(Keys keyCode)
        {
            switch (keyCode)
            {
                case Keys.ControlKey:
                case Keys.LControlKey:
                case Keys.RControlKey:
                case Keys.ShiftKey:
                case Keys.LShiftKey:
                case Keys.RShiftKey:
                case Keys.Menu:
                case Keys.LMenu:
                case Keys.RMenu:
                case Keys.LWin:
                case Keys.RWin:
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsFunctionKey(Keys keyCode)
        {
            return keyCode >= Keys.F1 && keyCode <= Keys.F24;
        }

        private static string KeyName(Keys keyCode)
        {
            if (keyCode >= Keys.D0 && keyCode <= Keys.D9)
            {
                return ((char)('0' + (keyCode - Keys.D0))).ToString();
            }

            if (keyCode >= Keys.NumPad0 && keyCode <= Keys.NumPad9)
            {
                return "Num " + (keyCode - Keys.NumPad0);
            }

            return keyCode.ToString();
        }
    }
}
