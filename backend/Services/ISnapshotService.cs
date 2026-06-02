using DirectoryWatcher.Api.Models;

namespace DirectoryWatcher.Api.Services;

public interface ISnapshotService
{
    DirectorySnapshot? Load(string directoryPath);
    void Save(DirectorySnapshot snapshot);
}
