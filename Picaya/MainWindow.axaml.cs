using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Picaya;

public partial class MainWindow : Window
{
    private Random _random = new();

    public MainWindow()
    {
        InitializeComponent();
        RandomImage();
    }

    private void OnRandomBtnClicked(object? sender, RoutedEventArgs e)
    {
        RandomImage();
    }

    private void RandomImage()
    {
        var providers = Storage.AppConfig.RandomImageProvider;
        if (providers.Count <= 0)
        {
            MyWebImage.SetError($"No image providers. Please config at {Storage.ConfigFolderPath}/config.yaml");
            return;
        }

        var item = providers[_random.Next(providers.Count - 1)];

        Console.WriteLine("Fetch random Image");
        _ = MyWebImage.LoadImage(
            new Uri(item));
    }
}