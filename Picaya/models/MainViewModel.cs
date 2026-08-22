using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Picaya.models;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial WebImageViewModel WebImageModel { get; set; } = new();

    [RelayCommand]
    private void QuickSave()
    {
        var source = WebImageModel.ImageSource;
        if (source is not null)
        {
            Storage.QuickSave(source);
        }
    }
}