using CodeLensAI.Api.DTOs;
using CodeLensAI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeLensAI.Api.Controllers;

[ApiController]
[Route("api/languages")]
public sealed class LanguagesController : ControllerBase
{
    private readonly ILanguageService _languageService;

    public LanguagesController(ILanguageService languageService)
    {
        _languageService = languageService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LanguageDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LanguageDto>>> GetLanguages(CancellationToken cancellationToken)
    {
        var languages = await _languageService.GetLanguagesAsync(cancellationToken);
        var dtos = languages.Select(l => new LanguageDto(
            l.Key,
            l.DisplayName,
            l.FileExtension,
            l.IsEnabled,
            l.Phase,
            l.Description,
            l.SampleCode)).ToList();

        return Ok(dtos);
    }
}
