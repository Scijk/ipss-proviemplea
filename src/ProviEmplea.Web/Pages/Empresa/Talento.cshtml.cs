using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Selection;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Empresa;

[Authorize(Roles = "empresa")]
public sealed class TalentoModel(
    CompanyService companyService,
    RecruitmentService recruitmentService) : PageModel
{
    public BlindTalentResponse? Profile { get; private set; }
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

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await companyService.IsValidatedCompanyUserAsync(CurrentUserId, cancellationToken))
        {
            return Forbid();
        }

        Profile = await recruitmentService.GetBlindProfileAsync(CurrentUserId, id, cancellationToken);
        return Profile is null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostRequestAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await companyService.IsValidatedCompanyUserAsync(CurrentUserId, cancellationToken))
        {
            return Forbid();
        }

        var result = await recruitmentService.CreateRequestAsync(CurrentUserId, id, cancellationToken);
        if (result.Error is not null)
        {
            Error = result.Error;
        }
        else
        {
            Notice = "La solicitud se envió a revisión de OMIL.";
        }

        return RedirectToPage(new { id });
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
