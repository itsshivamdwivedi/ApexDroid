using ApexDroid.Models;
using ApexDroid.Services;
using Microsoft.Win32;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace ApexDroid.Views;

public partial class BuildPage : UserControl
{
    private CancellationTokenSource? _cts;
    private readonly StringBuilder _buf = new();

    public BuildPage() => InitializeComponent();

    private void Append(string line) => Dispatcher.Invoke(() =>
    {
        _buf.AppendLine(line);
        ConsoleOutput.Text = _buf.ToString();
        ConsoleScroll.ScrollToEnd();
    });

    private void BrowseProject_Click(object sender, RoutedEventArgs e)
    {
        using var dlg = new System.Windows.Forms.FolderBrowserDialog { Description = "Select Decompiled Project" };
        if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            ProjectDirBox.Text = dlg.SelectedPath;
            if (string.IsNullOrWhiteSpace(OutputApkBox.Text))
                OutputApkBox.Text = Path.Combine(dlg.SelectedPath, "..", Path.GetFileName(dlg.SelectedPath) + "_rebuilt.apk");
        }
    }

    private void BrowseOutput_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "APK Files (*.apk)|*.apk", FileName = "rebuilt.apk" };
        if (dlg.ShowDialog() == true) OutputApkBox.Text = dlg.FileName;
    }

    private async void Build_Click(object sender, RoutedEventArgs e)
    {
        var settings = AppSettings.Load();
        var svc = new ApktoolService(settings);
        var (ok, msg) = svc.Validate();
        if (!ok) { Append($"[ERROR] {msg}"); return; }
        if (!Directory.Exists(ProjectDirBox.Text)) { Append("[ERROR] Invalid project directory."); return; }
        if (string.IsNullOrWhiteSpace(OutputApkBox.Text)) { Append("[ERROR] Specify an output APK path."); return; }

        _cts = new CancellationTokenSource();
        BuildBtn.IsEnabled = false;
        StopBtn.Visibility = Visibility.Visible;
        Append($"[ApexDroid] Building: {ProjectDirBox.Text}");
        Append(new string('─', 60));

        try
        {
            await svc.RecompileAsync(ProjectDirBox.Text, OutputApkBox.Text, DebuggableChk.IsChecked == true, Append, _cts.Token);
        }
        catch (OperationCanceledException) { Append("[ApexDroid] Cancelled."); }
        catch (Exception ex) { Append($"[ERROR] {ex.Message}"); }
        finally
        {
            BuildBtn.IsEnabled = true;
            StopBtn.Visibility = Visibility.Collapsed;
        }
    }

    private void Stop_Click(object sender, RoutedEventArgs e) => _cts?.Cancel();
    private void ClearConsole_Click(object sender, RoutedEventArgs e) { _buf.Clear(); ConsoleOutput.Text = string.Empty; }
}
