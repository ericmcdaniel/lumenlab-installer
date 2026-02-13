using LumenLabInstaller.Services;

namespace LumenLabInstaller
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var httpClient = new HttpClient();
            var downloadService = new BinaryDownloadService(httpClient);

            ToolManager.EnsureEsptoolExists();
            Application.Run(new LumenLabInstallerForm(downloadService));
        }
    }
}