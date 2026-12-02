using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ColorPicker
{
    /// <summary>
    /// A color saved by the user, with an optional name
    /// </summary>
    public class FavoriteColor
    {
        public string Hex { get; set; }
        public string Name { get; set; }

        public FavoriteColor(string hex, string name)
        {
            Hex = hex;
            Name = name;
        }

        public ColorPicked ToColorPicked()
        {
            return ColorPicked.FromColor(new ColorPicked(Hex, null).ToColor());
        }

        public string DisplayName => string.IsNullOrWhiteSpace(Name) ? Hex : Name;
    }

    /// <summary>
    /// Favorite colors (the user's palette), saved in %AppData%\ColorPicker\favorites.json
    /// </summary>
    public class FavoriteStore
    {
        private readonly List<FavoriteColor> _items;

        private FavoriteStore(List<FavoriteColor> items)
        {
            _items = items;
        }

        public IReadOnlyList<FavoriteColor> Items => _items;

        /// <summary>
        /// Incremented at each change (lets the views know when to rebuild)
        /// </summary>
        public int Revision { get; private set; }

        public static FavoriteStore Load()
        {
            List<FavoriteColor> items = JsonStore.Load<List<FavoriteColor>>(AppPaths.FavoritesFile) ?? new List<FavoriteColor>();

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            items = items.Where(f => f != null && new ColorPicked(f.Hex, null).IsValid() && seen.Add(f.Hex)).ToList();

            return new FavoriteStore(items);
        }

        public void Save()
        {
            JsonStore.Save(AppPaths.FavoritesFile, _items);
        }

        public bool Contains(string hex)
        {
            return Find(hex) != null;
        }

        public FavoriteColor Find(string hex)
        {
            return _items.FirstOrDefault(f => string.Equals(f.Hex, hex, StringComparison.OrdinalIgnoreCase));
        }

        public void Add(string hex, string name = null)
        {
            if (!Contains(hex))
            {
                _items.Add(new FavoriteColor(hex.ToUpperInvariant(), name));
                Revision++;
            }
        }

        public void Remove(string hex)
        {
            if (_items.RemoveAll(f => string.Equals(f.Hex, hex, StringComparison.OrdinalIgnoreCase)) > 0)
            {
                Revision++;
            }
        }

        public void Rename(string hex, string name)
        {
            FavoriteColor favorite = Find(hex);
            if (favorite != null)
            {
                favorite.Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
                Revision++;
            }
        }

        #region Export

        /// <summary>
        /// :root { --name: #RRGGBB; }
        /// </summary>
        public string ToCss()
        {
            var builder = new StringBuilder();
            builder.AppendLine(":root {");
            foreach (var pair in WithVariableNames())
            {
                builder.AppendLine($"  --{pair.Key}: {pair.Value.Hex};");
            }
            builder.Append("}");
            return builder.ToString();
        }

        public string ToJson()
        {
            var export = WithVariableNames().Select(pair =>
            {
                var color = new ColorPicked(pair.Value.Hex, null).ToColor();
                return new
                {
                    name = pair.Value.DisplayName,
                    hex = pair.Value.Hex,
                    rgb = ColorFormatter.Format(color, CopyFormat.Rgb),
                    hsl = ColorFormatter.Format(color, CopyFormat.Hsl)
                };
            }).ToList();

            return JsonSerializer.Serialize(export, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // keep accents readable
            });
        }

        /// <summary>
        /// Unique CSS variable name for each favorite ("Bleu ciel" → "bleu-ciel")
        /// </summary>
        private List<KeyValuePair<string, FavoriteColor>> WithVariableNames()
        {
            var used = new HashSet<string>();
            var result = new List<KeyValuePair<string, FavoriteColor>>();
            int index = 1;

            foreach (FavoriteColor favorite in _items)
            {
                string baseName = Slugify(favorite.Name);
                if (baseName.Length == 0)
                {
                    baseName = "couleur-" + index;
                }

                string name = baseName;
                int suffix = 2;
                while (!used.Add(name))
                {
                    name = baseName + "-" + suffix++;
                }

                result.Add(new KeyValuePair<string, FavoriteColor>(name, favorite));
                index++;
            }

            return result;
        }

        private static string Slugify(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var builder = new StringBuilder();
            foreach (char c in text.Normalize(NormalizationForm.FormD).ToLowerInvariant())
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                {
                    builder.Append(c);
                }
                else if (builder.Length > 0 && builder[builder.Length - 1] != '-')
                {
                    builder.Append('-');
                }
            }

            string slug = builder.ToString().Trim('-');
            // A CSS custom property cannot start with a digit after "--" in some tools: prefix it
            return slug.Length > 0 && char.IsDigit(slug[0]) ? "c-" + slug : slug;
        }

        #endregion
    }
}
