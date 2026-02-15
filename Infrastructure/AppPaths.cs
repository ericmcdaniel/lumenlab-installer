using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LumenLabInstaller.Infrastructure
{
    public static class AppPaths
    {
        // Should go to %LocalAppData% \ LumenLab
        public static string BasePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LumenLab");

        public static string BinariesPath => Path.Combine(BasePath, "bin");

        public static string ToolsFolder => Path.Combine(BasePath, "tools");
        
        public static string EsptoolPath => Path.Combine(ToolsFolder, "esptool.exe");

        public static string ConfigFilePath = Path.Combine(BasePath, "config.json");

        static AppPaths()
        {
            Directory.CreateDirectory(BasePath);
            Directory.CreateDirectory(BinariesPath);
        }
    }
}
