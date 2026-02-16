using System;
using System.IO.Ports;
using System.Management;
using LumenLabInstaller.Infrastructure;
using LumenLabInstaller.Services;
using Humanizer;
using System.Diagnostics;
using System.Text;


namespace LumenLabInstaller
{
    public partial class LumenLabInstallerForm : Form
    {
        private readonly IBinaryDownloadService _downloadService;


        public LumenLabInstallerForm(IBinaryDownloadService downloadService)
        {
            InitializeComponent();
            _downloadService = downloadService;
        }

        private void LumenLabInstallerForm_Load(object sender, EventArgs e)
        {
            var config = ConfigManager.LoadConfig();
            outputBox.AppendText($"App version: {config.Version}{Environment.NewLine}");
        }

        private void AppendLog(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AppendLog), text);
                return;
            }

            outputBox.AppendText(text + Environment.NewLine);
        }

        private async void btnDownload_Click(object sender, EventArgs e)
        {
            btnDownload.Enabled = false;

            try
            {
                var cts = new CancellationTokenSource();
                outputBox.AppendText("Downloading LumenLab v0.3.0." + Environment.NewLine);
                var result = await _downloadService.DownloadAsync(
                    new Uri("https://github.com/ericmcdaniel/lumenlab/archive/refs/tags/v0.3.0.zip"),
                    Path.Combine(AppPaths.BinariesPath, "lumenlab_v0-3-0.zip")
                );

                outputBox.AppendText("Download complete." + Environment.NewLine);
                outputBox.AppendText($"Downloaded {result.BytesWritten.Bytes()}." + Environment.NewLine);
                await ToolManager.RunEsptoolAsync("--chip esp32 --baud 921600 write_flash -z 0x1000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\release\\bootloader.bin 0x8000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\release\\partitions.bin 0x10000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\release\\firmware.bin", AppendLog, cts.Token);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                btnDownload.Enabled = true;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {

            string[] ports = SerialPort.GetPortNames();
            outputBox.AppendText("Scanning USB ports to find LumenLab." + Environment.NewLine);

            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%)%'");

            string portName = String.Empty;

            foreach (var device in searcher.Get())
            {
                string name = device["Name"]?.ToString() ?? "";

                if (name.Contains("CH340") || name.Contains("CP2102") || name.Contains("FT232"))
                {
                    int start = name.IndexOf("(COM") + 1;
                    int end = name.IndexOf(")", start);
                    portName = name.Substring(start, end - start);
                }
            }

            if (String.IsNullOrEmpty(portName))
            {
                outputBox.AppendText("LumenLab not detected." + Environment.NewLine);
            }
            else
            {
                outputBox.AppendText($"LumenLab detected on {portName}" + Environment.NewLine);

                string version = ReadFirmwareVersion(portName);
                outputBox.AppendText($"Firmware Version: {version}" + Environment.NewLine);
            }

            outputBox.AppendText("Scan complete." + Environment.NewLine);
        }

        private string ReadFirmwareVersion(string portName)
        {
            // Read the 4-byte firmware length from flash
            string lengthTemp = Path.Combine(Path.GetTempPath(), "firmware_length.bin");
            var psiLength = new ProcessStartInfo
            {
                FileName = AppPaths.EsptoolPath,
                Arguments = $"--chip esp32 --port {portName} read_flash 0x2FF00 4 \"{lengthTemp}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (var process = Process.Start(psiLength))
            {
                process.WaitForExit();
            }

            byte[] lengthBytes = File.ReadAllBytes(lengthTemp);
            int firmwareSize = BitConverter.ToInt32(lengthBytes, 0); // Little-endian
            outputBox.AppendText("Firmware Size: " + firmwareSize);

            string versionTemp = Path.Combine(Path.GetTempPath(), "version_chunk.bin");
            var psiVersion = new ProcessStartInfo
            {
                FileName = AppPaths.EsptoolPath,
                Arguments = $"--chip esp32 --port {portName} read_flash 0x{(0x10000 + firmwareSize):X} 0x800 \"{versionTemp}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (var process = Process.Start(psiVersion))
            {
                process.WaitForExit();
            }

            byte[] chunk = File.ReadAllBytes(versionTemp);
            string content = System.Text.Encoding.ASCII.GetString(chunk);
            int index = content.IndexOf("LUMENLAB_FW_VERSION:");
            if (index == -1)
                return "Version not found";

            // Look for \0 after index, but if not found, just take until the end of the chunk
            int end = content.IndexOf('\0', index);
            if (end == -1)
                end = content.Length;

            string version = content.Substring(index, end - index);
            Console.WriteLine("Firmware version: " + version);

            return version;

        }

    }
}
