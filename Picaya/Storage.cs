using System;
using System.IO;
using System.Xml;
using Avalonia.Media.Imaging;
using YamlDotNet.Serialization;

namespace Picaya;

public class Storage
{
    public static string ConfigFolderPath =
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "/picaya";

    public static Config AppConfig = new();

    /**
     * Initialize storage: Creating folders, loading configs, etc.
     */
    public static void Initialize()
    {
        if (!Directory.Exists(ConfigFolderPath))
        {
            Console.WriteLine("Create config directory " + ConfigFolderPath);
            Directory.CreateDirectory(ConfigFolderPath);
            var yamlContent = new SerializerBuilder().Build().Serialize(new Config());
            File.WriteAllText(ConfigFolderPath + "/config.yaml", yamlContent);
        }

        Console.WriteLine("Load config");
        AppConfig = Config.LoadFromFile(ConfigFolderPath + "/config.yaml");

        Directory.CreateDirectory(AppConfig.QuickSavePath);
        Console.WriteLine($"Random Image Providers: {AppConfig.RandomImageProvider.Count}");
    }

    public static void QuickSave(Bitmap bitmap)
    {
        var name = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        Save(AppConfig.QuickSavePath + $"/{name}.png", bitmap);
    }

    public static void Save(string path, Bitmap bitmap)
    {
        bitmap.Save(path, path.EndsWith(".jpg") || path.EndsWith(".jpeg")
            ? new JpegBitmapEncoderOptions()
            : new PngBitmapEncoderOptions());
    }
}