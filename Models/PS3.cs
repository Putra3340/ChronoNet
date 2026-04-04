using System;
using System.Collections.Generic;
using System.Text;

namespace RentalNet.Models
{
    public class PS3
    {
        public NetworkInfo Network { get; set; } = new();
        public HardwareInfo Hardware { get; set; } = new();
        public SystemInfo System { get; set; } = new();
        public StorageInfo Storage { get; set; } = new();
        public PowerInfo Power { get; set; } = new();
        public WebManInfo WebMan { get; set; } = new();
    }

    public class NetworkInfo
    {
        public string IPAddress { get; set; }

        public string MACAddress { get; set; }

        // Wired or Wireless connection
        public ConnectionType ConnectionType { get; set; }
    }

    public class HardwareInfo
    {
        public string ModelName { get; set; }

        public string FirmwareVersion { get; set; }

        // Console PSID (better stored as raw bytes)
        public byte[] PSID { get; set; }

        // Console IDPS (better stored as raw bytes)
        public byte[] IDPS { get; set; }
    }

    public class SystemInfo
    {
        // CPU temperature in Celsius
        public short CpuTemperature { get; set; }

        // RSX temperature in Celsius
        public short RsxTemperature { get; set; }

        // Fan speed in percentage (0–100)
        public short FanSpeedPercent { get; set; }

        // Fan control mode (Auto / Manual)
        public FanMode FanMode { get; set; }

        // System uptime (can be incremented locally and resynced from PS3)
        public TimeSpan Uptime { get; set; }
    }

    public class StorageInfo
    {
        // Memory usage in KB
        public long MemoryUsageKb { get; set; }

        // Free disk space in MB
        public long DiskFreeSpaceMb { get; set; }
    }

    public class PowerInfo
    {
        // Number of times PS3 turned on
        public int TotalPowerOn { get; set; }

        // Number of times PS3 turned off normally
        public int TotalPowerOff { get; set; }

        // Number of crashes / unexpected shutdowns
        public int TotalPowerCrashed { get; set; }

        // Total time the console has been powered on
        public TimeSpan TotalOnTime { get; set; }
    }

    public class WebManInfo
    {
        // Installed WebMAN MOD version
        public string Version { get; set; }
    }

    public enum ConnectionType
    {
        Wired,
        Wireless
    }

    public enum FanMode
    {
        Auto,
        Manual
    }
}
