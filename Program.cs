using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Hosting;
using LumenLabInstaller;
using LumenLabInstaller.Services;
using LumenLabInstaller.Models;


internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var host = Host.CreateDefaultBuilder()
        .ConfigureServices((context, services) =>
        {
            services.AddSingleton<InstallerContext>();
            services.AddSingleton<DeviceDiscoveryService>();
            services.AddSingleton<FirmwareService>();
            services.AddHttpClient<BinaryDownloadService>();
            services.AddTransient<LumenLabInstallerForm>();
        })
        .Build();

        var form = host.Services.GetRequiredService<LumenLabInstallerForm>();
        Application.Run(form);
    }
}