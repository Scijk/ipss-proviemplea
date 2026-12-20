using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin,asesor")]
public sealed class DetalleTalentoModel(
    TalentProfileService profileService,
    AdminUserService adminUserService,
    ReviewCaseAssignmentService assignmentService) : PageModel
{
    public PendingTalentDetails? Talent { get; private set; }
    public Guid CurrentUserId { get; private set; }
    public bool CanReview => Talent?.AssignedStaffUserId == CurrentUserId;

    [TempData]
    public string? Error { get; set; }

    [TempData]
    public string? Notice { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid userId, CancellationToken cancellationToken)
    {
        CurrentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Talent = await profileService.GetPendingReviewDetailsAsync(userId, cancellationToken);
        return Talent is null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostTakeAsync(Guid userId, CancellationToken cancellationToken)
    {
        var result = await assignmentService.TakeTalentAsync(
            userId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            cancellationToken);
        if (!result.Succeeded)
        {
            Error = result.Error;
        }
        else
        {
            Notice = "Tomaste el caso de este talento.";
        }

        return RedirectToPage(new { userId });
    }

    public async Task<IActionResult> OnPostReleaseAsync(Guid userId, CancellationToken cancellationToken)
    {
        var result = await assignmentService.ReleaseTalentAsync(
            userId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            cancellationToken);
        if (!result.Succeeded)
        {
            Error = result.Error;
        }
        else
        {
            Notice = "El caso quedó disponible en la bandeja compartida.";
        }

        return RedirectToPage(new { userId });
    }

    public async Task<IActionResult> OnPostApproveAsync(
        Guid userId,
        bool nameAndRutMatch,
        bool addressInProvidencia,
        bool proofIsValid,
        CancellationToken cancellationToken)
    {
        var reviewerUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (!nameAndRutMatch || !addressInProvidencia || !proofIsValid)
        {
            Error = "Confirma las tres verificaciones antes de aprobar el talento.";
            return RedirectToPage(new { userId });
        }

        try
        {
            if (!await adminUserService.UpdateValidationStatusAsync(
                    userId,
                    "Aprobado",
                    reviewerUserId,
                    cancellationToken))
            {
                return NotFound();
            }
        }
        catch (TalentReviewAssignmentException exception)
        {
            Error = exception.Message;
            return RedirectToPage(new { userId });
        }
        catch (TalentApprovalPrerequisiteException exception)
        {
            Error = exception.Message;
            return RedirectToPage(new { userId });
        }

        TempData["Notice"] = "El talento fue aprobado y ya podrá aparecer en la vitrina.";
        return RedirectToPage("/Admin/Bandeja", new { tipo = "talentos" });
    }
}
