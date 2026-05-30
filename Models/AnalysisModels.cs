namespace ApexDroid.Models;

public enum IssueSeverity { Critical, High, Medium, Low, Info }

public class AnalysisIssue
{
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public int LineNumber { get; set; }
    public string MatchedText { get; set; } = string.Empty;
    public IssueSeverity Severity { get; set; }

    public string SeverityLabel => Severity.ToString();
    public string SeverityColor => Severity switch
    {
        IssueSeverity.Critical => "#FF4757",
        IssueSeverity.High => "#FF6B35",
        IssueSeverity.Medium => "#FFD700",
        IssueSeverity.Low => "#00D4FF",
        _ => "#7A8BA0"
    };
}

public class AnalysisResult
{
    public List<AnalysisIssue> Issues { get; set; } = new();
    public int FilesScanned { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public int CriticalCount => Issues.Count(i => i.Severity == IssueSeverity.Critical);
    public int HighCount => Issues.Count(i => i.Severity == IssueSeverity.High);
    public int MediumCount => Issues.Count(i => i.Severity == IssueSeverity.Medium);
    public int LowCount => Issues.Count(i => i.Severity <= IssueSeverity.Low);
}
