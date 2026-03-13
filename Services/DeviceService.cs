using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using LumenLabInstaller.Infrastructure;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Reflection;

namespace LumenLabInstaller.Services;


public class DeviceService
{
    public static Task<string?> DetectLumenLabPortAsync()
    {
        return Task.Run(() =>
        {
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%)%'");

            foreach (var device in searcher.Get())
            {
                string name = device["Name"]?.ToString() ?? "";

                if (name.Contains("CH340") ||
                    name.Contains("CP2102") ||
                    name.Contains("FT232"))
                {
                    int start = name.IndexOf("(COM") + 1;
                    int end = name.IndexOf(')', start);

                    if (start > 0 && end > start)
                        return name.Substring(start, end - start);
                }
            }

            return null;
        });
    }

    public async static Task<string?> ReadFirmwareVersionAsync(string portName)
    {
        EnsureEsptoolExists();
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
            return null;

        byte[] firmwareBytes = await File.ReadAllBytesAsync(versionTemp);
        string content = Encoding.ASCII.GetString(firmwareBytes);

        var match = Regex.Match(content, @"v?\d+\.\d+\.\d+");
        return match.Success ? match.Value : null;
    }

    public static void EnsureEsptoolExists()
    {
        if (File.Exists(AppPaths.EsptoolPath))
            return;

        Directory.CreateDirectory(AppPaths.ToolsFolder);

        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = "LumenLabInstaller.Firmware.esptool.exe";
        using var resourceStream = assembly.GetManifestResourceStream(resourceName) ?? throw new InvalidOperationException("Embedded esptool not found.");

        using var fileStream = new FileStream(AppPaths.EsptoolPath, FileMode.Create, FileAccess.Write);

        resourceStream.CopyTo(fileStream);
    }

    public static async Task<int> RunEsptoolAsync(string arguments, Action<string> onOutput, CancellationToken cancellationToken)
    {
        EnsureEsptoolExists();
        var psi = new ProcessStartInfo
        {
            FileName = AppPaths.EsptoolPath,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = psi };

        process.OutputDataReceived += (s, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
                onOutput(e.Data);
        };

        process.ErrorDataReceived += (s, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
                onOutput(e.Data);
        };

        process.Start();

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync(cancellationToken);

        return process.ExitCode;
    }
}
