using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace RentalNet.Models
{
    public static class StaticBinding
    {
        public static ObservableCollection<ConsoleMonitor> ConsoleList = new()
        {
            new ConsoleMonitor(new PS3() {Hardware = new HardwareInfo{IDPS = new byte[8] { 0x69, 0x69, 0x69, 0x69, 0x69, 0x69, 0x69, 0x69 } },Network = new NetworkInfo{ IPAddress = "192.168.69.69" } }),
            new ConsoleMonitor(new PS3() {Hardware = new HardwareInfo{IDPS = new byte[8] { 0x69, 0x69, 0x69, 0x69, 0x69, 0x69, 0x69, 0x69 } },Network = new NetworkInfo{ IPAddress = "192.168.69.69" } }),
            new ConsoleMonitor(new PS3() {Hardware = new HardwareInfo{IDPS = new byte[8] { 0x69, 0x69, 0x69, 0x69, 0x69, 0x69, 0x69, 0x69 } },Network = new NetworkInfo{ IPAddress = "192.168.69.69" } }),
            
        };
        public static ObservableCollection<Notification> NotificationList = new ObservableCollection<Notification>() { new Notification { Message = "This is notification" } };
    }
}
