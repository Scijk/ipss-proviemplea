using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Selection;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Empresa;

[Authorize(Roles = "empresa")]
public sealed class VitrinaModel(
    CompanyService companyService,
    RecruitmentService recruitmentService,
    TalentQualificationsService qualificationsService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? EducationLevel { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CompetencyId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? LanguageId { get; set; }

    public IReadOnlyList<BlindTalentResponse> Profiles { get; private set; } = [];
    public IReadOnlyList<TalentCompetencyResponse> Competencies { get; private set; } = [];
    public IReadOnlyList<TalentLanguageResponse> Languages { get; private set; } = [];
    public IReadOnlyList<string> EducationLevels => TalentQualificationsService.EducationLevels;
    public string FormatSchedule(string? value) =>
        value is not null && TalentQualificationsService.WorkSchedules.TryGetValue(value, out var label)
            ? label
            : "No especificada";
    public string FormatModality(string? value) =>
        value is not null && TalentQualificationsService.WorkModalities.TryGetValue(value, out var label)
            ? label
            : "No especificada";

    [TempData]
    public string? Notice { get; set; }

    [TempData]
    public string? Error { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (!await companyService.IsValidatedCompanyUserAsync(
                CurrentUserId, cancellationToken))
        {
            return Forbid();
        }

        await LoadAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostRequestAsync(Guid talentProfileId, CancellationToken cancellationToken)
    {
        if (!await companyService.IsValidatedCompanyUserAsync(CurrentUserId, cancellationToken))
        {
            return Forbid();
        }

        var result = await recruitmentService.CreateRequestAsync(CurrentUserId, talentProfileId, cancellationToken);
        if (result.Error is not null)
        {
            Error = result.Error;
        }
        else
        {
            Notice = "La solicitud se envió a revisión de OMIL.";
        }

        return RedirectToPage("/Empresa/Talento", new { id = talentProfileId });
    }

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        Competencies = await qualificationsService.GetCompetencyCatalogAsync(cancellationToken);
        Languages = await qualificationsService.GetLanguageCatalogAsync(cancellationToken);
        Profiles = await recruitmentService.GetBlindProfilesAsync(
            CurrentUserId,
            Search,
            EducationLevel,
            CompetencyId,
            LanguageId,
            cancellationToken);
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
