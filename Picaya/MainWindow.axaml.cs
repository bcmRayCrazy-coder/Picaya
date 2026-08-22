using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;

namespace Picaya;

public partial class MainWindow : Window
{
    private Random _random = new();

    public MainWindow()
    {
        InitializeComponent();
        if (!Design.IsDesignMode)
        {
            RandomImage();
        }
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

    private void OnQuickSaveClicked(object? sender, RoutedEventArgs e)
    {
        var source = MyWebImage.ImageDisplay.Source;
        if (source is Bitmap bitmap)
        {
            Storage.QuickSave(bitmap);
        }
    }
}