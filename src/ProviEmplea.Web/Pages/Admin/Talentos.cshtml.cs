using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin,asesor")]
public sealed class TalentosModel(AdminUserService adminUserService) : PageModel
{
    public IReadOnlyList<PendingTalentReview> PendingTalents { get; private set; } = [];
    public IReadOnlyList<AdminTalentDirectoryItem> TalentDirectory { get; private set; } = [];

    [TempData]
    public string? Notice { get; set; }

    [TempData]
    public string? Error { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        TalentDirectory = await adminUserService.GetTalentDirectoryAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostHiredAsync(Guid userId, bool hired, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbid();
        var result = await adminUserService.SetTalentHiredAsync(userId, hired, cancellationToken);
        if (!result.Updated) Error = result.Error;
        else Notice = hired ? "Talento marcado como contratado." : "Marca de contratación retirada.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostApproveAsync(
        Guid userId,
        bool nameAndRutMatch,
        bool addressInProvidencia,
        bool proofIsValid,
        CancellationToken cancellationToken)
    {
        if (!nameAndRutMatch || !addressInProvidencia || !proofIsValid)
        {
            Error = "Confirma las tres verificaciones antes de aprobar el talento.";
            return RedirectToPage("/Admin/DetalleTalento", new { userId });
        }

        try
        {
            var updated = await adminUserService.UpdateValidationStatusAsync(
                userId,
                "Aprobado",
                Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                cancellationToken);
            if (!updated)
            {
                Error = "No se encontró la cuenta pendiente.";
                return RedirectToPage();
            }

            Notice = "La cuenta fue aprobada y ya podrá aparecer en la vitrina.";
        }
        catch (TalentApprovalPrerequisiteException exception)
        {
            Error = exception.Message;
        }
        catch (TalentReviewAssignmentException exception)
        {
            Error = exception.Message;
        }

        return RedirectToPage();
    }
}
