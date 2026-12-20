using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Company;
using ProviEmplea.Web.Services;
using System.Security.Claims;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin,asesor")]
public sealed class BandejaModel(
    TalentProfileService talentProfileService,
    CompanyService companyService,
    ReviewCaseAssignmentService assignmentService) : PageModel
{
    public IReadOnlyList<PendingTalentReview> PendingTalents { get; private set; } = [];
    public IReadOnlyList<CompanyReviewResponse> PendingCompanies { get; private set; } = [];
    public string Type { get; private set; } = "talentos";
    public string QueueView { get; private set; } = "cola";
    public Guid CurrentUserId { get; private set; }
    public int MyCasesCount { get; private set; }
    public int TotalPendingCasesCount { get; private set; }

    [TempData]
    public string? Notice { get; set; }

    [TempData]
    public string? Error { get; set; }

    public async Task OnGetAsync(string? tipo, string? vista, CancellationToken cancellationToken)
    {
        CurrentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Type = string.Equals(tipo, "empresas", StringComparison.OrdinalIgnoreCase)
            ? "empresas"
            : "talentos";
        QueueView = string.Equals(vista, "tomados", StringComparison.OrdinalIgnoreCase)
            ? "tomados"
            : "cola";
        PendingTalents = await talentProfileService.GetPendingReviewsAsync(cancellationToken);
        PendingCompanies = await companyService.GetPendingReviewsAsync(cancellationToken);
        TotalPendingCasesCount = PendingTalents.Count + PendingCompanies.Count;
        MyCasesCount = PendingTalents.Count(item => item.AssignedStaffUserId == CurrentUserId) +
                       PendingCompanies.Count(item => item.AssignedStaffUserId == CurrentUserId);
        if (QueueView == "tomados")
        {
            PendingTalents = PendingTalents
                .Where(item => item.AssignedStaffUserId == CurrentUserId)
                .ToArray();
            PendingCompanies = PendingCompanies
                .Where(item => item.AssignedStaffUserId == CurrentUserId)
                .ToArray();
        }
    }

    public async Task<IActionResult> OnPostTakeTalentAsync(Guid userId, CancellationToken cancellationToken)
    {
        var result = await assignmentService.TakeTalentAsync(
            userId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            cancellationToken);
        if (!result.Succeeded)
        {
            Error = result.Error;
            return RedirectToPage(new { tipo = "talentos" });
        }

        return RedirectToPage("/Admin/DetalleTalento", new { userId });
    }

    public async Task<IActionResult> OnPostTakeCompanyAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var result = await assignmentService.TakeCompanyAsync(
            companyId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            cancellationToken);
        if (!result.Succeeded)
        {
            Error = result.Error;
            return RedirectToPage(new { tipo = "empresas" });
        }

        return RedirectToPage("/Admin/DetalleEmpresa", new { companyId });
    }

    public async Task<IActionResult> OnPostReleaseTalentAsync(Guid userId, CancellationToken cancellationToken)
    {
        var result = await assignmentService.ReleaseTalentAsync(
            userId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            cancellationToken);
        Error = result.Error;
        Notice = result.Succeeded ? "El caso quedó disponible en la bandeja compartida." : null;
        return RedirectToPage(new { tipo = "talentos" });
    }

    public async Task<IActionResult> OnPostReleaseCompanyAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var result = await assignmentService.ReleaseCompanyAsync(
            companyId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            cancellationToken);
        Error = result.Error;
        Notice = result.Succeeded ? "El caso quedó disponible en la bandeja compartida." : null;
        return RedirectToPage(new { tipo = "empresas" });
    }
}
