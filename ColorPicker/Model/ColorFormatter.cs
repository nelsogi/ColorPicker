using System;
using System.Drawing;

namespace ColorPicker
{
    /// <summary>
    /// Convert a color to text in the different supported formats (CSS syntax)
    /// </summary>
    public static class ColorFormatter
    {
        public static string Format(Color color, CopyFormat format)
        {
            switch (format)
            {
                case CopyFormat.Rgb:
                    return $"rgb({color.R}, {color.G}, {color.B})";

                case CopyFormat.Hsl:
                    // GetHue / GetSaturation / GetBrightness of System.Drawing are HSL values
                    int h = (int)Math.Round(color.GetHue()) % 360;
                    int s = (int)Math.Round(color.GetSaturation() * 100);
                    int l = (int)Math.Round(color.GetBrightness() * 100);
                    return $"hsl({h}, {s}%, {l}%)";

                default:
                    return "#" + (color.ToArgb() & 0x00FFFFFF).ToString("X6");
            }
        }

        public static string Format(ColorPicked color, CopyFormat format)
        {
            return Format(color.ToColor(), format);
        }
    }
}
