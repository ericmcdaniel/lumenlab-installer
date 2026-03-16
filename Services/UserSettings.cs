using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LumenLabInstaller.Services;

public class UserSettings
{
    public bool isActive = false;
    public int TotalLeds { get; set; } = 300;
    public string ControllerType { get; set; } = "PS3";
    public string MacAddress { get; set; } = "00:00:00:00:00:00";
    public int SerialBaud { get; set; } = 921600;
    public int[] Boundaries { get; set; } = [ 75, 150, 225 ];
}
