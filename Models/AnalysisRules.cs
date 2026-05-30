using Newtonsoft.Json;

namespace ApexDroid.Models;

public class AnalysisRule
{
    public string Id { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Pattern { get; set; } = string.Empty;
    public string Severity { get; set; } = "Medium";
    public bool Enabled { get; set; } = true;

    public IssueSeverity ParsedSeverity => Severity switch
    {
        "Critical" => IssueSeverity.Critical,
        "High" => IssueSeverity.High,
        "Medium" => IssueSeverity.Medium,
        "Low" => IssueSeverity.Low,
        _ => IssueSeverity.Info
    };
}

public class AnalysisRulesConfig
{
    public List<AnalysisRule> Rules { get; set; } = new();

    private static readonly string RulesPath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "analysis_rules.json");

    public static AnalysisRulesConfig Load()
    {
        if (File.Exists(RulesPath))
        {
            var json = File.ReadAllText(RulesPath);
            return JsonConvert.DeserializeObject<AnalysisRulesConfig>(json) ?? GetDefaults();
        }
        var defaults = GetDefaults();
        defaults.Save();
        return defaults;
    }

    public void Save()
    {
        File.WriteAllText(RulesPath, JsonConvert.SerializeObject(this, Formatting.Indented));
    }

    public static AnalysisRulesConfig GetDefaults() => new()
    {
        Rules = new List<AnalysisRule>
        {
            // Root Detection
            new() { Id="root-001", Category="Root Detection", Title="Magisk Detection", Description="App checks for Magisk root manager", Pattern="magisk|MagiskManager", Severity="High" },
            new() { Id="root-002", Category="Root Detection", Title="SuperSU Check", Description="App checks for SuperSU binary", Pattern="su|SuperSU|superuser", Severity="High" },
            new() { Id="root-003", Category="Root Detection", Title="Root Binary Check", Description="Checks for common root binaries", Pattern="/system/xbin/su|/system/bin/su|/sbin/su", Severity="Medium" },

            // Emulator Detection
            new() { Id="emu-001", Category="Emulator Detection", Title="QEMU Detection", Description="App checks for QEMU emulator strings", Pattern="generic|goldfish|qemu|sdk_gphone", Severity="Medium" },
            new() { Id="emu-002", Category="Emulator Detection", Title="Genymotion Detection", Description="App checks for Genymotion emulator", Pattern="genymotion|vbox", Severity="Medium" },
            new() { Id="emu-003", Category="Emulator Detection", Title="ADB Enabled Check", Description="App checks if ADB is enabled", Pattern="adb_enabled|ro.debuggable", Severity="Low" },

            // Hardcoded Secrets
            new() { Id="sec-001", Category="Hardcoded Secrets", Title="Hardcoded API Key", Description="Possible hardcoded API key found", Pattern="api_key|apikey|API_KEY|APIKEY", Severity="Critical" },
            new() { Id="sec-002", Category="Hardcoded Secrets", Title="Hardcoded Token", Description="Possible hardcoded auth token", Pattern="access_token|bearer|Bearer|Authorization.*Basic", Severity="Critical" },
            new() { Id="sec-003", Category="Hardcoded Secrets", Title="Hardcoded Password", Description="Hardcoded password or secret", Pattern="password=|secret=|passwd=|pwd=", Severity="Critical" },
            new() { Id="sec-004", Category="Hardcoded Secrets", Title="Private Key Material", Description="Private key data in code", Pattern="BEGIN PRIVATE KEY|BEGIN RSA|-----BEGIN", Severity="Critical" },

            // Insecure Networking
            new() { Id="net-001", Category="Insecure Networking", Title="HTTP Plain Text", Description="App uses insecure HTTP connections", Pattern="http://|HttpURLConnection", Severity="High" },
            new() { Id="net-002", Category="Insecure Networking", Title="SSL Pinning Bypass", Description="Potential SSL certificate bypass", Pattern="setHostnameVerifier|ALLOW_ALL_HOSTNAME|trustAllCerts", Severity="Critical" },
            new() { Id="net-003", Category="Insecure Networking", Title="Cleartext Traffic", Description="Cleartext traffic allowed", Pattern="android:usesCleartextTraffic=\"true\"", Severity="High" },

            // Data Storage
            new() { Id="data-001", Category="Data Storage", Title="External Storage Write", Description="App writes to external storage", Pattern="getExternalStorage|WRITE_EXTERNAL_STORAGE", Severity="Medium" },
            new() { Id="data-002", Category="Data Storage", Title="Insecure SharedPrefs", Description="Sensitive data in SharedPreferences", Pattern="MODE_WORLD_READABLE|MODE_WORLD_WRITEABLE", Severity="High" },
            new() { Id="data-003", Category="Data Storage", Title="SQLite Raw Query", Description="Raw SQL query (injection risk)", Pattern="rawQuery|execSQL", Severity="Medium" },

            // Dangerous Permissions
            new() { Id="perm-001", Category="Permissions", Title="READ_SMS Permission", Description="App requests SMS read access", Pattern="READ_SMS|RECEIVE_SMS", Severity="High" },
            new() { Id="perm-002", Category="Permissions", Title="RECORD_AUDIO Permission", Description="App requests microphone access", Pattern="RECORD_AUDIO", Severity="Medium" },
            new() { Id="perm-003", Category="Permissions", Title="ACCESS_FINE_LOCATION", Description="App requests precise location", Pattern="ACCESS_FINE_LOCATION", Severity="Medium" },

            // Anti-Debugging
            new() { Id="dbg-001", Category="Anti-Debug", Title="Debugger Detection", Description="App checks if debugger is attached", Pattern="isDebuggerConnected|ptrace|TracerPid", Severity="Low" },
            new() { Id="dbg-002", Category="Anti-Debug", Title="Frida Detection", Description="App may detect Frida hooking framework", Pattern="frida|FRIDA|gadget", Severity="Medium" },
        }
    };
}
