using System.Diagnostics;
using System.Reflection;
using LumenLabInstaller.Infrastructure;

namespace LumenLabInstaller.Services
{
    internal static class ToolManager
    {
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
}

