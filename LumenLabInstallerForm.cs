using LumenLabInstaller.Infrastructure;
using LumenLabInstaller.Services;
using Humanizer;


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
                await ToolManager.RunEsptoolAsync("--chip esp32 --baud 921600 write_flash -z 0x1000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\virtualization\\bootloader.bin 0x8000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\virtualization\\partitions.bin 0x10000 C:\\Users\\McDan\\development\\lumenlab\\.pio\\build\\virtualization\\firmware.bin", AppendLog, cts.Token);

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
    }
}
