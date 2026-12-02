using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// The clipboard can be temporarily locked by another application:
    /// retry a few times instead of crashing.
    /// </summary>
    public static class ClipboardHelper
    {
        public static bool TrySetText(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            for (int attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    Clipboard.SetText(text);
                    return true;
                }
                catch (ExternalException)
                {
                    Thread.Sleep(50);
                }
            }

            return false;
        }
    }
}
