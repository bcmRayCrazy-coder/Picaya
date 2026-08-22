using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Picaya.models;

public partial class WebImageViewModel : ViewModelBase
{
    private readonly Random _random = new();

    [ObservableProperty] public partial bool IsLoading { get; set; } = false;
    [ObservableProperty] public partial string ImageError { get; set; } = "";
    [ObservableProperty] public partial Bitmap? ImageSource { get; set; }

    [RelayCommand(CanExecute = nameof(CanRandomImage))]
    public void RandomImage()
    {
        var providers = Storage.AppConfig.RandomImageProvider;
        if (providers.Count <= 0)
        {
            ImageError = $"No image providers. Please config at {Storage.ConfigFolderPath}/config.yaml";
            return;
        }

        var item = providers[_random.Next(providers.Count - 1)];

        Console.WriteLine("Fetch random Image");
        _ = LoadImageCommand(
            new Uri(item));
    }

    private bool CanRandomImage()
    {
        return !IsLoading;
    }

    [RelayCommand]
    private async Task LoadImageCommand(Uri url)
    {
        IsLoading = true;

        var result = await ImageHelper.LoadFromUrl(url);
        IsLoading = false;
        if (result.Error is not null)
        {
            ImageError = result.Error.Message;
        }

        if (result.Bitmap is not null)
        {
            ImageSource = result.Bitmap;
        }
    }

    public static class ImageHelper
    {
        private static readonly HttpClient HttpClient = new();

        public class Response(
            Bitmap? bitmap,
            HttpRequestException? error)
        {
            public Bitmap? Bitmap { get; set; } = bitmap;
            public HttpRequestException? Error { get; set; } = error;
        }

        public static async Task<Response> LoadFromUrl(Uri url)
        {
            try
            {
                var response = await HttpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var data = await response.Content.ReadAsByteArrayAsync();
                return new Response(new Bitmap(new MemoryStream(data)), null);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine(ex.Message);
                return new Response(null, ex);
            }
        }
    }
}