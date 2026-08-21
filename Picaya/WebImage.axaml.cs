using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Picaya.models;

namespace Picaya;

public partial class WebImage : UserControl
{
    public WebImage()
    {
        InitializeComponent();
        DataContext = new WebImageViewModel();

        // if (Design.IsDesignMode)
        // {
        //     _ =
        //         LoadImage(new Uri("https://t.alcy.cc/pc"));
        // }
    }

    public void SetError(string error)
    {
        var vm = DataContext as WebImageViewModel;
        if (vm is null) return;
        vm.ImageError = error;
    }

    public async Task LoadImage(Uri url)
    {
        var vm = DataContext as WebImageViewModel;
        if (vm is null) return;

        vm.IsLoading = true;

        var result = await ImageHelper.LoadFromUrl(url);
        vm.IsLoading = false;
        vm.ImageError = "";
        if (result.Error is not null)
        {
            vm.ImageError = result.Error.Message;
        }

        if (result.Bitmap is not null)
        {
            ImageDisplay.Source = result.Bitmap;
            // Console.WriteLine(
            //     $"Image size {result.Bitmap.Size} Image Display size {ImageDisplay.Bounds} x {ImageDisplay.Height}");
        }
    }

    public static class ImageHelper
    {
        public class Response(
            Bitmap? bitmap,
            HttpRequestException? error)
        {
            public Bitmap? Bitmap { get; set; } = bitmap;
            public HttpRequestException? Error { get; set; } = error;
        }

        public static async Task<Response> LoadFromUrl(Uri url)
        {
            using var httpClient = new HttpClient();
            try
            {
                var response = await httpClient.GetAsync(url);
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