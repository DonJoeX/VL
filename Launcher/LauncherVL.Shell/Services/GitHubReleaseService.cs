using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LauncherVL.Shell.Services
{
    public class GitHubReleaseService
    {
        private static readonly HttpClient Http = CreateClient();
        private readonly string _owner;
        private readonly string _repo;
        private readonly string _assetName;

        public GitHubReleaseService(string owner, string repo, string assetName)
        {
            _owner = owner;
            _repo = repo;
            _assetName = assetName;
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("LauncherVL", "1.0"));
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            return client;
        }

        public async Task<bool> DownloadLatestAssetAsync(string destinationPath)
        {
            string apiUrl = $"https://api.github.com/repos/{_owner}/{_repo}/releases/latest";
            string json = await Http.GetStringAsync(apiUrl).ConfigureAwait(false);

            var serializer = new JavaScriptSerializer();
            var release = serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (release == null || !release.ContainsKey("assets")) return false;

            var assets = release["assets"] as Collection<object>;
            if (assets == null) return false;

            string downloadUrl = null;
            foreach (var item in assets)
            {
                var asset = item as Dictionary<string, object>;
                if (asset != null &&
                    asset.TryGetValue("name", out var nameObj) &&
                    string.Equals(nameObj?.ToString(), _assetName, StringComparison.OrdinalIgnoreCase) &&
                    asset.TryGetValue("browser_download_url", out var urlObj))
                {
                    downloadUrl = urlObj?.ToString();
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(downloadUrl)) return false;

            byte[] data = await Http.GetByteArrayAsync(downloadUrl).ConfigureAwait(false);
            string tempPath = destinationPath + ".tmp";
            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));
            File.WriteAllBytes(tempPath, data);

            if (File.Exists(destinationPath)) File.Delete(destinationPath);
            File.Move(tempPath, destinationPath);
            return true;
        }

        public static bool VerifySha256(string filePath, string expectedHex)
        {
            if (!File.Exists(filePath) || string.IsNullOrWhiteSpace(expectedHex)) return false;
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(filePath))
            {
                byte[] hash = sha.ComputeHash(stream);
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return string.Equals(sb.ToString(), expectedHex.Trim(), StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
