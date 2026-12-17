using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin,asesor")]
public sealed class DetalleEmpresaModel(CompanyService companyService) : PageModel
{
    public CompanyReviewDetails? Details { get; private set; }

    [TempData]
    public string? Error { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid companyId, CancellationToken cancellationToken)
    {
        Details = await companyService.GetPendingReviewDetailsAsync(companyId, cancellationToken);
        return Details is null ? NotFound() : Page();
    }

    public Task<IActionResult> OnPostValidateAsync(
        Guid companyId,
        bool siiNameMatches,
        bool activityIsCurrent,
        bool activityMatchesIndustry,
        bool hasStampedDocuments,
        bool noSiiObservations,
        CancellationToken cancellationToken)
    {
        if (!siiNameMatches ||
            !activityIsCurrent ||
            !activityMatchesIndustry ||
            !hasStampedDocuments ||
            !noSiiObservations)
        {
            Error = "Confirma las cinco verificaciones del SII antes de aprobar la empresa.";
            return Task.FromResult<IActionResult>(RedirectToPage(new { companyId }));
        }

        return ReviewAsync(companyId, "validar", null, null, cancellationToken);
    }

    public Task<IActionResult> OnPostRejectAsync(
        Guid companyId,
        string reason,
        string comment,
        CancellationToken cancellationToken) =>
        ReviewAsync(companyId, "rechazar", reason, comment, cancellationToken);

    public Task<IActionResult> OnPostContactAsync(
        Guid companyId,
        string reason,
        string comment,
        CancellationToken cancellationToken) =>
        ReviewAsync(companyId, "contacto", reason, comment, cancellationToken);

    private async Task<IActionResult> ReviewAsync(
        Guid companyId,
        string action,
        string? reason,
        string? comment,
        CancellationToken cancellationToken)
    {
        var result = await companyService.ReviewCompanyAsync(
            companyId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            action,
            reason,
            comment,
            cancellationToken);
        if (!result.Updated)
        {
            Error = result.Error;
            return RedirectToPage(new { companyId });
        }

        TempData["Notice"] = result.Status == "Requiere contacto" && action == "rechazar"
            ? "El segundo rechazo dejó la empresa en estado Requiere contacto."
            : $"La empresa quedó en estado {result.Status}.";
        return RedirectToPage("/Admin/Bandeja", new { tipo = "empresas" });
    }
}
