using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LumenLabInstaller.Models
{
    public class GitHubRelease
    {
        public string TagName { get; set; }
        public DateTime PublishedAt { get; set; }
        public string Name { get; set; }
        public List<GitHubAsset> Assets { get; set; } = new();
    }

    public class GitHubAsset
    {
        public string Name { get; set; }
        public string BrowserDownloadUrl { get; set; }
    }
}
