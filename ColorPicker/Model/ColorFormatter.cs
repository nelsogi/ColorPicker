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
                    ColorMath.ToHsl(color, out double h, out double s, out double l);
                    return $"hsl({(int)Math.Round(h) % 360}, {(int)Math.Round(s * 100)}%, {(int)Math.Round(l * 100)}%)";

                default:
                    return "#" + (color.ToArgb() & 0x00FFFFFF).ToString("X6");
            }
        }

        public static string Format(ColorPicked color, CopyFormat format)
        {
            return Format(color.ToColor(), format);
        }

        /// <summary>
        /// Short name of the format, e.g. "HEX"
        /// </summary>
        public static string Name(CopyFormat format)
        {
            switch (format)
            {
                case CopyFormat.Rgb: return "RGB";
                case CopyFormat.Hsl: return "HSL";
                default: return "HEX";
            }
        }

        /// <summary>
        /// HEX, RGB and HSL on three lines (for tooltips)
        /// </summary>
        public static string AllFormats(Color color)
        {
            return Format(color, CopyFormat.Hex) + Environment.NewLine
                 + Format(color, CopyFormat.Rgb) + Environment.NewLine
                 + Format(color, CopyFormat.Hsl);
        }
    }
}
