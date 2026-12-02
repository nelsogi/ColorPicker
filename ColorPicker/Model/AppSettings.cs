using System;
using System.Linq;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Format used when a color is copied to the clipboard
    /// </summary>
    public enum CopyFormat
    {
        Hex = 0,
        Rgb = 1,
        Hsl = 2
    }

    /// <summary>
    /// Color theme of the windows
    /// </summary>
    public enum ThemeMode
    {
        System = 0,
        Light = 1,
        Dark = 2
    }

    /// <summary>
    /// User preferences, persisted in %AppData%\ColorPicker\settings.json
    /// </summary>
    public class AppSettings
    {
        public const int MinHistorySize = 1;
        public const int MaxHistorySize = 500;

        /// <summary>
        /// Zoom levels available in the magnifier (size of one pixel on screen)
        /// </summary>
        public static readonly int[] LensZoomLevels = { 4, 6, 8, 10, 12, 16, 20 };

        /// <summary>
        /// Sampled area: 1 pixel, 3×3 or 5×5 average
        /// </summary>
        public static readonly int[] SampleSizes = { 1, 3, 5 };

        /// <summary>
        /// Global shortcut that opens the color picker (Keys.None = disabled)
        /// </summary>
        public Keys PickHotkey { get; set; } = Keys.Control | Keys.Alt | Keys.P;

        /// <summary>
        /// Format copied to the clipboard
        /// </summary>
        public CopyFormat CopyFormat { get; set; } = CopyFormat.Hex;

        /// <summary>
        /// Maximum number of colors kept in the history
        /// </summary>
        public int MaxHistory { get; set; } = 50;

        public ThemeMode Theme { get; set; } = ThemeMode.System;

        /// <summary>
        /// Magnifier zoom (one of LensZoomLevels)
        /// </summary>
        public int LensZoom { get; set; } = 10;

        /// <summary>
        /// Sampled area (one of SampleSizes)
        /// </summary>
        public int SampleSize { get; set; } = 1;

        /// <summary>
        /// Look for a new version on GitHub at startup
        /// </summary>
        public bool CheckForUpdates { get; set; } = true;

        /// <summary>
        /// Last version for which a notification was shown (to notify only once)
        /// </summary>
        public string NotifiedVersion { get; set; }

        public static AppSettings Load()
        {
            AppSettings settings = JsonStore.Load<AppSettings>(AppPaths.SettingsFile) ?? new AppSettings();
            settings.Normalize();
            return settings;
        }

        public void Save()
        {
            JsonStore.Save(AppPaths.SettingsFile, this);
        }

        /// <summary>
        /// Fix invalid values (manually edited or corrupted file)
        /// </summary>
        private void Normalize()
        {
            MaxHistory = Math.Max(MinHistorySize, Math.Min(MaxHistorySize, MaxHistory));

            if (!Enum.IsDefined(typeof(CopyFormat), CopyFormat))
            {
                CopyFormat = CopyFormat.Hex;
            }

            if (!Enum.IsDefined(typeof(ThemeMode), Theme))
            {
                Theme = ThemeMode.System;
            }

            LensZoom = Nearest(LensZoomLevels, LensZoom);
            SampleSize = Nearest(SampleSizes, SampleSize);
        }

        private static int Nearest(int[] values, int value)
        {
            return values.OrderBy(v => Math.Abs(v - value)).First();
        }
    }
}
