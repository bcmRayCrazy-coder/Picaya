using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Picaya.models;

namespace Picaya;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnQuickSaveClicked(object? sender, RoutedEventArgs e)
    {
        var source = MyWebImage.ImageDisplay.Source;
        if (source is Bitmap bitmap)
        {
            Storage.QuickSave(bitmap);
        }
    }

    public override void EndInit()
    {
        base.EndInit();
        if (!Design.IsDesignMode)
        {
            Console.WriteLine(DataContext);
            if (DataContext is MainViewModel vm)
            {
                vm.WebImageModel.RandomImage();
            }
        }
    }
}