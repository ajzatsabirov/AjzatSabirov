using System;
using System.IO;
using System.Text.Json;

namespace ControlWork;

internal static class Config
{
    public static string FilePath { get; private set; } = "";
    public static string OutPath { get; private set; } = "";
    public static int Port { get; private set; }
    public static int ChunkSize { get; private set; }

    static Config()
    {
        Load();
    }

    public static void Load()
    {
        string jsonPath = Path.Combine(AppContext.BaseDirectory, "config.json");

        if (!File.Exists(jsonPath))
            throw new FileNotFoundException($"Файл конфигурации не найден: {jsonPath}");

        string json = File.ReadAllText(jsonPath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var data = JsonSerializer.Deserialize<ConfigData>(json, options)
                   ?? throw new Exception("Не удалось прочитать config.json");

        FilePath = Path.IsPathRooted(data.FilePath)
            ? data.FilePath
            : Path.Combine(AppContext.BaseDirectory, data.FilePath);

        OutPath = Path.IsPathRooted(data.OutPath)
            ? data.OutPath
            : Path.Combine(AppContext.BaseDirectory, data.OutPath);
        Port = data.Port;
        ChunkSize = data.ChunkSize;
    }
    
    private class ConfigData
    {
        public string FilePath { get; set; } = "";
        public string OutPath { get; set; } = "";
        public int Port { get; set; }
        public int ChunkSize { get; set; }
    }
}