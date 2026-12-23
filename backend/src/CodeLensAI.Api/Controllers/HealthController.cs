using CodeLensAI.Analyzers.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CodeLensAI.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    private readonly IAnalyzerRegistry _analyzerRegistry;

    public HealthController(IAnalyzerRegistry analyzerRegistry)
    {
        _analyzerRegistry = analyzerRegistry;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "CodeLens-AI API",
            activeLanguages = _analyzerRegistry.GetSupportedLanguageKeys(),
            timestampUtc = DateTime.UtcNow
        });
    }
}
