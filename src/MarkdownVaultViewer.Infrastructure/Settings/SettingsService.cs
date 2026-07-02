using System.Text.Json;

namespace MarkdownVaultViewer.Infrastructure.Settings;

/// <summary>
/// 配置服務
/// </summary>
public class SettingsService
{
    private readonly string _configPath;
    private AppSettings _settings;
    
    public SettingsService()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appFolder = Path.Combine(appDataPath, "MarkdownVaultViewer");
        
        if (!Directory.Exists(appFolder))
        {
            Directory.CreateDirectory(appFolder);
        }
        
        _configPath = Path.Combine(appFolder, "config.json");
        _settings = LoadSettings();
    }
    
    public AppSettings Settings => _settings;
    
    private AppSettings LoadSettings()
    {
        if (!File.Exists(_configPath))
        {
            var defaultSettings = GetDefaultSettings();
            SaveSettings(defaultSettings);
            return defaultSettings;
        }
        
        var json = File.ReadAllText(_configPath);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? GetDefaultSettings();
    }
    
    public void SaveSettings(AppSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
        File.WriteAllText(_configPath, json);
    }
    
    private AppSettings GetDefaultSettings()
    {
        return new AppSettings
        {
            Version = "1.0",
            Editor = new EditorSettings
            {
                FontSize = 14,
                FontFamily = "Consolas",
                AutoSave = true,
                AutoSaveDelay = 2000
            },
            Preview = new PreviewSettings
            {
                ShowPreview = true,
                Theme = "github"
            },
            Window = new WindowSettings
            {
                Width = 1200,
                Height = 800
            }
        };
    }
}

public class AppSettings
{
    public string Version { get; set; } = "1.0";
    public EditorSettings Editor { get; set; } = new();
    public PreviewSettings Preview { get; set; } = new();
    public WindowSettings Window { get; set; } = new();
    public List<RecentVault> RecentVaults { get; set; } = new();
}

public class EditorSettings
{
    public int FontSize { get; set; } = 14;
    public string FontFamily { get; set; } = "Consolas";
    public bool AutoSave { get; set; } = true;
    public int AutoSaveDelay { get; set; } = 2000;
}

public class PreviewSettings
{
    public bool ShowPreview { get; set; } = true;
    public string Theme { get; set; } = "github";
}

public class WindowSettings
{
    public int Width { get; set; } = 1200;
    public int Height { get; set; } = 800;
}

public class RecentVault
{
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime LastOpened { get; set; }
}