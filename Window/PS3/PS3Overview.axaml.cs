using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using RentalNet.Models;

namespace RentalNet;

public partial class PS3Overview : UserControl
{
    private PS3 _ps3;
    public PS3Overview(PS3 ps3)
    {
        InitializeComponent();
        _ps3 = ps3;
    }
}