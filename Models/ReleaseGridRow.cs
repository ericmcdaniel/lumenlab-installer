using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LumenLabInstaller.Models
{
    public class ReleaseGridRow
    {
        public string TagName { get; set; }
        public string Name { get; set; }
        public DateTime PublishedAt { get; set; }
        public GitHubRelease Release { get; set; }
    }
}
