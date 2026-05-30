using ApexDroid.Models;
using ApexDroid.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ApexDroid.Views;

public partial class AnalyzePage : UserControl
{
    private CancellationTokenSource? _cts;
    private AnalysisResult? _lastResult;
    private readonly AnalysisService _svc = new();

    public AnalyzePage() => InitializeComponent();

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        using var dlg = new System.Windows.Forms.FolderBrowserDialog { Description = "Select Decompiled Project Folder" };
        if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            ProjectDirBox.Text = dlg.SelectedPath;
    }

    private async void Analyze_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ProjectDirBox.Text) || !Directory.Exists(ProjectDirBox.Text))
        {
            MessageBox.Show("Please select a valid project directory.", "ApexDroid", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _cts = new CancellationTokenSource();
        AnalyzeBtn.IsEnabled = false;
        StopBtn.Visibility = Visibility.Visible;
        IssuesList.ItemsSource = null;
        ResetBadges();

        var progress = new Progress<(int current, int total, string file)>(p =>
        {
            Dispatcher.Invoke(() =>
            {
                ProgressBar.Value = (double)p.current / p.total * 100;
                ProgressLabel.Text = $"Scanning [{p.current}/{p.total}]: {p.file}";
            });
        });

        try
        {
            _lastResult = await _svc.AnalyzeDirectoryAsync(ProjectDirBox.Text, progress, _cts.Token);
            ShowResults(_lastResult);
        }
        catch (OperationCanceledException)
        {
            ProgressLabel.Text = "Analysis cancelled.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Analysis error: {ex.Message}", "ApexDroid", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            AnalyzeBtn.IsEnabled = true;
            StopBtn.Visibility = Visibility.Collapsed;
        }
    }

    private void ShowResults(AnalysisResult result)
    {
        IssuesList.ItemsSource = result.Issues;
        CritCount.Text = $"{result.CriticalCount} Critical";
        HighCount.Text = $"{result.HighCount} High";
        MedCount.Text = $"{result.MediumCount} Medium";
        LowCount.Text = $"{result.LowCount} Low/Info";
        ProgressLabel.Text = $"Done — {result.Issues.Count} issues found in {result.FilesScanned} files ({result.Duration.TotalSeconds:F1}s)";
        ProgressBar.Value = 100;
    }

    private void ResetBadges()
    {
        CritCount.Text = "0 Critical"; HighCount.Text = "0 High";
        MedCount.Text = "0 Medium"; LowCount.Text = "0 Low";
        ProgressBar.Value = 0;
    }

    private void IssuesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IssuesList.SelectedItem is not AnalysisIssue issue) return;
        DetailTitle.Text = issue.Title;
        DetailCategory.Text = $"Category: {issue.Category}";
        DetailSeverity.Text = issue.SeverityLabel;
        DetailSeverity.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(issue.SeverityColor));
        DetailSeverityBadge.Background = new SolidColorBrush(Color.FromArgb(30,
            ((Color)ColorConverter.ConvertFromString(issue.SeverityColor)).R,
            ((Color)ColorConverter.ConvertFromString(issue.SeverityColor)).G,
            ((Color)ColorConverter.ConvertFromString(issue.SeverityColor)).B));
        DetailSeverityBadge.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(issue.SeverityColor));
        DetailSeverityBadge.BorderThickness = new Thickness(1);
        DetailDesc.Text = issue.Description;
        DetailFile.Text = issue.FilePath;
        DetailLine.Text = $"Line {issue.LineNumber}";
        DetailMatch.Text = issue.MatchedText;
    }

    private void Stop_Click(object sender, RoutedEventArgs e) => _cts?.Cancel();

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_lastResult == null) { MessageBox.Show("No results to export.", "ApexDroid"); return; }
        var dlg = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt",
            FileName = $"ApexDroid_Analysis_{DateTime.Now:yyyyMMdd_HHmm}"
        };
        if (dlg.ShowDialog() != true) return;

        var sb = new StringBuilder();
        sb.AppendLine("Severity,Category,Title,File,Line,Description,MatchedText");
        foreach (var issue in _lastResult.Issues)
            sb.AppendLine($"{issue.Severity},{issue.Category},{issue.Title},{issue.FilePath},{issue.LineNumber},\"{issue.Description}\",\"{issue.MatchedText.Replace("\"", "'")}\"");
        File.WriteAllText(dlg.FileName, sb.ToString());
        MessageBox.Show($"Exported {_lastResult.Issues.Count} issues.", "ApexDroid — Export");
    }

    private void Page_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var paths = (string[])e.Data.GetData(DataFormats.FileDrop);
            var dir = paths.FirstOrDefault(Directory.Exists);
            if (dir != null) ProjectDirBox.Text = dir;
        }
    }

    private void Page_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }
}
