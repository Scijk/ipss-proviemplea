using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin,asesor")]
public sealed class DetalleEmpresaModel(
    CompanyService companyService,
    ReviewCaseAssignmentService assignmentService) : PageModel
{
    private static readonly IReadOnlyDictionary<string, (string Category, string Reason)> DecisionReasons =
        new Dictionary<string, (string Category, string Reason)>(StringComparer.Ordinal)
        {
            ["corregible_razon_social"] = ("corregible", "La razón social no coincide con el SII"),
            ["corregible_rubro"] = ("corregible", "El rubro declarado no corresponde a su actividad"),
            ["corregible_contacto"] = ("corregible", "Datos de contacto incompletos o no válidos"),
            ["fondo_termino_giro"] = ("fondo", "Término de giro o inicio de actividades no vigente"),
            ["fondo_rut_sin_giro"] = ("fondo", "El RUT no corresponde a una empresa con giro"),
            ["respaldo_sin_timbraje"] = ("respaldo", "Empresa reciente sin documentos timbrados"),
            ["respaldo_actividad"] = ("respaldo", "Actividad del SII no coincide con lo declarado")
        };

    public CompanyReviewDetails? Details { get; private set; }
    public Guid CurrentUserId { get; private set; }
    public bool CanReview => Details?.Company.AssignedStaffUserId == CurrentUserId;

    [TempData]
    public string? Error { get; set; }

    [TempData]
    public string? Notice { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid companyId, CancellationToken cancellationToken)
    {
        CurrentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Details = await companyService.GetPendingReviewDetailsAsync(companyId, cancellationToken);
        return Details is null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostTakeAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var result = await assignmentService.TakeCompanyAsync(
            companyId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            cancellationToken);
        if (!result.Succeeded)
        {
            Error = result.Error;
        }
        else
        {
            Notice = "Tomaste el caso de esta empresa.";
        }

        return RedirectToPage(new { companyId });
    }

    public async Task<IActionResult> OnPostReleaseAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var result = await assignmentService.ReleaseCompanyAsync(
            companyId,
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

        return RedirectToPage(new { companyId });
    }

    public Task<IActionResult> OnPostValidateAsync(
        Guid companyId,
        bool siiNameMatches,
        bool activityIsCurrent,
        bool activityMatchesIndustry,
        bool hasStampedDocuments,
        bool noSiiObservations,
        string? comment,
        CancellationToken cancellationToken)
    {
        if (!siiNameMatches ||
            !activityIsCurrent ||
            !activityMatchesIndustry ||
            !hasStampedDocuments ||
            !noSiiObservations)
        {
            Error = "Confirma las cinco verificaciones del SII antes de aprobar la empresa.";
            return Task.FromResult<IActionResult>(RedirectToPage(new { companyId }));
        }

        return ReviewAsync(companyId, "validar", null, comment, cancellationToken);
    }

    public Task<IActionResult> OnPostDecideAsync(
        Guid companyId,
        string? decisionCode,
        string? comment,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(decisionCode) ||
            !DecisionReasons.TryGetValue(decisionCode, out var decision))
        {
            Error = "Selecciona un motivo válido.";
            return Task.FromResult<IActionResult>(RedirectToPage(new { companyId }));
        }

        if (string.IsNullOrWhiteSpace(comment))
        {
            Error = "El comentario es obligatorio.";
            return Task.FromResult<IActionResult>(RedirectToPage(new { companyId }));
        }

        if (decision.Category == "respaldo")
        {
            Error = "La solicitud de respaldo y su seguimiento aún no están implementados. No se registró ningún cambio.";
            return Task.FromResult<IActionResult>(RedirectToPage(new { companyId }));
        }

        var action = decision.Category == "corregible" ? "rechazar" : "contacto";
        return ReviewAsync(companyId, action, decision.Reason, comment, cancellationToken);
    }

    private async Task<IActionResult> ReviewAsync(
        Guid companyId,
        string action,
        string? reason,
        string? comment,
        CancellationToken cancellationToken)
    {
        var result = await companyService.ReviewCompanyAsync(
            companyId,
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            action,
            reason,
            comment,
            cancellationToken);
        if (!result.Updated)
        {
            Error = result.Error;
            return RedirectToPage(new { companyId });
        }

        TempData["Notice"] = result.Status == "Requiere contacto" && action == "rechazar"
            ? "El segundo rechazo dejó la empresa en estado Requiere contacto."
            : $"La empresa quedó en estado {result.Status}.";
        return RedirectToPage("/Admin/Bandeja", new { tipo = "empresas" });
    }
}
