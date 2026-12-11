using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using ProviEmplea.Web.Configuration;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Registro;

/// <summary>
/// Confirmación del registro de talento: el certificado quedó en revisión de la OMIL.
/// </summary>
[Authorize(Roles = "talento")]
public sealed class TalentoEnValidacionModel(
    TalentDocumentService documentService,
    IOptions<TalentRegistrationSettings> registrationSettings) : PageModel
{
    public string RequestNumber { get; private set; } = string.Empty;

    public TalentRegistrationSettings Settings => registrationSettings.Value;

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (User.FindFirstValue("estado_validacion") == "Aprobado")
        {
            return RedirectToPage("/Talento/Perfil");
        }

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var proofId = await documentService.GetLatestProofIdAsync(userId, cancellationToken);
        if (proofId is null)
        {
            return RedirectToPage("/Registro/TalentoCertificado");
        }

        // Provisorio: no existe aún una entidad de solicitud de validación con correlativo propio.
        // Se muestra un código derivado del documento para que el vecino pueda citarlo a la OMIL.
        RequestNumber = $"VAL-{proofId.Value:N}"[..10].ToUpperInvariant();
        return Page();
    }
}
