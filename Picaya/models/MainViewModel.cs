using CommunityToolkit.Mvvm.ComponentModel;

namespace Picaya.models;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial WebImageViewModel WebImageModel { get; set; } = new();
}