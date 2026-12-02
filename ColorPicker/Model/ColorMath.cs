using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ColorPicker
{
    /// <summary>
    /// Color conversions, harmonies and contrast (WCAG 2.x)
    /// </summary>
    public static class ColorMath
    {
        private static readonly Regex HexRegex = new Regex(@"^#?([0-9a-f]{3}|[0-9a-f]{6})$", RegexOptions.IgnoreCase);
        private static readonly Regex RgbRegex = new Regex(
            @"^(?:rgba?\s*\()?\s*(\d{1,3})\s*[,\s]\s*(\d{1,3})\s*[,\s]\s*(\d{1,3})\s*(?:[,/]\s*[\d.]+%?\s*)?\)?$",
            RegexOptions.IgnoreCase);
        private static readonly Regex HslRegex = new Regex(
            @"^hsla?\s*\(\s*(-?[\d.]+)(?:deg)?\s*[,\s]\s*([\d.]+)%?\s*[,\s]\s*([\d.]+)%?\s*(?:[,/]\s*[\d.]+%?\s*)?\)$",
            RegexOptions.IgnoreCase);

        #region Parsing

        /// <summary>
        /// Accept #F80, #FF8800, FF8800, rgb(255, 136, 0), 255, 136, 0 and hsl(32, 100%, 50%)
        /// </summary>
        public static bool TryParse(string text, out Color color)
        {
            color = Color.Empty;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            text = text.Trim();

            Match match = HexRegex.Match(text);
            if (match.Success)
            {
                string hex = match.Groups[1].Value;
                if (hex.Length == 3)
                {
                    hex = new string(new[] { hex[0], hex[0], hex[1], hex[1], hex[2], hex[2] });
                }
                color = Color.FromArgb(255, Color.FromArgb(int.Parse(hex, NumberStyles.HexNumber)));
                return true;
            }

            match = RgbRegex.Match(text);
            if (match.Success)
            {
                int r = int.Parse(match.Groups[1].Value);
                int g = int.Parse(match.Groups[2].Value);
                int b = int.Parse(match.Groups[3].Value);
                if (r > 255 || g > 255 || b > 255)
                {
                    return false;
                }
                color = Color.FromArgb(r, g, b);
                return true;
            }

            match = HslRegex.Match(text);
            if (match.Success
                && TryParseDouble(match.Groups[1].Value, out double h)
                && TryParseDouble(match.Groups[2].Value, out double s)
                && TryParseDouble(match.Groups[3].Value, out double l)
                && s <= 100 && l <= 100)
            {
                color = FromHsl(h, s / 100.0, l / 100.0);
                return true;
            }

            return false;
        }

        private static bool TryParseDouble(string text, out double value)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        #endregion

        #region HSL

        /// <summary>
        /// h in [0, 360[, s and l in [0, 1]
        /// </summary>
        public static void ToHsl(Color color, out double h, out double s, out double l)
        {
            double r = color.R / 255.0, g = color.G / 255.0, b = color.B / 255.0;
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            l = (max + min) / 2;

            if (delta == 0)
            {
                h = 0;
                s = 0;
                return;
            }

            s = l > 0.5 ? delta / (2 - max - min) : delta / (max + min);

            if (max == r) h = (g - b) / delta + (g < b ? 6 : 0);
            else if (max == g) h = (b - r) / delta + 2;
            else h = (r - g) / delta + 4;

            h *= 60;
        }

        public static Color FromHsl(double h, double s, double l)
        {
            h = ((h % 360) + 360) % 360 / 360.0;
            s = Clamp01(s);
            l = Clamp01(l);

            if (s == 0)
            {
                int gray = ToByte(l);
                return Color.FromArgb(gray, gray, gray);
            }

            double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
            double p = 2 * l - q;

            return Color.FromArgb(
                ToByte(HueToRgb(p, q, h + 1.0 / 3)),
                ToByte(HueToRgb(p, q, h)),
                ToByte(HueToRgb(p, q, h - 1.0 / 3)));
        }

        private static double HueToRgb(double p, double q, double t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1.0 / 6) return p + (q - p) * 6 * t;
            if (t < 1.0 / 2) return q;
            if (t < 2.0 / 3) return p + (q - p) * (2.0 / 3 - t) * 6;
            return p;
        }

        #endregion

        #region Variations

        /// <summary>
        /// Same hue and saturation, lightness from 10% to 90%
        /// </summary>
        public static Color[] Shades(Color color, int count = 9)
        {
            ToHsl(color, out double h, out double s, out _);
            var result = new Color[count];
            for (int i = 0; i < count; i++)
            {
                double l = 0.9 - i * (0.8 / (count - 1));
                result[i] = FromHsl(h, s, l);
            }
            return result;
        }

        public static Color RotateHue(Color color, double degrees)
        {
            ToHsl(color, out double h, out double s, out double l);
            return FromHsl(h + degrees, s, l);
        }

        #endregion

        #region Contrast (WCAG)

        public static double RelativeLuminance(Color color)
        {
            return 0.2126 * Channel(color.R) + 0.7152 * Channel(color.G) + 0.0722 * Channel(color.B);
        }

        private static double Channel(int value)
        {
            double c = value / 255.0;
            return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        /// <summary>
        /// From 1 (no contrast) to 21 (black on white)
        /// </summary>
        public static double ContrastRatio(Color a, Color b)
        {
            double la = RelativeLuminance(a);
            double lb = RelativeLuminance(b);
            double lighter = Math.Max(la, lb);
            double darker = Math.Min(la, lb);
            return (lighter + 0.05) / (darker + 0.05);
        }

        /// <summary>
        /// Black or white, whichever is more readable on the given background
        /// </summary>
        public static Color ReadableTextOn(Color background)
        {
            return ContrastRatio(background, Color.Black) >= ContrastRatio(background, Color.White) ? Color.Black : Color.White;
        }

        #endregion

        /// <summary>
        /// Average color of a list of pixels
        /// </summary>
        public static Color Average(long sumR, long sumG, long sumB, int count)
        {
            if (count <= 0)
            {
                return Color.Black;
            }
            return Color.FromArgb(
                (int)Math.Round((double)sumR / count),
                (int)Math.Round((double)sumG / count),
                (int)Math.Round((double)sumB / count));
        }

        private static double Clamp01(double value)
        {
            return Math.Max(0, Math.Min(1, value));
        }

        private static int ToByte(double value)
        {
            return (int)Math.Round(Clamp01(value) * 255);
        }
    }
}
