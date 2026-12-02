using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// History of picked colors (oldest first), without duplicates and with a size limit
    /// </summary>
    public class ColorHistory
    {
        private const string LegacyFileName = "colors.json";

        private readonly List<ColorPicked> _items;

        private ColorHistory(List<ColorPicked> items)
        {
            _items = items;
        }

        /// <summary>
        /// Colors, oldest first
        /// </summary>
        public IReadOnlyList<ColorPicked> Items => _items;

        /// <summary>
        /// Last picked color, or null if the history is empty
        /// </summary>
        public ColorPicked Last => _items.Count > 0 ? _items[_items.Count - 1] : null;

        /// <summary>
        /// Incremented at each change (lets the views know when to rebuild)
        /// </summary>
        public int Revision { get; private set; }

        public static ColorHistory Load()
        {
            MigrateLegacyFile();

            List<ColorPicked> items = JsonStore.Load<List<ColorPicked>>(AppPaths.HistoryFile) ?? new List<ColorPicked>();
            return new ColorHistory(RemoveDuplicates(items));
        }

        public void Save()
        {
            JsonStore.Save(AppPaths.HistoryFile, _items);
        }

        /// <summary>
        /// Add a color. If it is already in the history it is moved to the most recent position.
        /// </summary>
        public void Add(ColorPicked color, int maxSize)
        {
            _items.RemoveAll(c => SameColor(c, color));
            _items.Add(color);
            Trim(maxSize);
            Revision++;
        }

        /// <summary>
        /// Remove one color from the history
        /// </summary>
        public void Remove(string hex)
        {
            if (_items.RemoveAll(c => string.Equals(c.Hex, hex, StringComparison.OrdinalIgnoreCase)) > 0)
            {
                Revision++;
            }
        }

        /// <summary>
        /// Remove the oldest colors to respect the maximum size
        /// </summary>
        public void Trim(int maxSize)
        {
            maxSize = Math.Max(1, maxSize);
            if (_items.Count > maxSize)
            {
                _items.RemoveRange(0, _items.Count - maxSize);
                Revision++;
            }
        }

        public void Clear()
        {
            _items.Clear();
            Revision++;
        }

        private static bool SameColor(ColorPicked a, ColorPicked b)
        {
            return string.Equals(a.Hex, b.Hex, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Keep only the most recent occurrence of each color (and drop invalid entries)
        /// </summary>
        private static List<ColorPicked> RemoveDuplicates(List<ColorPicked> items)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var result = new List<ColorPicked>();

            for (int i = items.Count - 1; i >= 0; i--)
            {
                ColorPicked color = items[i];
                if (color != null && color.IsValid() && seen.Add(color.Hex))
                {
                    result.Insert(0, color);
                }
            }

            return result;
        }

        /// <summary>
        /// Older versions saved colors.json next to the executable / in the working directory.
        /// Copy it to %AppData% the first time.
        /// </summary>
        private static void MigrateLegacyFile()
        {
            if (File.Exists(AppPaths.HistoryFile))
            {
                return;
            }

            string[] candidates =
            {
                Path.Combine(Application.StartupPath, LegacyFileName),
                Path.Combine(Directory.GetCurrentDirectory(), LegacyFileName)
            };

            foreach (string legacy in candidates)
            {
                try
                {
                    if (File.Exists(legacy))
                    {
                        Directory.CreateDirectory(AppPaths.DataFolder);
                        File.Copy(legacy, AppPaths.HistoryFile);
                        return;
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // Migration is best effort
                }
            }
        }
    }
}
