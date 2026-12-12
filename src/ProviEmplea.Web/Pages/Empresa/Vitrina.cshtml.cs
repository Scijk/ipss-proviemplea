using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Selection;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Empresa;

[Authorize(Roles = "empresa")]
public sealed class VitrinaModel(RecruitmentService recruitmentService, CompanyService companyService) : PageModel
{
    public IReadOnlyList<BlindTalentResponse> Profiles { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (!await companyService.IsValidatedCompanyUserAsync(
                Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value), cancellationToken))
        {
            return Forbid();
        }
        Profiles = await recruitmentService.GetBlindProfilesAsync(cancellationToken);
        return Page();
    }
}
