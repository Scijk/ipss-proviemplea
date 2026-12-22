using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Admin;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin")]
public sealed class FuncionariosModel(
    AdminUserService adminUserService,
    TalentProfileService talentProfileService,
    CompanyService companyService) : PageModel
{
    public IReadOnlyList<AdminStaffSummary> Staff { get; private set; } = [];
    [TempData]
    public string? Notice { get; set; }
    public int PendingCasesCount { get; private set; }
    public int MyCasesCount { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Staff = await adminUserService.GetStaffAsync(cancellationToken);
        var currentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pendingTalents = await talentProfileService.GetPendingReviewsAsync(cancellationToken);
        var pendingCompanies = await companyService.GetPendingReviewsAsync(cancellationToken);

        PendingCasesCount = pendingTalents.Count + pendingCompanies.Count;
        MyCasesCount = pendingTalents.Count(item => item.AssignedStaffUserId == currentUserId) +
                       pendingCompanies.Count(item => item.AssignedStaffUserId == currentUserId);
    }
}
