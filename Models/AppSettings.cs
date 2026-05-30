using Newtonsoft.Json;

namespace ApexDroid.Models;

public class AppSettings
{
    public string ApktoolPath { get; set; } = string.Empty;
    public string JavaPath { get; set; } = "java";
    public string UberSignerPath { get; set; } = string.Empty;
    public string WorkspaceDirectory { get; set; } = string.Empty;
    public string LastKeystorePath { get; set; } = string.Empty;
    public bool AutoDetectJava { get; set; } = true;
    public bool VerboseOutput { get; set; } = false;
    public bool FrameworkInstall { get; set; } = false;

    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ApexDroid", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch { }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, JsonConvert.SerializeObject(this, Formatting.Indented));
        }
        catch { }
    }
}
