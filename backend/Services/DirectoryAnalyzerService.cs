using System.Security.Cryptography;
using DirectoryWatcher.Api.Models;

namespace DirectoryWatcher.Api.Services;

public class DirectoryAnalyzerService(ISnapshotService snapshotService) : IDirectoryAnalyzerService
{
    public AnalysisResult Analyze(string directoryPath)
    {
        var normalizedPath = Path.GetFullPath(directoryPath);

        var currentFiles = new Dictionary<string, FileRecord>();
        var currentDirs = new HashSet<string>();
        var enumOptions = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };

        foreach (var dirPath in Directory.EnumerateDirectories(normalizedPath, "*", enumOptions))
        {
            var relativeDirPath = Path.GetRelativePath(normalizedPath, dirPath);
            currentDirs.Add(relativeDirPath);
        }

        foreach (var filePath in Directory.EnumerateFiles(normalizedPath, "*", enumOptions))
        {
            var info = new FileInfo(filePath);
            if ((info.Attributes & FileAttributes.System) != 0 || info.LinkTarget != null) // Skip system files and symbolic links
                continue;

            string hash;
            try { hash = ComputeHash(filePath); }
            catch (IOException) { continue; }

            var relativePath = Path.GetRelativePath(normalizedPath, filePath);
            currentFiles[relativePath] = new FileRecord
            {
                RelativePath = relativePath,
                ContentHash = hash,
                Version = 1
            };
        }

        var previous = snapshotService.Load(normalizedPath);
        var result = new AnalysisResult
        {
            DirectoryPath = normalizedPath,
            AnalyzedAt = DateTime.UtcNow
        };

        if (previous == null)
        {
            result.IsFirstRun = true;
            result.TotalTrackedFiles = currentFiles.Count;
            snapshotService.Save(new DirectorySnapshot
            {
                DirectoryPath = normalizedPath,
                CapturedAt = DateTime.UtcNow,
                Files = currentFiles,
                Directories = [.. currentDirs]
            });
            return result;
        }

        var updatedFiles = new Dictionary<string, FileRecord>();

        foreach (var (relativePath, current) in currentFiles)
        {
            if (!previous.Files.TryGetValue(relativePath, out var prev))
            {
                result.Added.Add(current);
                updatedFiles[relativePath] = current;
            }
            else if (current.ContentHash != prev.ContentHash)
            {
                var modified = new FileRecord
                {
                    RelativePath = relativePath,
                    ContentHash = current.ContentHash,
                    Version = prev.Version + 1
                };
                result.Modified.Add(modified);
                updatedFiles[relativePath] = modified;
            }
            else
            {
                updatedFiles[relativePath] = prev;
            }
        }

        foreach (var relativePath in previous.Files.Keys)
        {
            if (!currentFiles.ContainsKey(relativePath))
                result.Deleted.Add(relativePath);
        }

        var deletedDirs = previous.Directories.Where(d => !currentDirs.Contains(d)).ToHashSet();
        foreach (var prevDir in deletedDirs)
        {
            // Report only the top of a deleted subtree: skip if the parent is also deleted.
            var parent = Path.GetDirectoryName(prevDir);
            if (string.IsNullOrEmpty(parent) || !deletedDirs.Contains(parent))
                result.Deleted.Add(prevDir);
        }

        result.TotalTrackedFiles = updatedFiles.Count;
        snapshotService.Save(new DirectorySnapshot
        {
            DirectoryPath = normalizedPath,
            CapturedAt = DateTime.UtcNow,
            Files = updatedFiles,
            Directories = [.. currentDirs]
        });

        return result;
    }

    private static string ComputeHash(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
}
