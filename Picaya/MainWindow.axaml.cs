using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Picaya;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void RandomImage(object? sender, RoutedEventArgs e)
    {
        Console.WriteLine("Fetch random Image");
        _ = MyWebImage.LoadImage(
            new Uri("https://t.alcy.cc/pc"));
    }
}