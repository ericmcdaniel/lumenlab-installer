using LumenLabInstaller.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LumenLabInstaller.Services
{
    public class FirmwareService
    {
        public async Task<string> ReadFirmwareVersionAsync(string portName)
        {
            string versionTemp = Path.Combine(Path.GetTempPath(), "version_chunk.bin");

            var psi = new ProcessStartInfo
            {
                FileName = AppPaths.EsptoolPath,
                Arguments = $"--chip esp32 --port {portName} read_flash 0x10100 0x1000 \"{versionTemp}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = psi };
            process.Start();

            await process.WaitForExitAsync();

            if (!File.Exists(versionTemp))
                return "Unknown";

            byte[] firmwareBytes = await File.ReadAllBytesAsync(versionTemp);
            string content = Encoding.ASCII.GetString(firmwareBytes);

            var match = Regex.Match(content, @"v?\d+\.\d+\.\d+");
            return match.Success ? match.Value : "Unknown";
        }
    }
}
