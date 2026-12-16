using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Company;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Empresa;

[Authorize(Roles = "empresa")]
public sealed class InicioModel(CompanyService companyService) : PageModel
{
    public CompanyValidationResponse? Validation { get; private set; }
    public CompanyProfileResponse? Profile { get; private set; }

    [TempData]
    public string? Notice { get; set; }

    [TempData]
    public string? Error { get; set; }

    [TempData]
    public string? CompanyApprovalNotice { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        Validation = await companyService.GetValidationStatusAsync(CurrentUserId, cancellationToken);
        Profile = await companyService.GetProfileAsync(CurrentUserId, cancellationToken);
        return Validation is null || Profile is null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostResubmitAsync(CancellationToken cancellationToken)
    {
        var result = await companyService.ResubmitAsync(CurrentUserId, cancellationToken);
        if (!result.Updated)
        {
            Error = result.Error;
        }
        else
        {
            Notice = "La solicitud se reenvió y quedó pendiente de revisión.";
        }
        return RedirectToPage();
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
