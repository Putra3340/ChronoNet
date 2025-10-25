using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChronoNet.Models
{
    public class PS3Model
    {
        public string IPAddress { get; set; }
        public string ModelName { get; set; }
        public string FirmwareVersion { get; set; }
        public string PSID { get; set; } // Maybe better with byte[]
        public string IDPS { get; set; } // Maybe better with byte[]
        public string MACAddress { get; set; }
        public string ConnectionType { get; set; } // Wired or Wireless
        public short FanSpeed { get; set; } // in percentage, ain't no way it's more than 100
        public string FanMode { get; set; } // Auto or Manual
        public short CPU_Temperature { get; set; } // in Celsius
        public short RSX_Temperature { get; set; } // in Celsius
        public string MemoryUsage { get; set; } // in KB
        public string DiskFreeSpace { get; set; } // in MB
        public TimeSpan Uptime { get; set; } // set as TimeSpan and increase it every second, but if need sync with PS3 again, get the value again
        public string TotalOnPower { get; set; } // string because it can be in days, hours, minutes, seconds format
        public int TotalPowerOn { get; set; } // number of times PS3 turned on

        // im not sure about these two values, need more research
        public int TotalPowerOff { get; set; } // number of times PS3 turned off
        public int TotalPowerCrashed { get; set; } // number of times PS3 crashed / unexpected shutdown / power loss etc

        public string WebManVersion { get; set; } // WebMan MOD version installed
    }
}
