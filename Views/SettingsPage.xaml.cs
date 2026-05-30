using ApexDroid.Models;
using Microsoft.Win32;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ApexDroid.Views;

public partial class SettingsPage : UserControl
{
    public SettingsPage() => InitializeComponent();

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        var s = AppSettings.Load();
        ApktoolBox.Text = s.ApktoolPath;
        UberSignerBox.Text = s.UberSignerPath;
        JavaPathBox.Text = s.JavaPath;
        WorkspaceDirBox.Text = s.WorkspaceDirectory;
        VerboseChk.IsChecked = s.VerboseOutput;
        FrameworkChk.IsChecked = s.FrameworkInstall;
    }

    private void BrowseApktool_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "JAR Files (*.jar)|*.jar", Title = "Select apktool.jar" };
        if (dlg.ShowDialog() == true) ApktoolBox.Text = dlg.FileName;
    }

    private void BrowseUberSigner_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "JAR Files (*.jar)|*.jar", Title = "Select uber-apk-signer.jar" };
        if (dlg.ShowDialog() == true) UberSignerBox.Text = dlg.FileName;
    }

    private async void DetectJava_Click(object sender, RoutedEventArgs e)
    {
        JavaStatusLabel.Text = "Detecting Java...";
        JavaStatusLabel.Foreground = (SolidColorBrush)Application.Current.Resources["TextSecondaryBrush"];

        try
        {
            var psi = new ProcessStartInfo("java", "-version")
            {
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var p = Process.Start(psi);
            var ver = await p!.StandardError.ReadToEndAsync();
            await p.WaitForExitAsync();
            JavaStatusLabel.Text = $"✓ Found: {ver.Split('\n')[0].Trim()}";
            JavaStatusLabel.Foreground = (SolidColorBrush)Application.Current.Resources["AccentGreenBrush"];
            JavaPathBox.Text = "java";
        }
        catch
        {
            JavaStatusLabel.Text = "✗ Java not found in PATH. Provide full path.";
            JavaStatusLabel.Foreground = (SolidColorBrush)Application.Current.Resources["AccentRedBrush"];
        }
    }

    private void BrowseWorkspace_Click(object sender, RoutedEventArgs e)
    {
        using var dlg = new System.Windows.Forms.FolderBrowserDialog { Description = "Select Workspace Directory" };
        if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            WorkspaceDirBox.Text = dlg.SelectedPath;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var s = new AppSettings
        {
            ApktoolPath = ApktoolBox.Text.Trim(),
            UberSignerPath = UberSignerBox.Text.Trim(),
            JavaPath = string.IsNullOrWhiteSpace(JavaPathBox.Text) ? "java" : JavaPathBox.Text.Trim(),
            WorkspaceDirectory = WorkspaceDirBox.Text.Trim(),
            VerboseOutput = VerboseChk.IsChecked == true,
            FrameworkInstall = FrameworkChk.IsChecked == true
        };
        s.Save();
        SaveStatus.Text = "✓ Settings saved successfully.";
        SaveStatus.Foreground = (SolidColorBrush)Application.Current.Resources["AccentGreenBrush"];
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        ApktoolBox.Text = string.Empty;
        UberSignerBox.Text = string.Empty;
        JavaPathBox.Text = "java";
        WorkspaceDirBox.Text = string.Empty;
        VerboseChk.IsChecked = false;
        FrameworkChk.IsChecked = false;
        SaveStatus.Text = "Defaults restored. Click Save to apply.";
        SaveStatus.Foreground = (SolidColorBrush)Application.Current.Resources["TextSecondaryBrush"];
    }
}
