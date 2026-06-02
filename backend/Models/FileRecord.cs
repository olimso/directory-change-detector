namespace DirectoryWatcher.Api.Models;

public class FileRecord
{
    public string RelativePath { get; set; } = "";
    public string ContentHash { get; set; } = "";
    public int Version { get; set; } = 1;
}