using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LumenLabInstaller.Services
{
    using System.Management;

    public class DeviceDiscoveryService
    {
        public Task<string?> DetectLumenLabPortAsync()
        {
            return Task.Run(() =>
            {
                var searcher = new ManagementObjectSearcher(
                    "SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%)%'");

                foreach (var device in searcher.Get())
                {
                    string name = device["Name"]?.ToString() ?? "";

                    if (name.Contains("CH340") ||
                        name.Contains("CP2102") ||
                        name.Contains("FT232"))
                    {
                        int start = name.IndexOf("(COM") + 1;
                        int end = name.IndexOf(")", start);

                        if (start > 0 && end > start)
                            return name.Substring(start, end - start);
                    }
                }

                return null;
            });
        }
    }
}
