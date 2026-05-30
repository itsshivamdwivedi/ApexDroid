using ApexDroid.Models;
using System.Diagnostics;

namespace ApexDroid.Services;

public class ApktoolService
{
    private readonly AppSettings _settings;

    public ApktoolService(AppSettings settings) => _settings = settings;

    public async Task DecompileAsync(
        string apkPath,
        string outputDir,
        bool noSrc,
        bool noRes,
        bool force,
        Action<string> onOutput,
        CancellationToken ct = default)
    {
        var args = BuildDecompileArgs(apkPath, outputDir, noSrc, noRes, force);
        await RunJavaJarAsync(_settings.ApktoolPath, args, onOutput, ct);
    }

    public async Task RecompileAsync(
        string projectDir,
        string outputApk,
        bool debuggable,
        Action<string> onOutput,
        CancellationToken ct = default)
    {
        var args = $"b \"{projectDir}\" -o \"{outputApk}\"";
        if (debuggable) args += " --debug";
        await RunJavaJarAsync(_settings.ApktoolPath, args, onOutput, ct);
    }

    public async Task SignApkAsync(
        string apkPath,
        string keystorePath,
        string keystorePass,
        string keyAlias,
        string keyPass,
        Action<string> onOutput,
        CancellationToken ct = default)
    {
        var args = $"-jar \"{_settings.UberSignerPath}\" --apks \"{apkPath}\" --ks \"{keystorePath}\" --ksPass \"{keystorePass}\" --ksAlias \"{keyAlias}\" --ksKeyPass \"{keyPass}\"";
        await RunProcessAsync(_settings.JavaPath, args, onOutput, ct);
    }

    private string BuildDecompileArgs(string apk, string output, bool noSrc, bool noRes, bool force)
    {
        var args = $"d \"{apk}\" -o \"{output}\"";
        if (noSrc) args += " -s";
        if (noRes) args += " -r";
        if (force) args += " -f";
        return args;
    }

    private async Task RunJavaJarAsync(string jarPath, string args, Action<string> onOutput, CancellationToken ct)
    {
        var fullArgs = $"-jar \"{jarPath}\" {args}";
        if (_settings.VerboseOutput) fullArgs += " -v";
        await RunProcessAsync(_settings.JavaPath, fullArgs, onOutput, ct);
    }

    private async Task RunProcessAsync(string executable, string args, Action<string> onOutput, CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName = executable,
            Arguments = args,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
        process.OutputDataReceived += (_, e) => { if (e.Data != null) onOutput(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data != null) onOutput($"[ERR] {e.Data}"); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync(ct);

        if (process.ExitCode != 0)
            onOutput($"\n[ApexDroid] Process exited with code {process.ExitCode}");
        else
            onOutput("\n[ApexDroid] ✓ Operation completed successfully.");
    }

    public (bool ok, string message) Validate()
    {
        if (string.IsNullOrWhiteSpace(_settings.ApktoolPath))
            return (false, "apktool.jar path is not set. Go to Settings.");
        if (!File.Exists(_settings.ApktoolPath))
            return (false, $"apktool.jar not found at: {_settings.ApktoolPath}");
        return (true, string.Empty);
    }

    public (bool ok, string message) ValidateSigner()
    {
        if (string.IsNullOrWhiteSpace(_settings.UberSignerPath))
            return (false, "uber-apk-signer.jar path is not set. Go to Settings.");
        if (!File.Exists(_settings.UberSignerPath))
            return (false, $"uber-apk-signer.jar not found at: {_settings.UberSignerPath}");
        return (true, string.Empty);
    }
}
