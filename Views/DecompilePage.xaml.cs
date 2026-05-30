using ApexDroid.Models;
using ApexDroid.Services;
using Microsoft.Win32;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace ApexDroid.Views;

public partial class DecompilePage : UserControl
{
    private CancellationTokenSource? _cts;
    private readonly StringBuilder _consoleBuffer = new();

    public DecompilePage() => InitializeComponent();

    private void AppendConsole(string line)
    {
        Dispatcher.Invoke(() =>
        {
            _consoleBuffer.AppendLine(line);
            ConsoleOutput.Text = _consoleBuffer.ToString();
            ConsoleScroll.ScrollToEnd();
        });
    }

    private void BrowseApk_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "APK Files (*.apk)|*.apk|All Files (*.*)|*.*", Title = "Select APK File" };
        if (dlg.ShowDialog() == true)
        {
            ApkPathBox.Text = dlg.FileName;
            ApkNameLabel.Text = Path.GetFileName(dlg.FileName);
            if (string.IsNullOrWhiteSpace(OutputDirBox.Text))
                OutputDirBox.Text = Path.Combine(Path.GetDirectoryName(dlg.FileName)!, Path.GetFileNameWithoutExtension(dlg.FileName));
        }
    }

    private void BrowseOutput_Click(object sender, RoutedEventArgs e)
    {
        using var dlg = new System.Windows.Forms.FolderBrowserDialog { Description = "Select Output Directory" };
        if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            OutputDirBox.Text = dlg.SelectedPath;
    }

    private async void Decompile_Click(object sender, RoutedEventArgs e)
    {
        var settings = AppSettings.Load();
        var svc = new ApktoolService(settings);
        var (ok, msg) = svc.Validate();
        if (!ok) { AppendConsole($"[ERROR] {msg}"); return; }

        if (string.IsNullOrWhiteSpace(ApkPathBox.Text) || !File.Exists(ApkPathBox.Text))
        { AppendConsole("[ERROR] Please select a valid APK file."); return; }

        if (string.IsNullOrWhiteSpace(OutputDirBox.Text))
        { AppendConsole("[ERROR] Please specify an output directory."); return; }

        _cts = new CancellationTokenSource();
        DecompileBtn.Visibility = Visibility.Collapsed;
        StopBtn.Visibility = Visibility.Visible;

        AppendConsole($"[ApexDroid] Starting decompilation of: {Path.GetFileName(ApkPathBox.Text)}");
        AppendConsole($"[ApexDroid] Output: {OutputDirBox.Text}");
        AppendConsole(new string('─', 60));

        try
        {
            await svc.DecompileAsync(
                ApkPathBox.Text, OutputDirBox.Text,
                NoSourcesChk.IsChecked == true,
                NoResourcesChk.IsChecked == true,
                ForceChk.IsChecked == true,
                AppendConsole, _cts.Token);
        }
        catch (OperationCanceledException)
        {
            AppendConsole("[ApexDroid] Operation cancelled by user.");
        }
        catch (Exception ex)
        {
            AppendConsole($"[ERROR] {ex.Message}");
        }
        finally
        {
            DecompileBtn.Visibility = Visibility.Visible;
            StopBtn.Visibility = Visibility.Collapsed;
        }
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        _cts?.Cancel();
        AppendConsole("[ApexDroid] Cancellation requested...");
    }

    private void ClearConsole_Click(object sender, RoutedEventArgs e)
    {
        _consoleBuffer.Clear();
        ConsoleOutput.Text = string.Empty;
    }

    private void Page_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            var apk = files.FirstOrDefault(f => f.EndsWith(".apk", StringComparison.OrdinalIgnoreCase));
            if (apk != null)
            {
                ApkPathBox.Text = apk;
                ApkNameLabel.Text = Path.GetFileName(apk);
                if (string.IsNullOrWhiteSpace(OutputDirBox.Text))
                    OutputDirBox.Text = Path.Combine(Path.GetDirectoryName(apk)!, Path.GetFileNameWithoutExtension(apk));
                AppendConsole($"[ApexDroid] APK loaded: {Path.GetFileName(apk)}");
            }
        }
    }

    private void Page_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }
}
