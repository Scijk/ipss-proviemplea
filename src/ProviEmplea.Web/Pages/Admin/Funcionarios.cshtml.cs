using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Admin;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin")]
public sealed class FuncionariosModel(AdminUserService adminUserService) : PageModel
{
    public IReadOnlyList<AdminStaffSummary> Staff { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Staff = await adminUserService.GetStaffAsync(cancellationToken);
}
