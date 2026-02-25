using LumenLabInstaller.Configuration;
using LumenLabInstaller.Models;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LumenLabInstaller.Services
{

    public class GitHubReleaseService
    {
        private readonly HttpClient _httpClient;

        public GitHubReleaseService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("LumenLabInstaller");
            _httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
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
                "firmware.bin",
                "bootloader.bin",
                "partitions.bin"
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
                    }).ToList() ?? new List<GitHubAsset>()
                })
                .Where(release =>
                {
                    if (release.Assets.Count < 3) return false;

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
