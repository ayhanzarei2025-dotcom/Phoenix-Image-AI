using System.IO;
using System.Text.Json;

namespace PhoenixImage.Services;

public class AppSettings
{
    public string BackendUrl { get; set; } = "http://127.0.0.1:8000";
    public string ModelsRoot { get; set; } = "models";
    public string OutputsPath { get; set; } = "outputs";
    public string Language { get; set; } = "fa";
    public int DefaultWidth { get; set; } = 512;
    public int DefaultHeight { get; set; } = 512;
    public int DefaultStepsQuality { get; set; } = 25;
    public int DefaultStepsFast { get; set; } = 4;
    public double DefaultGuidanceQuality { get; set; } = 7.0;
    public double DefaultGuidanceFast { get; set; } = 0.0;
    public string LastEngine { get; set; } = "phoenix_quality";
}

public class SettingsService
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "PhoenixImage",
        "settings.json");

    private AppSettings _settings = new();

    public AppSettings Current => _settings;

    public void Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                _settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch
        {
            _settings = new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            var dir = Path.GetDirectoryName(SettingsPath)!;
            Directory.CreateDirectory(dir);
            var json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch
        {
            // ignore save errors for now
        }
    }
}
