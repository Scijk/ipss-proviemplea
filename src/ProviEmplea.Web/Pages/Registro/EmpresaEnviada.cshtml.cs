using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProviEmplea.Web.Pages.Registro;

public sealed class EmpresaEnviadaModel : PageModel
{
    [TempData]
    public string? CompanyName { get; set; }

    [TempData]
    public string? ContactEmail { get; set; }
}
