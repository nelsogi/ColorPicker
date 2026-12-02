using System;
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
    /// User preferences, persisted in %AppData%\ColorPicker\settings.json
    /// </summary>
    public class AppSettings
    {
        public const int MinHistorySize = 1;
        public const int MaxHistorySize = 500;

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
        }
    }
}
