using ApexDroid.Models;
using ApexDroid.Services;
using Microsoft.Win32;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace ApexDroid.Views;

public partial class SignPage : UserControl
{
    private readonly StringBuilder _buf = new();

    public SignPage() => InitializeComponent();

    private void Append(string line) => Dispatcher.Invoke(() =>
    {
        _buf.AppendLine(line);
        ConsoleOutput.Text = _buf.ToString();
        ConsoleScroll.ScrollToEnd();
    });

    private void BrowseApk_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "APK Files (*.apk)|*.apk" };
        if (dlg.ShowDialog() == true) ApkPathBox.Text = dlg.FileName;
    }

    private void BrowseKeystore_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Keystore Files (*.jks;*.keystore)|*.jks;*.keystore|All Files|*.*" };
        if (dlg.ShowDialog() == true) KeystoreBox.Text = dlg.FileName;
    }

    private async void Sign_Click(object sender, RoutedEventArgs e)
    {
        var settings = AppSettings.Load();
        var svc = new ApktoolService(settings);
        var (ok, msg) = svc.ValidateSigner();
        if (!ok) { Append($"[ERROR] {msg}"); return; }
        if (!File.Exists(ApkPathBox.Text)) { Append("[ERROR] APK file not found."); return; }
        if (!File.Exists(KeystoreBox.Text)) { Append("[ERROR] Keystore file not found."); return; }
        if (string.IsNullOrWhiteSpace(KeyAliasBox.Text)) { Append("[ERROR] Key alias is required."); return; }

        SignBtn.IsEnabled = false;
        Append($"[ApexDroid] Signing: {Path.GetFileName(ApkPathBox.Text)}");
        Append(new string('─', 60));

        try
        {
            await svc.SignApkAsync(
                ApkPathBox.Text, KeystoreBox.Text,
                KeystorePassBox.Password, KeyAliasBox.Text, KeyPassBox.Password,
                Append);
        }
        catch (Exception ex) { Append($"[ERROR] {ex.Message}"); }
        finally { SignBtn.IsEnabled = true; }
    }
}
