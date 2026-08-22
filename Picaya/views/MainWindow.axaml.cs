using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Picaya.models;

namespace Picaya.views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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