using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LumenLabInstaller.Services
{
    public interface IConfigManager
    {
        Config LoadConfig();
        void SaveConfig(Config config);
    }
}
