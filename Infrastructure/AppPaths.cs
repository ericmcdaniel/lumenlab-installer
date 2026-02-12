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
        public static string BasePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "lumenlab");

        public static string BinariesPath => Path.Combine(BasePath, "bin");

        static AppPaths()
        {
            Directory.CreateDirectory(BasePath);
            Directory.CreateDirectory(BinariesPath);
        }
    }
}
