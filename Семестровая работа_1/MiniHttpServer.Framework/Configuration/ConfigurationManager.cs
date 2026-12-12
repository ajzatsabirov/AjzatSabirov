using System.Text.Json;

namespace MiniHttpServer.Framework.Configuration;

public sealed class ConfigurationManager
{
    private static readonly Lazy<ConfigurationManager> _instance = 
        new(() => new ConfigurationManager());
    
    public static ConfigurationManager Instance => _instance.Value;
    
    public ServerSettings Settings { get; private set; }
    
    private ServerSettings LoadSettings()
    {
        string json = File.ReadAllText("settings.json");
        return JsonSerializer.Deserialize<ServerSettings>(json) 
               ?? throw new InvalidOperationException("Не удалось загрузить настройки");
    }
    
    private EmailSettings LoadEmailSettings()
    {
        string json = File.ReadAllText("email-settings.json");
        return JsonSerializer.Deserialize<EmailSettings>(json) 
               ?? throw new InvalidOperationException("Не удалось загрузить email-settings.json");
    }
    private readonly Lazy<EmailSettings> _emailSettings;
    public EmailSettings EmailSettings => _emailSettings.Value;

    private ConfigurationManager()
    {
        Settings = LoadSettings();
        _emailSettings = new Lazy<EmailSettings>(() => LoadEmailSettings());
    
        string envConn = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(envConn))
        {
            Settings.ConnectionString = envConn;
        }
        string envHost = Environment.GetEnvironmentVariable("SERVER_HOST");
        if (!string.IsNullOrWhiteSpace(envHost))
        {
            Settings.Host = envHost;
        }
    }
}