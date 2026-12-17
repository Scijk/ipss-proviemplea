using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin")]
public sealed class IndexModel(
    TalentProfileService talentProfileService,
    CompanyService companyService,
    RecruitmentService recruitmentService,
    AdminUserService adminUserService) : PageModel
{
    public int PendingTalentCount { get; private set; }
    public int PendingCompanyCount { get; private set; }
    public int RequestCount { get; private set; }
    public int AdminCount { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        PendingTalentCount = (await talentProfileService.GetPendingReviewsAsync(cancellationToken)).Count;
        PendingCompanyCount = (await companyService.GetPendingReviewsAsync(cancellationToken)).Count;
        RequestCount = (await recruitmentService.GetAllRequestsAsync(cancellationToken)).Count;
        (_, AdminCount) = await adminUserService.GetUsersAsync("funcionario", null, 1, 1, cancellationToken);
    }
}
