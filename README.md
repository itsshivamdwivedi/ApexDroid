# ApexDroid — Android Reverse Engineering Suite

A modern WPF/.NET 8 GUI tool for Android APK decompilation, static security analysis, rebuilding, and signing. Inspired by PulseAPK with a fresh UI and additional features.

## Features

- **Decompile** — Decode APK resources/sources via apktool with live console output and drag-and-drop support
- **Static Analysis** — Scan Smali/XML for security issues: hardcoded secrets, insecure networking, root/emulator detection, dangerous permissions, anti-debug techniques
- **Build APK** — Recompile modified projects back into valid APKs
- **Sign APK** — Sign with uber-apk-signer using custom keystores
- **Fully customizable rules** — Edit `analysis_rules.json` to add/modify detection patterns (hot-reloaded every 2 minutes)
- **Export results** — Export analysis findings to CSV

## Prerequisites

1. **Java 8+** — `java` must be in your PATH (or configure path in Settings)
2. **apktool.jar** — Download from https://ibotpeaches.github.io/Apktool/
3. **uber-apk-signer.jar** — Download from https://github.com/patrickfav/uber-apk-signer/releases
4. **.NET 8.0 Runtime** (Windows) — https://dotnet.microsoft.com/download/dotnet/8.0

## Build & Run

```bash
# Clone / place files in a folder
cd ApexDroid

# Restore packages
dotnet restore

# Run in development
dotnet run

# Build release EXE
dotnet publish -c Release -r win-x64 --self-contained false -o ./publish

# Build self-contained (no .NET required on target)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish
```

The output `.exe` will be in `./publish/ApexDroid.exe`.

## First-Time Setup

1. Open ApexDroid
2. Go to **Settings**
3. Set paths for `apktool.jar` and `uber-apk-signer.jar`
4. Click **Detect** to verify Java
5. Save settings

## Customizing Analysis Rules

Edit `analysis_rules.json` (in the same directory as the exe) to add custom patterns:

```json
{
  "Rules": [
    {
      "Id": "custom-001",
      "Category": "Custom",
      "Title": "My Custom Rule",
      "Description": "Describe what this detects",
      "Pattern": "myRegexPattern",
      "Severity": "High",
      "Enabled": true
    }
  ]
}
```

Severity values: `Critical`, `High`, `Medium`, `Low`, `Info`

Rules are cached for 2 minutes — changes take effect automatically.

## Project Structure

```
ApexDroid/
├── Models/         AppSettings, AnalysisModels, AnalysisRules
├── Services/       ApktoolService, AnalysisService
├── Views/          MainWindow, DecompilePage, AnalyzePage, BuildPage, SignPage, SettingsPage
├── App.xaml        Global styles and theme
└── ApexDroid.csproj
```

## License

MIT — do whatever you want with it.
