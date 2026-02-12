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
            string basePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LumenLab");

            Directory.CreateDirectory(basePath);

        }

        private async void btnDownload_Click(object sender, EventArgs e)
        {
            btnDownload.Enabled = false;

            try
            {
                outputBox.AppendText("Downloading LumenLab v0.3.0." + Environment.NewLine);
                var result = await _downloadService.DownloadAsync(
                    new Uri("https://github.com/ericmcdaniel/lumenlab/archive/refs/tags/v0.3.0.zip"),
                    Path.Combine(AppPaths.BinariesPath, "lumenlab_v0-3-0.zip"));

                outputBox.AppendText("Download complete." + Environment.NewLine);
                outputBox.AppendText($"Downloaded {result.BytesWritten.Bytes()}." + Environment.NewLine);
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
