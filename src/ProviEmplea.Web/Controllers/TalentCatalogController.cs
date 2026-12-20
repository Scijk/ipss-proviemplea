using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProviEmplea.Web.Contracts;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Authorize]
[Route("api/v1/catalogos")]
public sealed class TalentCatalogController(TalentQualificationsService qualificationsService) : ControllerBase
{
    [HttpGet("competencias")]
    public async Task<IActionResult> GetCompetencies(CancellationToken cancellationToken)
    {
        var records = await qualificationsService.GetCompetencyCatalogAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<TalentCompetencyResponse>>(
            true,
            "Catálogo de competencias obtenido.",
            records));
    }

    [HttpGet("idiomas")]
    public async Task<IActionResult> GetLanguages(CancellationToken cancellationToken)
    {
        var records = await qualificationsService.GetLanguageCatalogAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<TalentLanguageResponse>>(
            true,
            "Catálogo de idiomas obtenido.",
            records));
    }
}
