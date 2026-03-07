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
using System.Reflection;


namespace LumenLabInstaller
{
    public partial class LumenLabInstallerForm : Form
    {
        private readonly InstallerContext _context;
        private readonly DeviceDiscoveryService _deviceService;
        private readonly FirmwareService _firmwareService;
        private readonly BinaryDownloadService _downloadService;

        private List<GitHubRelease> _availableReleases = new();
        private BindingSource _releaseBindingSource = new();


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
            ConfigureReleaseGrid();
        }

        private void ConfigureReleaseGrid()
        {
            DgvGitHubReleases.AutoGenerateColumns = false;
            DgvGitHubReleases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvGitHubReleases.MultiSelect = false;
            DgvGitHubReleases.ReadOnly = true;
            DgvGitHubReleases.AllowUserToAddRows = false;
            DgvGitHubReleases.AllowUserToDeleteRows = false;

            DgvGitHubReleases.Columns.Clear();

            DgvGitHubReleases.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TagName",
                HeaderText = "Version",
                Width = 60
            });

            DgvGitHubReleases.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Release Name",
                Width = 230
            });

            DgvGitHubReleases.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PublishedAt",
                HeaderText = "Published",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "MM/dd/yyyy"
                }
            });

            DgvGitHubReleases.DataSource = _releaseBindingSource;
        }

        private async void LumenLabInstallerForm_Shown(object sender, EventArgs e)
        {
            this.UseWaitCursor = true;
            BtnFlashFirmware.Enabled = false;
            try
            {
                await QueryGitHub();
                await ReadConnectedDeviceVersion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving releases:{Environment.NewLine}{ex.Message}",
                                "GitHub API Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private async Task QueryGitHub()
        {
            var releaseService = new GitHubReleaseService();
            var releases = await releaseService.GetReleasesAsync();

            _availableReleases = releases;

            var gridRows = releases
                .OrderByDescending(r => r.PublishedAt)
                .Select(r => new ReleaseGridRow
                {
                    TagName = r.TagName,
                    Name = r.Name.Substring(r.Name.IndexOf("-") + 2),
                    PublishedAt = r.PublishedAt,
                    Release = r
                })
                .ToList();

            _releaseBindingSource.DataSource = gridRows;

            LblLatestRelease.Text = releases[0].TagName;

            foreach (var release in releases)
            {
                outputBox.AppendText($"{release.TagName} - {release.PublishedAt}{Environment.NewLine}");
                foreach (var asset in release.Assets)
                {
                    outputBox.AppendText($"  Asset: {asset.Name} -> {asset.BrowserDownloadUrl}{Environment.NewLine}");
                }
            }

            // PopulateReleaseTable(releases);
        }

        private async Task ReadConnectedDeviceVersion()
        {
            BtnSync.Enabled = false;
            this.UseWaitCursor = true;
            BtnFlashFirmware.Enabled = false;
            LblInstalledVersion.Text = "N/A";

            outputBox.AppendText($"Scanning USB ports to find LumenLab.{Environment.NewLine}");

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
                _context.FirmwareVersion = new Version(version.Substring(1));

                LblInstalledVersion.Text = $"v{_context.FirmwareVersion.ToString()}";

                outputBox.AppendText($"{version}{Environment.NewLine}");
                //if (_context.FirmwareVersion == )
                BtnFlashFirmware.Enabled = true;
            }

            outputBox.AppendText($"Scan complete.{Environment.NewLine}");
            BtnSync.Enabled = true;
            this.UseWaitCursor = false;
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

        private async void BtnFlashFirmware_Click(object sender, EventArgs e)
        {
            BtnFlashFirmware.Enabled = false;
            string? port = await _deviceService.DetectLumenLabPortAsync();
            if (port == null)
            {
                LblInstalledVersion.Text = "N/A";
                MessageBox.Show("LumenLab was disconnected. Please connect the device and run again.", "No LumenLab detected", MessageBoxButtons.RetryCancel, MessageBoxIcon.Stop);
                return;
            }

            var selectedRelease = GetSelectedRelease();

            if (selectedRelease == null)
            {
                MessageBox.Show("Please select a version to install.", "Select Version", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedReleaseVersionId = new Version(selectedRelease.TagName.Substring(1));

            DialogResult userDialogSelection;
            if (selectedReleaseVersionId == _context.FirmwareVersion)
            {
                userDialogSelection = MessageBox.Show($"You are about to install LumenLab version {selectedReleaseVersionId}, however you already have a that version installed.\n\nAre you sure you want to overwrite?", "Continue with overwrite?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (userDialogSelection == DialogResult.Cancel)
                {
                    MessageBox.Show("LumenLab firmware upgrade operation cancelled.", "Operation canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            else if (selectedReleaseVersionId < _context.FirmwareVersion)
            {
                userDialogSelection = MessageBox.Show($"You are about to install LumenLab version {selectedReleaseVersionId}, however you already have a newer version {_context.FirmwareVersion} installed.\n\nAre you sure you want to downgrade?", "Continue with downgrade?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (userDialogSelection == DialogResult.Cancel)
                {
                    MessageBox.Show("LumenLab firmware upgrade operation cancelled.", "Operation canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            MessageBox.Show(selectedRelease.TagName);
            MessageBox.Show(selectedRelease.Assets[0].Name);

            BtnFlashFirmware.Enabled = true;

            //btnDownload.Enabled = false;

            //try
            //{
            //    var cts = new CancellationTokenSource();
            //    outputBox.AppendText("Downloading LumenLab v0.3.0." + Environment.NewLine);
            //    var result = await _downloadService.DownloadAsync(
            //        new Uri("https://github.com/ericmcdaniel/lumenlab/archive/refs/tags/v0.3.0.zip"),
            //        Path.Combine(AppPaths.BinariesPath, "lumenlab_v0-3-0.zip")
            //    );

            //    outputBox.AppendText("Download complete." + Environment.NewLine);
            //    outputBox.AppendText($"Downloaded {result.BytesWritten.Bytes()}." + Environment.NewLine);
            //    await ToolManager.RunEsptoolAsync("--chip esp32 --baud 921600 write_flash -z 0x1000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\release\\bootloader.bin 0x8000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\release\\partitions.bin 0x10000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\release\\firmware.bin", AppendLog, cts.Token);

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    btnDownload.Enabled = true;
            //}
        }
        private async void BtnSync_Click(object sender, EventArgs e)
        {
            await ReadConnectedDeviceVersion();
        }

        private GitHubRelease? GetSelectedRelease()
        {
            if (_releaseBindingSource.Current is ReleaseGridRow row)
                return row.Release;

            return null;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ChkCustomizeConfiguration_CheckedChanged(object sender, EventArgs e)
        {
            TxtNumLeds.Enabled = !TxtNumLeds.Enabled;
            LblTotalLeds.Enabled = !LblTotalLeds.Enabled;

            LblControllerType.Enabled = !LblControllerType.Enabled;
            RadPS3.Enabled = !RadPS3.Enabled;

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
                this.Height += outputBox.Height;
            }
            else
            {
                this.Height -= outputBox.Height;
            }
        }

        private void ChkClearMemory_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkClearMemory.Checked)
            {
                MessageBox.Show("Nice try, cheater.", "Failed to erase high score  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChkClearMemory.Checked = false;
            }
        }

        private void LblInstalledVersion_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
