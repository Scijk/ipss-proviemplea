using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Company;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin,asesor")]
public sealed class BandejaModel(
    TalentProfileService talentProfileService,
    CompanyService companyService) : PageModel
{
    public IReadOnlyList<PendingTalentReview> PendingTalents { get; private set; } = [];
    public IReadOnlyList<CompanyReviewResponse> PendingCompanies { get; private set; } = [];
    public string Type { get; private set; } = "talentos";

    [TempData]
    public string? Notice { get; set; }

    [TempData]
    public string? Error { get; set; }

    public async Task OnGetAsync(string? tipo, CancellationToken cancellationToken)
    {
        Type = string.Equals(tipo, "empresas", StringComparison.OrdinalIgnoreCase)
            ? "empresas"
            : "talentos";
        PendingTalents = await talentProfileService.GetPendingReviewsAsync(cancellationToken);
        PendingCompanies = await companyService.GetPendingReviewsAsync(cancellationToken);
    }
}
