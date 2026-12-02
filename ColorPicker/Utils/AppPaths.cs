using System;
using System.IO;

namespace ColorPicker
{
    /// <summary>
    /// Location of the user data files. They are stored in %AppData%\ColorPicker
    /// so the application works even when installed in Program Files (read-only).
    /// </summary>
    public static class AppPaths
    {
        public static string DataFolder { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ColorPicker");

        public static string HistoryFile { get; } = Path.Combine(DataFolder, "colors.json");

        public static string FavoritesFile { get; } = Path.Combine(DataFolder, "favorites.json");

        public static string SettingsFile { get; } = Path.Combine(DataFolder, "settings.json");
    }
}
