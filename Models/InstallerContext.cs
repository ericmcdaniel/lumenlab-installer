using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LumenLabInstaller.Models
{
    public sealed class InstallerContext
    {
        public string? PortName { get; set; }

        public Version? FirmwareVersion { get; set; }

        public bool DeviceDetected => !string.IsNullOrWhiteSpace(PortName);

        public List<GitHubRelease>? AvailableReleases = [];
    }
}
