using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProviEmplea.Web.Contracts;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Authorize(Roles = "admin,asesor")]
[Route("api/v1/admin/talentos")]
public sealed class AdminTalentReviewController(
    TalentProfileService profileService,
    TalentDocumentService documentService) : ControllerBase
{
    [HttpGet("pendientes")]
    public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
    {
        var reviews = await profileService.GetPendingReviewsAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<PendingTalentReview>>(
            true,
            "Cuentas pendientes de revisión.",
            reviews));
    }

    [HttpGet("{userId:guid}/certificado")]
    public async Task<IActionResult> DownloadProof(
        Guid userId,
        [FromQuery] bool inline,
        CancellationToken cancellationToken)
    {
        var document = await documentService.GetProofDocumentForAdminAsync(userId, cancellationToken);
        if (document is null)
        {
            return NotFound(new ApiResponse<object>(false, "No se encontró el certificado de residencia."));
        }

        if (inline && document.Extension is "pdf" or "jpg" or "jpeg" or "png")
        {
            var contentType = document.Extension switch
            {
                "pdf" => "application/pdf",
                "jpg" or "jpeg" => "image/jpeg",
                "png" => "image/png",
                _ => "application/octet-stream"
            };
            Response.Headers.XContentTypeOptions = "nosniff";
            return PhysicalFile(document.FullPath!, contentType);
        }

        return PhysicalFile(
            document.FullPath!,
            "application/octet-stream",
            "certificado-residencia." + document.Extension);
    }
}
