using System;
using System.Diagnostics;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ColorPicker
{
    /// <summary>
    /// Read / write objects in JSON files without crashing the application
    /// </summary>
    public static class JsonStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // keep accents readable in the files
        };

        /// <summary>
        /// Load a file. Return null if it does not exist or cannot be read.
        /// A corrupted file is renamed to .bak so it is not overwritten by the next save.
        /// </summary>
        public static T Load<T>(string path) where T : class
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options);
            }
            catch (JsonException ex)
            {
                Debug.WriteLine($"Corrupted file {path}: {ex.Message}");
                TryBackup(path);
                return null;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine($"Cannot read {path}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Save an object. Return false if the file cannot be written.
        /// </summary>
        public static bool Save<T>(string path, T value)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, JsonSerializer.Serialize(value, Options));
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine($"Cannot write {path}: {ex.Message}");
                return false;
            }
        }

        private static void TryBackup(string path)
        {
            try
            {
                File.Copy(path, path + ".bak", true);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Nothing more we can do
            }
        }
    }
}
