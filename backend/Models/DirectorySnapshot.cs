namespace DirectoryWatcher.Api.Models;

public class DirectorySnapshot
{
    public string DirectoryPath { get; set; } = "";
    public DateTime CapturedAt { get; set; }
    public Dictionary<string, FileRecord> Files { get; set; } = new();
    public List<string> Directories { get; set; } = new();
}