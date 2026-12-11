using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using ProviEmplea.Web.Configuration;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Registro;

/// <summary>
/// Registro de talento, paso 2 de 2: carga del certificado de residencia.
/// </summary>
[Authorize(Roles = "talento")]
[EnableRateLimiting("auth-write")]
public sealed class TalentoCertificadoModel(
    TalentDocumentService documentService,
    IOptions<TalentRegistrationSettings> registrationSettings) : PageModel
{
    // El mockup aprobado acepta PDF, JPG y PNG. El servicio también admite Word para otros flujos.
    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];

    [BindProperty]
    public IFormFile? Certificado { get; set; }

    public TalentRegistrationSettings Settings => registrationSettings.Value;

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (await documentService.GetLatestProofIdAsync(CurrentUserId, cancellationToken) is not null)
        {
            return RedirectToPage("/Registro/TalentoEnValidacion");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(Certificado?.FileName ?? string.Empty).ToLowerInvariant();
        if (Certificado is not null && !AllowedExtensions.Contains(extension))
        {
            ModelState.AddModelError(nameof(Certificado), "Formato no permitido. Sube un PDF, JPG o PNG.");
            return Page();
        }

        var uploaded = await documentService.UploadProofOfResidenceAsync(CurrentUserId, Certificado, cancellationToken);
        if (uploaded.Error is not null)
        {
            ModelState.AddModelError(nameof(Certificado), uploaded.Error);
            return Page();
        }

        return RedirectToPage("/Registro/TalentoEnValidacion");
    }

    /// <summary>"Lo subiré más tarde": cierra la sesión; al volver a ingresar, el login lo trae a este paso.</summary>
    public IActionResult OnPostLater()
    {
        AuthCookie.Delete(HttpContext);
        TempData["RegistrationNotice"] =
            "Tu cuenta quedó guardada. Cuando tengas tu certificado de residencia, inicia sesión para subirlo.";
        return RedirectToPage("/Login");
    }
}
