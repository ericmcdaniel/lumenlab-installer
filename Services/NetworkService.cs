using LumenLabInstaller.Configuration;
using LumenLabInstaller.Models;
using System.Text.Json;

namespace LumenLabInstaller.Services
{
    public class NetworkService
    {
        private readonly HttpClient _httpClient;

        public NetworkService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("LumenLabInstaller");
            _httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        }

        public async Task<DownloadResult> DownloadAsync(Uri uri, string destinationPath, CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength;

            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var fileStream = new FileStream(destinationPath,
                                                        FileMode.Create,
                                                        FileAccess.Write,
                                                        FileShare.None,
                                                        bufferSize: 8192,
                                                        useAsync: true);

            var buffer = new byte[8192];
            long totalRead = 0;
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                totalRead += bytesRead;
            }

            return new DownloadResult(destinationPath, totalRead);
        }

        public async Task<List<GitHubRelease>> GetReleasesAsync()
        {
            using var response = await _httpClient.GetAsync(AppConstants.GithubReleasesUrl);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var apiReleases = JsonSerializer.Deserialize<List<GitHubReleaseApiModel>>(json);

            if (apiReleases == null) return new List<GitHubRelease>();

            var requiredAssets = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "lumenlab-firmware.zip" // can be expanded to include PS4 controllers
            };

            var filtered = apiReleases.Select(r => new GitHubRelease
            {
                TagName = r.TagName,
                PublishedAt = r.PublishedAt,
                Name = r.Name,
                Assets = r.Assets?.Select(a => new GitHubAsset
                {
                    Name = a.Name,
                    BrowserDownloadUrl = a.BrowserDownloadUrl
                }).ToList() ?? []
            })
                .Where(release =>
                {
                    if (release.Assets.Count != 1) return false;

                    var assetNames = release.Assets
                        .Select(a => a.Name)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    return requiredAssets.All(required => assetNames.Contains(required));
                })
                .ToList();

            return filtered;
        }
    }
}