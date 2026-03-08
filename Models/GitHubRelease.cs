using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LumenLabInstaller.Models
{
    public class GitHubRelease
    {
        public string? TagName { get; set; }
        public DateTime? PublishedAt { get; set; }
        public string? Name { get; set; }
        public List<GitHubAsset>? Assets { get; set; } = [];
    }

    public class GitHubAsset
    {
        public string? Name { get; set; }
        public string? BrowserDownloadUrl { get; set; }
    }

    public class GitHubReleaseApiModel
    {
        [JsonPropertyName("tag_name")]
        public string? TagName { get; set; }

        [JsonPropertyName("published_at")]
        public DateTime? PublishedAt { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("assets")]
        public List<GitHubAssetApiModel>? Assets { get; set; }
    }

    public class GitHubAssetApiModel
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("browser_download_url")]
        public string? BrowserDownloadUrl { get; set; }
    }
}
