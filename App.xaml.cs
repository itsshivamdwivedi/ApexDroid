using System.Windows;

namespace ApexDroid;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // Global exception handler
        DispatcherUnhandledException += (s, ex) =>
        {
            MessageBox.Show($"Unexpected error: {ex.Exception.Message}", "ApexDroid Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            ex.Handled = true;
        };
    }
}
