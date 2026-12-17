using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Company;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin,asesor")]
public sealed class EmpresasModel(CompanyService companyService) : PageModel
{
    public IReadOnlyList<CompanyReviewResponse> Companies { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Companies = await companyService.GetPendingReviewsAsync(cancellationToken);

}
