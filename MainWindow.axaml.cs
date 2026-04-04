using Avalonia.Controls;
using RentalNet.Api;
using RentalNet.Models;
using RentalNet.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RentalNet
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            cbx_adapter.ItemsSource = NetworkHelper.GetAdapters();
        }
        public async Task ShowNotification(string message)
        {
            var notif = new Notification { Message = message };
            StaticBinding.NotificationList.Add(notif);

            await Task.Delay(3000);

            StaticBinding.NotificationList.Remove(notif);
        }

        private async void Scan_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (cbx_adapter is not ComboBox combo || cbx_adapter.SelectedItem is not NetworkAdapter adapter)
                return;

            var baseIp = string.Join(".", adapter.Gateway.Split('.').Take(3));
            _ = ShowNotification($"Scanning {baseIp}.1 - {baseIp}.254");
            var tasklist = new List<Task>();
            for (int i = 0; i < 255; i++)
            {
                tasklist.Add(Api.Api.GetPS3Model($"{baseIp}.{i}"));
            }
            await Task.WhenAll(tasklist);
        }

        private void Console_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.DataContext is not PS3 ps3) return;
            var ps3window = new PS3Window(ps3);
            ps3window.ShowDialog(this);
        }
    }
}