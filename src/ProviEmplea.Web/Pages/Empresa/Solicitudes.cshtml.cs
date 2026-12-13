using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using ProviEmplea.Web.Contracts.Selection;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Empresa;

[Authorize(Roles = "empresa")]
public sealed class SolicitudesModel(RecruitmentService recruitmentService, CompanyService companyService) : PageModel
{
    public IReadOnlyList<RecruitmentRequestResponse> Requests { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (!await companyService.IsValidatedCompanyUserAsync(userId, cancellationToken))
        {
            return Forbid();
        }
        Requests = await recruitmentService.GetCompanyRequestsAsync(
            userId, cancellationToken);
        return Page();
    }
}
