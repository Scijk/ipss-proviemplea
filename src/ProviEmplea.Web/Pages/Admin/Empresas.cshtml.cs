using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Company;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin,asesor")]
public sealed class EmpresasModel : PageModel
{
    public IReadOnlyList<CompanyReviewResponse> Companies { get; private set; } = [];

    public IActionResult OnGet() =>
        RedirectToPage("/Admin/Bandeja", new { tipo = "empresas" });
}
