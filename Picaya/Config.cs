using System;
using System.Collections.Generic;
using System.IO;
using YamlDotNet.Serialization;

namespace Picaya;

public class Config
{
    public string QuickSavePath { get; set; } =
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) + "/picaya";

    public List<string> RandomImageProvider { get; set; } = ["https://t.alcy.cc/pc"];

    public static Config LoadFromFile(string filePath)
    {
        var reader = new StreamReader(filePath);
        var content = reader.ReadToEnd();
        reader.Dispose();
        return new DeserializerBuilder().Build().Deserialize<Config>(content);
    }
}