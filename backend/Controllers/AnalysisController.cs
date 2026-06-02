using DirectoryWatcher.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DirectoryWatcher.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalysisController(IDirectoryAnalyzerService analyzer) : ControllerBase
{
    [HttpPost]
    public IActionResult Analyze([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DirectoryPath))
            return BadRequest("Directory path is required.");
        if (!Directory.Exists(request.DirectoryPath))
            return BadRequest($"Directory not found: {request.DirectoryPath}");

        var result = analyzer.Analyze(request.DirectoryPath);
        return Ok(result);
    }
}

public record AnalysisRequest(string DirectoryPath);
