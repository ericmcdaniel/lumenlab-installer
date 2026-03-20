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
using System.IO.Compression;
using System.IO;


namespace LumenLabInstaller;

public partial class LumenLabInstallerForm : Form
{
    private readonly InstallerContext _context;
    private readonly NetworkService _networkService;
    private readonly BindingSource _releaseBindingSource = [];
    private readonly UserSettings _userSettings;


    public LumenLabInstallerForm(NetworkService networkService, InstallerContext context)
    {
        _networkService = networkService;
        _context = context;
        _userSettings = new UserSettings();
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
        FormatGuideLabel("Scanning device hardware");
        try
        {
            await QueryGitHub();
        }
        catch (Exception ex)
        {
            FormatGuideLabel("Network error", Color.DarkRed, FontStyle.Bold, 1);
            MessageBox.Show($"Error connecting to server to download releases.{Environment.NewLine}{ex.Message}", "Network Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        try
        {
            var successfulRead = await ReadConnectedDeviceVersion();
            if (!successfulRead)
            {
                FormatGuideLabel("Plug in your LumenLab and click Scan Devices");
            }
        }
        catch (Exception ex)
        {
            FormatGuideLabel("Error reading device", Color.DarkRed, FontStyle.Bold, 1);
            MessageBox.Show($"Error checking version installed on LumenLab.{Environment.NewLine}{ex.Message}", "Device Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task<bool> ReadConnectedDeviceVersion()
    {
        BtnSync.Enabled = false;
        this.UseWaitCursor = true;
        BtnFlashFirmware.Enabled = false;
        LblInstalledVersion.Text = "N/A";

        WriteToLogs($"Scanning USB ports to find LumenLab.");

        string? port = await DeviceService.DetectLumenLabPortAsync();
        _context.PortName = port;

        if (port is null)
        {
            WriteToLogs("LumenLab was not detected. Please make sure the external power is on and try again.");
            BtnSync.Enabled = true;
            this.UseWaitCursor = false;
            return false;
        }

        WriteToLogs($"LumenLab detected on {port}");

        string? version = await DeviceService.ReadFirmwareVersionAsync(port);

        if (version is null)
        {
            WriteToLogs("Failed to read LumenLab version. Either this is the board's first time flashing the LumenLab, or the LumenLab firmware is corrupted. Please make sure the external power is on and try again before continuing.");
            BtnSync.Enabled = true;
            BtnFlashFirmware.Enabled = true;
            this.UseWaitCursor = false;
            return false;
        }

        _context.FirmwareVersion = new Version(version.Substring(1));

        LblInstalledVersion.Text = $"v{_context.FirmwareVersion.ToString()}";
        WriteToLogs($"Currently installed version: {version}");

        var tag = _context.AvailableReleases?.FirstOrDefault()?.TagName;
        var latestVersion = new Version(tag != null ? tag.Substring(1) : "99.99.99");
        if (_context.FirmwareVersion < latestVersion)
        {
            FormatGuideLabel("New update available!", Color.DarkGreen, FontStyle.Bold, 1);
        }
        else
        {
            FormatGuideLabel("You are up-to-date.");
        }

        BtnFlashFirmware.Enabled = true;
        WriteToLogs($"Device scan complete. Ready for firmware upgrade.");

        BtnSync.Enabled = true;
        this.UseWaitCursor = false;
        return true;
    }

    private async Task FlashFirmware()
    {
        WriteToLogs("Starting LumenLab firmware upgrade.");
        WriteToLogs($"Is using custom User Settings? {(_userSettings.isActive ? "True" : "False")}");

        try
        {
            if (!(await ValidateHardware())) return;
            if (!(await DownloadResources())) return;

            var exitCode = await FlashWithEspTool();
            var latestTag = _context.AvailableReleases?[0].TagName;

            if (exitCode == 0)
            {
                FormatGuideLabel("You are up-to-date.");
                WriteToLogs($"Successful installation of LumenLab {latestTag}.");
                WriteToLogs("You may safely exit this tool.");
                MessageBox.Show($"Successful installation of LumenLab {latestTag}.", "Installation Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LblInstalledVersion.Text = latestTag;
            }
            else
            {
                FormatGuideLabel("Plug in your LumenLab and click Scan Devices");
                WriteToLogs($"Failed to flash LumenLab {latestTag}.");
                MessageBox.Show($"Failed to flash LumenLab {latestTag}.", "Installation Failure", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        finally
        {
            BtnFlashFirmware.Enabled = true;
        }
    }

    private async Task<bool> ValidateHardware()
    {
        BtnFlashFirmware.Enabled = false;
        _context.PortName = await DeviceService.DetectLumenLabPortAsync();
        if (_context.PortName is null)
        {
            LblInstalledVersion.Text = "N/A";
            FormatGuideLabel("Please connect the device and run again", Color.DarkRed, FontStyle.Bold);
            WriteToLogs("LumenLab was disconnected. Please connect the device and run again.");
            MessageBox.Show("LumenLab was disconnected. Please connect the device and run again.", "No LumenLab detected", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }

        var selectedRelease = GetSelectedRelease();

        if (selectedRelease is null)
        {
            FormatGuideLabel("Please select a version to install.", Color.DarkRed, FontStyle.Bold);
            WriteToLogs("Version to install was not selected.");
            MessageBox.Show("Please select a version to install.", "Select Version", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        var selectedReleaseVersionId = new Version(selectedRelease?.TagName?.Substring(1) ?? "0.0.0");

        DialogResult userDialogSelection;
        if (selectedReleaseVersionId == _context.FirmwareVersion)
        {
            userDialogSelection = MessageBox.Show($"You are about to install LumenLab version {selectedReleaseVersionId}, however you already have a that version installed.\n\nAre you sure you want to overwrite?", "Continue with overwrite?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (userDialogSelection == DialogResult.Cancel)
            {
                WriteToLogs("Cancelled LumenLab firmware update.");
                BtnFlashFirmware.Enabled = true;
                return false;
            }
        }
        else if (selectedReleaseVersionId < _context.FirmwareVersion)
        {
            userDialogSelection = MessageBox.Show($"You are about to install LumenLab version {selectedReleaseVersionId}, however you already have a newer version {_context.FirmwareVersion} installed.\n\nAre you sure you want to downgrade?", "Continue with downgrade?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (userDialogSelection == DialogResult.Cancel)
            {
                WriteToLogs("Cancelled LumenLab firmware update.");
                BtnFlashFirmware.Enabled = true;
                return false;
            }
        }
        BtnFlashFirmware.Enabled = false;
        return true;
    }

    private async Task<bool> DownloadResources()
    {
        var latestRelease = _context.AvailableReleases?[0];
        if (latestRelease is null)
        {
            throw new Exception("Error");
        }

        string downloadPath = Path.Combine(AppPaths.BinariesPath, latestRelease.TagName ?? "v99.99.99");
        if (!Directory.Exists(downloadPath))
        {
            WriteToLogs($"Creating directory {downloadPath}");
            Directory.CreateDirectory(downloadPath);
        }

        WriteToLogs($"Downloading LumenLab {latestRelease.TagName}");
        using var cts = new CancellationTokenSource();
        string zipPath = Path.Combine(downloadPath, "lumenlab-firmware.zip");

        try
        {
            var result = await _networkService.DownloadAsync(new Uri($"https://github.com/ericmcdaniel/lumenlab/releases/download/{latestRelease.TagName}/lumenlab-firmware.zip"), zipPath);
            if (!File.Exists(zipPath))
            {
                throw new FileNotFoundException("Download failed; firmware zip not found.");
            }

            ZipFile.ExtractToDirectory(zipPath, downloadPath, true);

            WriteToLogs("Download complete.");
            WriteToLogs($"Downloaded {result.BytesWritten.Bytes()}.");
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException)
        {
            WriteToLogs($"Error during firmware update: {ex.Message}");
            return false;
        }
        finally
        {
            if (File.Exists(zipPath))
            {
                File.Delete(zipPath);
            }
        }
    }

    private async Task<int> FlashWithEspTool()
    {
        var latestRelease = _context.AvailableReleases?[0];
        string downloadPath = Path.Combine(AppPaths.BinariesPath, latestRelease.TagName ?? "v99.99.99");
        string esptoolFullCmd = $"--chip esp32 --baud 921600 --port {_context.PortName} write_flash -z 0x1000 {Path.Combine(downloadPath, "bootloader.bin")} 0x8000 {Path.Combine(downloadPath, "partitions.bin")} 0x10000 {Path.Combine(downloadPath, "firmware.bin")}";

        WriteToLogs($"Running esptool.exe {esptoolFullCmd}");
        var exitCode = await DeviceService.RunEsptoolAsync(esptoolFullCmd, AppendLog);
        return exitCode;
    }
    
    private async Task ReadDevice()
    {
        var successfulRead = await ReadConnectedDeviceVersion();
        if (!successfulRead)
        {
            FormatGuideLabel("Plug in your LumenLab and click Scan Devices");
            MessageBox.Show("LumenLab was not detected. Please make sure the external power is on and try again.", "LumenLab Not Detected", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }
    }

    private async Task QueryGitHub()
    {
        WriteToLogs("Querying GitHub to check for updates.");
        var releases = await _networkService.GetReleasesAsync();

        _context.AvailableReleases = releases.OrderByDescending(r => r.PublishedAt).ToList();

        var gridRows = releases
            .OrderByDescending(r => r.PublishedAt)
            .Select(r => new ReleaseGridRow
            {
                TagName = r.TagName ?? string.Empty,
                Name = r.Name?.Substring(r.Name.IndexOf("-") + 2) ?? string.Empty,
                PublishedAt = r.PublishedAt ?? new DateTime(),
                Release = r
            })
            .ToList();

        _releaseBindingSource.DataSource = gridRows;

        LblLatestRelease.Text = releases[0].TagName;

        foreach (var release in releases)
        {
            WriteToLogs($"{release.TagName} - {release.PublishedAt}");
            foreach (var asset in release.Assets)
            {
                WriteToLogs($"  Asset: {asset.Name} -> {asset.BrowserDownloadUrl}");
            }
        }
    }

    private GitHubRelease? GetSelectedRelease()
    {
        if (_releaseBindingSource.Current is ReleaseGridRow row)
            return row.Release;

        return null;
    }

    private void FormatGuideLabel(string text, Color? color = null, FontStyle? fontStyle = null, int? sizeDelta = 0)
    {
        LblUpdateAlert.Clear();

        LblUpdateAlert.Text = text;

        LblUpdateAlert.SelectionStart = 0;
        LblUpdateAlert.SelectionLength = LblUpdateAlert.TextLength;

        LblUpdateAlert.SelectionAlignment = HorizontalAlignment.Center;
        LblUpdateAlert.SelectionColor = color ?? Color.Black;
        LblUpdateAlert.SelectionFont = new Font(
            LblUpdateAlert.Font.FontFamily,
            LblUpdateAlert.Font.Size + (sizeDelta ?? 0),
            fontStyle ?? FontStyle.Regular
        );

        LblUpdateAlert.SelectionLength = 0;
    }

    private void WriteToLogs(string log)
    {
        outputBox.AppendText($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}] - {log}{Environment.NewLine}");
    }

    private void AppendLog(string text)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<string>(AppendLog), text);
            return;
        }

        WriteToLogs(text);
    }

    private async void BtnFlashFirmware_Click(object sender, EventArgs e)
    {
        await FlashFirmware();
    }

    private async void BtnSync_Click(object sender, EventArgs e)
    {
        await ReadDevice();
    }

    private void SaveControllerSettingsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog();

        dialog.Title = "Save Controller Configuration";
        dialog.Filter = "JSON Files (*.json)|*.json";
        dialog.DefaultExt = "json";
        dialog.AddExtension = true;
        dialog.FileName = "lumenlab-controller-settings.json";

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                File.WriteAllText(dialog.FileName, "{}");
                MessageBox.Show("Successfully saved your controller settings.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                WriteToLogs($"Successfully saved your controller settings.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save controller settings. Try again.", "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                WriteToLogs($"Failed to save controller settings. Error message: {ex}");
            }
        }
    }

    private void LoadControllerSettingsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();

        dialog.Title = "Load Controller Configuration";
        dialog.Filter = "JSON Files (*.json)|*.json";

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            string path = dialog.FileName;

            // Placeholder for future implementation
            MessageBox.Show($"Selected config file:\n{path}");
        }
    }

    private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void ChkCustomizeConfiguration_CheckedChanged(object sender, EventArgs e)
    {
        _userSettings.isActive = !_userSettings.isActive;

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

    private void ToggleDebugWindowToolStripMenuItem_Click(object sender, EventArgs e)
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

    private void TxtNumLeds_ValueChanged(object sender, EventArgs e)
    {
        _userSettings.TotalLeds = (int)TxtNumLeds.Value;
    }

    private void TxtMacAddress_TextChanged(object sender, EventArgs e)
    {
        _userSettings.MacAddress = TxtMacAddress.Text;
    }

    private void TxtSerialBaud_ValueChanged(object sender, EventArgs e)
    {
        _userSettings.SerialBaud = (int)TxtSerialBaud.Value;
    }

    private void TxtBound1_ValueChanged(object sender, EventArgs e)
    {
        _userSettings.Boundaries[0] = (int)TxtBound1.Value;
    }

    private void TxtBound2_ValueChanged(object sender, EventArgs e)
    {
        _userSettings.Boundaries[1] = (int)TxtBound2.Value;
    }

    private void TxtBound3_ValueChanged(object sender, EventArgs e)
    {
        _userSettings.Boundaries[2] = (int)TxtBound3.Value;
    }
}
