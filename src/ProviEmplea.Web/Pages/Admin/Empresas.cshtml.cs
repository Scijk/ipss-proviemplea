using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Company;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin")]
public sealed class EmpresasModel(CompanyService companyService) : PageModel
{
    public IReadOnlyList<CompanyReviewResponse> Companies { get; private set; } = [];

    [TempData]
    public string? Notice { get; set; }

    [TempData]
    public string? Error { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Companies = await companyService.GetPendingReviewsAsync(cancellationToken);

    public Task<IActionResult> OnPostValidateAsync(Guid companyId, CancellationToken cancellationToken) =>
        ReviewAsync(companyId, "validar", null, null, cancellationToken);

    public Task<IActionResult> OnPostRejectAsync(
        Guid companyId, string reason, string comment, CancellationToken cancellationToken) =>
        ReviewAsync(companyId, "rechazar", reason, comment, cancellationToken);

    public Task<IActionResult> OnPostContactAsync(
        Guid companyId, string reason, string comment, CancellationToken cancellationToken) =>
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
        }
        else
        {
            Notice = result.Status == "Requiere contacto" && action == "rechazar"
                ? "El segundo rechazo dejó la empresa en estado Requiere contacto."
                : $"La empresa quedó en estado {result.Status}.";
        }
        return RedirectToPage();
    }
}
