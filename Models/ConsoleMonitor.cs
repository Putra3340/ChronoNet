using Avalonia.Controls.Notifications;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Timers;

namespace RentalNet.Models
{
    public enum ConsoleStatus
    {
        Active,
        Idle,
    }
    public class ConsoleMonitor : INotifyPropertyChanged
    {
        public string PSID { get; set; }
        public string Name { get; set; }
        public string IP { get; set; }
        public string Activity { get; set; }
        public string RemainingTime { get => Remaining.ToString(@"hh\:mm\:ss"); }
        public ConsoleStatus Status { get; set; }

        // Color
        public string AccentForeground { get; set; } = "#9ECAFF";

        public Timer Timer { get; set; } = new Timer(1000); // 1 sec
        public TimeSpan Remaining { get; set; } = TimeSpan.Zero;
        public PS3 PS3 { get; set; }

        public void ChangeStatus(ConsoleStatus status)
        {
            Status = status;
            if(status == ConsoleStatus.Active)
            {
                AccentForeground = "#9ECAFF";
            }
            else
            {
                AccentForeground = "#A1A1AA";
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentForeground)));
        }

        public void Start(TimeSpan duration)
        {
            Remaining = duration;
            Timer.Start();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RemainingTime)));
        }

        public void Pause()
        {
            Timer.Stop();
        }
        public void Resume()
        {
            Timer.Start();
        }

        private void Timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            if (Remaining.TotalSeconds > 0)
            {
                Remaining = Remaining.Subtract(TimeSpan.FromSeconds(1));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RemainingTime)));
            }
            else
            {
                Timer.Stop();
            }
        }

        public void AddTime(TimeSpan time)
        {
            Remaining += time;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RemainingTime)));
        }
        public ConsoleMonitor(PS3 ps3)
        {
            PS3 = ps3;
            Timer.Elapsed += Timer_Elapsed;
            Timer.Start();
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
