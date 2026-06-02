using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DirectoryWatcher.Api.Models;

namespace DirectoryWatcher.Api.Services;

public class SnapshotService(IWebHostEnvironment env) : ISnapshotService
{
    private readonly string _snapshotsDir = Directory.CreateDirectory(
        Path.Combine(env.ContentRootPath, "snapshots")).FullName;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public DirectorySnapshot? Load(string directoryPath)
    {
        var filePath = GetSnapshotFilePath(directoryPath);
        if (!File.Exists(filePath)) return null;

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<DirectorySnapshot>(json, JsonOptions);
    }

    public void Save(DirectorySnapshot snapshot)
    {
        var filePath = GetSnapshotFilePath(snapshot.DirectoryPath);
        var json = JsonSerializer.Serialize(snapshot, JsonOptions);
        File.WriteAllText(filePath, json);
    }

    private string GetSnapshotFilePath(string directoryPath)
    {
        var normalized = Path.GetFullPath(directoryPath).ToLowerInvariant();
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        var key = Convert.ToHexString(hashBytes)[..16];
        return Path.Combine(_snapshotsDir, $"{key}.json");
    }
}
