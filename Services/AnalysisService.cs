using ApexDroid.Models;
using System.Text.RegularExpressions;

namespace ApexDroid.Services;

public class AnalysisService
{
    private List<AnalysisRule> _rules = new();
    private DateTime _rulesLastLoaded = DateTime.MinValue;
    private const int CacheMinutes = 2;

    private void EnsureRulesLoaded()
    {
        if ((DateTime.Now - _rulesLastLoaded).TotalMinutes > CacheMinutes)
        {
            var config = AnalysisRulesConfig.Load();
            _rules = config.Rules.Where(r => r.Enabled).ToList();
            _rulesLastLoaded = DateTime.Now;
        }
    }

    public async Task<AnalysisResult> AnalyzeDirectoryAsync(
        string directory,
        IProgress<(int current, int total, string file)>? progress = null,
        CancellationToken ct = default)
    {
        EnsureRulesLoaded();
        var result = new AnalysisResult();
        var sw = System.Diagnostics.Stopwatch.StartNew();

        var files = GetAnalyzableFiles(directory).ToList();
        result.FilesScanned = files.Count;

        for (int i = 0; i < files.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            var file = files[i];
            progress?.Report((i + 1, files.Count, Path.GetFileName(file)));

            try
            {
                var issues = await AnalyzeFileAsync(file, directory);
                result.Issues.AddRange(issues);
            }
            catch { /* skip unreadable files */ }
        }

        sw.Stop();
        result.Duration = sw.Elapsed;
        result.Issues = result.Issues
            .OrderByDescending(i => i.Severity)
            .ThenBy(i => i.Category)
            .ToList();

        return result;
    }

    private async Task<List<AnalysisIssue>> AnalyzeFileAsync(string filePath, string baseDir)
    {
        var issues = new List<AnalysisIssue>();
        var lines = await File.ReadAllLinesAsync(filePath);
        var relativePath = Path.GetRelativePath(baseDir, filePath);

        for (int lineNum = 0; lineNum < lines.Length; lineNum++)
        {
            var line = lines[lineNum];
            foreach (var rule in _rules)
            {
                if (Regex.IsMatch(line, rule.Pattern, RegexOptions.IgnoreCase))
                {
                    issues.Add(new AnalysisIssue
                    {
                        Category = rule.Category,
                        Title = rule.Title,
                        Description = rule.Description,
                        FilePath = relativePath,
                        LineNumber = lineNum + 1,
                        MatchedText = line.Trim(),
                        Severity = rule.ParsedSeverity
                    });
                }
            }
        }
        return issues;
    }

    private IEnumerable<string> GetAnalyzableFiles(string directory)
    {
        var extensions = new[] { ".smali", ".xml", ".java", ".kt", ".json", ".properties" };
        return Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
            .Where(f => extensions.Contains(Path.GetExtension(f).ToLowerInvariant()));
    }

    public void InvalidateCache() => _rulesLastLoaded = DateTime.MinValue;
}
