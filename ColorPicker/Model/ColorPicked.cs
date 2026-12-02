using System;
using System.Drawing;
using System.Text.RegularExpressions;

namespace ColorPicker
{
    /// <summary>
    /// Represent a picked color with its Hex and RGB values
    /// </summary>
    public class ColorPicked
    {
        private static readonly Regex HexPattern = new Regex("^#[0-9A-Fa-f]{6}$");

        /// <summary>
        /// Hexadecimal representation of the color
        /// </summary>
        public string Hex { get; set; }

        /// <summary>
        /// Red-Green-Blue representation of the color
        /// </summary>
        public string Rgb { get; set; }

        /// <summary>
        /// Constructor to initialize a picked color
        /// </summary>
        /// <param name="hex"></param>
        /// <param name="rgb"></param>
        public ColorPicked(string hex, string rgb)
        {
            Hex = hex;
            Rgb = rgb;
        }

        /// <summary>
        /// Create a picked color from a System.Drawing color
        /// </summary>
        public static ColorPicked FromColor(Color color)
        {
            string hex = "#" + (color.ToArgb() & 0x00FFFFFF).ToString("X6");
            string rgb = $"{color.R}, {color.G}, {color.B}";
            return new ColorPicked(hex, rgb);
        }

        /// <summary>
        /// True if the Hex value can be converted to a color
        /// </summary>
        public bool IsValid()
        {
            return Hex != null && HexPattern.IsMatch(Hex);
        }

        /// <summary>
        /// Convert to a System.Drawing color
        /// </summary>
        public Color ToColor()
        {
            return Color.FromArgb(255, Color.FromArgb(Convert.ToInt32(Hex.Substring(1), 16)));
        }

        /// <summary>
        /// Return the Hex value of the color
        /// </summary>
        /// <returns></returns>
        public string GetHex()
        {
            return Hex;
        }

        /// <summary>
        /// Return the RGB value of the color
        /// </summary>
        /// <returns></returns>
        public string GetRgb()
        {
            return Rgb;
        }

        /// <summary>
        /// Return a string representation of the picked color
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"Hex: {Hex}, RGB: {Rgb}";
        }
    }
}
