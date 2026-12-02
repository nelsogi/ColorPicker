using System;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace ColorPicker
{
    /// <summary>
    /// A newer version published on GitHub
    /// </summary>
    public class UpdateInfo
    {
        public Version Version { get; set; }
        public string DisplayVersion { get; set; }
        public string Url { get; set; }
    }

    /// <summary>
    /// Check the latest GitHub release (pre-releases are ignored by GitHub's "latest" endpoint)
    /// </summary>
    public static class UpdateChecker
    {
        public const string ReleasesUrl = "https://github.com/nelsogi/ColorPicker/releases/latest";
        private const string LatestReleaseApi = "https://api.github.com/repos/nelsogi/ColorPicker/releases/latest";

        public static Version CurrentVersion => Normalize(Assembly.GetExecutingAssembly().GetName().Version);

        public static string CurrentDisplayVersion => ToDisplay(CurrentVersion);

        /// <summary>
        /// Return the newer version, or null if the application is up to date.
        /// Throws on network errors.
        /// </summary>
        public static async Task<UpdateInfo> GetNewerVersionAsync()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            string json;
            using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) })
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("ColorPicker-UpdateCheck");
                client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
                json = await client.GetStringAsync(LatestReleaseApi).ConfigureAwait(false);
            }

            using (JsonDocument document = JsonDocument.Parse(json))
            {
                JsonElement root = document.RootElement;
                string tag = root.GetProperty("tag_name").GetString();
                string url = root.TryGetProperty("html_url", out JsonElement urlElement) ? urlElement.GetString() : ReleasesUrl;

                Version latest = ParseTag(tag);
                if (latest == null || latest <= CurrentVersion)
                {
                    return null;
                }

                return new UpdateInfo { Version = latest, DisplayVersion = ToDisplay(latest), Url = url };
            }
        }

        /// <summary>
        /// "v1.4.0" or "1.4.0-beta.1" → 1.4.0.0
        /// </summary>
        public static Version ParseTag(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
            {
                return null;
            }

            string numeric = tag.Trim().TrimStart('v', 'V').Split('-')[0];
            if (!numeric.Contains("."))
            {
                numeric += ".0"; // "v2" → 2.0
            }
            return Version.TryParse(numeric, out Version version) ? Normalize(version) : null;
        }

        private static Version Normalize(Version v)
        {
            return new Version(v.Major, v.Minor, Math.Max(0, v.Build), Math.Max(0, v.Revision));
        }

        private static string ToDisplay(Version v)
        {
            return v.Revision > 0 ? v.ToString(4) : v.ToString(3);
        }
    }
}
