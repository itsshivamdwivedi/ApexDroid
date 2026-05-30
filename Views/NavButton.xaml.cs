using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ApexDroid.Views;

public partial class NavButton : UserControl
{
    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(NavButton),
            new PropertyMetadata(false, OnIsActiveChanged));

    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public string Icon { get => IconText.Text; set => IconText.Text = value; }
    public string Label { get => LabelText.Text; set => LabelText.Text = value; }

    public event RoutedEventHandler? Click;

    public NavButton()
    {
        InitializeComponent();
        UpdateVisual();
    }

    private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((NavButton)d).UpdateVisual();

    private void UpdateVisual()
    {
        var cyan = (SolidColorBrush)Application.Current.Resources["AccentCyanBrush"];
        var textPrimary = (SolidColorBrush)Application.Current.Resources["TextPrimaryBrush"];
        var textSecondary = (SolidColorBrush)Application.Current.Resources["TextSecondaryBrush"];

        if (IsActive)
        {
            RootBorder.Background = new SolidColorBrush(Color.FromRgb(10, 20, 35));
            ActiveBar.BorderThickness = new Thickness(3, 0, 0, 0);
            LabelText.Foreground = cyan;
            IconText.Foreground = cyan;
        }
        else
        {
            RootBorder.Background = Brushes.Transparent;
            ActiveBar.BorderThickness = new Thickness(0);
            LabelText.Foreground = textSecondary;
            IconText.Foreground = textSecondary;
        }
    }

    private void Root_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        => Click?.Invoke(this, new RoutedEventArgs());

    private void Root_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!IsActive)
            RootBorder.Background = new SolidColorBrush(Color.FromRgb(12, 18, 28));
    }

    private void Root_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!IsActive)
            RootBorder.Background = Brushes.Transparent;
    }
}
