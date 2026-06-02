using DirectoryWatcher.Api.Models;

namespace DirectoryWatcher.Api.Services;

public interface IDirectoryAnalyzerService
{
    AnalysisResult Analyze(string directoryPath);
}