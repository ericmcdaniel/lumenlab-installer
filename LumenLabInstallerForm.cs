using System;
using System.IO.Ports;
using System.Management;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Humanizer;
using LumenLabInstaller.Infrastructure;
using LumenLabInstaller.Services;
using LumenLabInstaller.Models;


namespace LumenLabInstaller
{
    public partial class LumenLabInstallerForm : Form
    {
        private readonly InstallerContext _context;
        private readonly DeviceDiscoveryService _deviceService;
        private readonly FirmwareService _firmwareService;
        private readonly BinaryDownloadService _downloadService;


        public LumenLabInstallerForm(BinaryDownloadService downloadService,
                                     InstallerContext context,
                                     FirmwareService firmwareService,
                                     DeviceDiscoveryService deviceService)
        {
            _downloadService = downloadService;
            _context = context;
            _firmwareService = firmwareService;
            _deviceService = deviceService;
            InitializeComponent();
        }

        private async void LumenLabInstallerForm_Shown(object sender, EventArgs e)
        {
            try
            {
                var releaseService = new GitHubReleaseService();
                var releases = await releaseService.GetReleasesAsync("ericmcdaniel", "LumenLab");

                //_availableReleases = releases;
                LblLatestRelease.Text = LblLatestRelease.Text.Substring(0, LblLatestRelease.Text.Length - 1);
                LblLatestRelease.Text += releases[0].TagName;

                foreach (var release in releases)
                {
                    outputBox.AppendText($"{release.TagName} - {release.PublishedAt}" + Environment.NewLine);
                    foreach (var asset in release.Assets)
                    {
                        outputBox.AppendText($"  Asset: {asset.Name} -> {asset.BrowserDownloadUrl}" + Environment.NewLine);
                    }
                }

                // PopulateReleaseTable(releases);

                outputBox.AppendText("Scanning USB ports to find LumenLab." + Environment.NewLine);

                string? port = await _deviceService.DetectLumenLabPortAsync();
                _context.PortName = port;

                if (port == null)
                {
                    outputBox.AppendText("LumenLab not detected." + Environment.NewLine);
                }
                else
                {
                    outputBox.AppendText($"LumenLab detected on {port}" + Environment.NewLine);

                    string version = await _firmwareService.ReadFirmwareVersionAsync(port);
                    _context.FirmwareVersion = version;

                    outputBox.AppendText($"Firmware Version: {version}" + Environment.NewLine);
                }

                outputBox.AppendText("Scan complete." + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving releases:\n{ex.Message}",
                                "GitHub API Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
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

            //string[] ports = SerialPort.GetPortNames();
            //outputBox.AppendText("Scanning USB ports to find LumenLab." + Environment.NewLine);

            //var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%)%'");

            //string portName = String.Empty;

            //foreach (var device in searcher.Get())
            //{
            //    string name = device["Name"]?.ToString() ?? "";

            //    if (name.Contains("CH340") || name.Contains("CP2102") || name.Contains("FT232"))
            //    {
            //        int start = name.IndexOf("(COM") + 1;
            //        int end = name.IndexOf(")", start);
            //        portName = name.Substring(start, end - start);
            //    }
            //}

            //if (String.IsNullOrEmpty(portName))
            //{
            //    outputBox.AppendText("LumenLab not detected." + Environment.NewLine);
            //}
            //else
            //{
            //    outputBox.AppendText($"LumenLab detected on {portName}" + Environment.NewLine);

            //    string version = ReadFirmwareVersion(portName);
            //    outputBox.AppendText($"Firmware Version: {version}" + Environment.NewLine);
            //}

            //outputBox.AppendText("Scan complete." + Environment.NewLine);
        }

        private static string ReadFirmwareVersion(string portName)
        {
            string versionTemp = Path.Combine(Path.GetTempPath(), "version_chunk.bin");
            var psiVersion = new ProcessStartInfo
            {
                FileName = AppPaths.EsptoolPath,
                Arguments = $"--chip esp32 --port {portName} read_flash 0x10100 0x1000 \"{versionTemp}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (var process = Process.Start(psiVersion))
            {
                process.WaitForExit();
            }

            byte[] firmwareBytes = File.ReadAllBytes(versionTemp);
            string content = Encoding.ASCII.GetString(firmwareBytes);

            var match = Regex.Match(content, @"v?\d+\.\d+\.\d+");
            if (match.Success)
            {
                return match.Value;
            }

            return "Unknown";
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ChkCustomizeConfiguration_CheckedChanged(object sender, EventArgs e)
        {
            TxtNumLeds.Enabled = !TxtNumLeds.Enabled;
            LblTotalLeds.Enabled = !LblTotalLeds.Enabled;

            TxtMacAddress.Enabled = !TxtMacAddress.Enabled;
            LblMacAddress.Enabled = !LblMacAddress.Enabled;

            TxtSerialBaud.Enabled = !TxtSerialBaud.Enabled;
            LblSerialBaud.Enabled = !LblSerialBaud.Enabled;

            TxtBound1.Enabled = !TxtBound1.Enabled;
            TxtBound2.Enabled = !TxtBound2.Enabled;
            TxtBound3.Enabled = !TxtBound3.Enabled;
            LblBoundaries.Enabled = !LblBoundaries.Enabled;
        }

        private void toggleDebugWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toggleDebugWindowToolStripMenuItem.Checked = !toggleDebugWindowToolStripMenuItem.Checked;
            outputBox.Visible = !outputBox.Visible;
            if (outputBox.Visible)
            {
                this.Size = new System.Drawing.Size(978, 660);
            }
            else
            {
                this.Size = new System.Drawing.Size(978, 460);
            }
        }
    }
}
