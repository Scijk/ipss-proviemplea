using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.ViewComponents;

public sealed class AdminSidebarViewComponent(
    TalentProfileService talentProfileService,
    CompanyService companyService,
    RecruitmentService recruitmentService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken)
    {
        var currentUserId = Guid.Parse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pendingTalents = await talentProfileService.GetPendingReviewsAsync(cancellationToken);
        var pendingCompanies = await companyService.GetPendingReviewsAsync(cancellationToken);

        var model = new AdminSidebarModel(
            PendingCount: pendingTalents.Count + pendingCompanies.Count,
            MyCasesCount: pendingTalents.Count(item => item.AssignedStaffUserId == currentUserId) +
                          pendingCompanies.Count(item => item.AssignedStaffUserId == currentUserId),
            ActiveRequestsCount: await recruitmentService.GetActiveRequestsCountAsync(cancellationToken),
            CurrentPage: ViewContext.RouteData.Values["page"]?.ToString() ?? string.Empty,
            IsMyCasesView: string.Equals(HttpContext.Request.Query["vista"], "tomados", StringComparison.OrdinalIgnoreCase),
            IsAdmin: HttpContext.User.IsInRole("admin"));

        return View(model);
    }
}

public sealed record AdminSidebarModel(
    int PendingCount,
    int MyCasesCount,
    int ActiveRequestsCount,
    string CurrentPage,
    bool IsMyCasesView,
    bool IsAdmin);

