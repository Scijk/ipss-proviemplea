using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Contracts.Selection;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Empresa;

[Authorize(Roles = "empresa")]
public sealed class SolicitudesModel(
    CompanyService companyService,
    RecruitmentService recruitmentService) : PageModel
{
    public static IReadOnlyList<string> Statuses { get; } =
        ["Solicitado", "Contactado", "Entrevista", "Seleccionado", "No seleccionado", "Cerrado"];

    [BindProperty(SupportsGet = true, Name = "estado")]
    public string? SelectedStatus { get; set; }

    public IReadOnlyList<RecruitmentRequestResponse> Requests { get; private set; } = [];

    public IReadOnlyList<RecruitmentRequestResponse> FilteredRequests =>
        string.IsNullOrWhiteSpace(SelectedStatus)
            ? Requests
            : Requests.Where(request => request.Estado == SelectedStatus).ToArray();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (!await companyService.IsValidatedCompanyUserAsync(userId, cancellationToken))
        {
            return Forbid();
        }

        if (SelectedStatus is not null &&
            !Statuses.Contains(SelectedStatus, StringComparer.Ordinal))
        {
            SelectedStatus = null;
        }

        Requests = await recruitmentService.GetCompanyRequestsAsync(userId, cancellationToken);
        return Page();
    }
}
