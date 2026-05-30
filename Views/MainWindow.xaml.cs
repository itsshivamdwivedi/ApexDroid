using System.Windows;
using System.Windows.Input;

namespace ApexDroid.Views;

public partial class MainWindow : Window
{
    private readonly NavButton[] _navButtons;

    public MainWindow()
    {
        InitializeComponent();
        _navButtons = new[] { NavDecompile, NavAnalyze, NavBuild, NavSign, NavSettings };
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
            MaximizeBtn_Click(sender, e);
        else
            DragMove();
    }

    private void MinimizeBtn_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void MaximizeBtn_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void CloseBtn_Click(object sender, RoutedEventArgs e) => Close();

    public void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not NavButton btn) return;
        var tag = int.Parse(btn.Tag?.ToString() ?? "0");

        foreach (var nav in _navButtons) nav.IsActive = false;
        btn.IsActive = true;

        PageDecompile.Visibility = tag == 0 ? Visibility.Visible : Visibility.Collapsed;
        PageAnalyze.Visibility = tag == 1 ? Visibility.Visible : Visibility.Collapsed;
        PageBuild.Visibility = tag == 2 ? Visibility.Visible : Visibility.Collapsed;
        PageSign.Visibility = tag == 3 ? Visibility.Visible : Visibility.Collapsed;
        PageSettings.Visibility = tag == 4 ? Visibility.Visible : Visibility.Collapsed;
    }

    public void SetStatus(string message) =>
        Dispatcher.Invoke(() => StatusText.Text = message);
}
