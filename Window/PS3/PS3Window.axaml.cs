using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using RentalNet.Models;

namespace RentalNet;

public partial class PS3Window : Window
{
    private PS3 _ps3;
    public PS3Window(PS3 ps3)
    {
        InitializeComponent();
        _ps3 = ps3;
    }

    private void Overview_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PageHost.Content = new PS3Overview(_ps3);
    }
}