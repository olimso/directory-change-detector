namespace DirectoryWatcher.Api.Models;

public class AnalysisResult
{
    public bool IsFirstRun { get; set; }
    public string DirectoryPath { get; set; } = "";
    public DateTime AnalyzedAt { get; set; }
    public List<FileRecord> Added { get; set; } = new();
    public List<FileRecord> Modified { get; set; } = new();
    public List<string> Deleted { get; set; } = new();
    public int TotalTrackedFiles { get; set; }
}