using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProviEmplea.Web.Pages;

[Microsoft.AspNetCore.Authorization.AllowAnonymous]
public sealed class ErrorModel(ILogger<ErrorModel> logger) : PageModel
{
    public int ErrorStatusCode { get; private set; } = StatusCodes.Status500InternalServerError;
    public string Title { get; private set; } = "No pudimos completar tu solicitud";
    public string Message { get; private set; } =
        "Ocurrió un problema en el servicio. Intenta nuevamente más tarde.";
    public string RequestId { get; private set; } = string.Empty;
    public string HomePage { get; private set; } = "/Index";

    public IActionResult OnGet(int? statusCode)
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        var statusCodeFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        var responseStatusCode = HttpContext.Response.StatusCode;
        ErrorStatusCode = exceptionFeature is not null
            ? StatusCodes.Status500InternalServerError
            : statusCode ?? (responseStatusCode >= 400
                ? responseStatusCode
                : StatusCodes.Status500InternalServerError);
        RequestId = HttpContext.TraceIdentifier;
        HomePage = User.IsInRole("talento") ? "/Talento/Perfil"
            : User.IsInRole("empresa") ? "/Empresa/Inicio"
            : User.IsInRole("admin") || User.IsInRole("asesor") ? "/Admin/Bandeja"
            : "/Index";

        if (exceptionFeature is not null)
        {
            logger.LogError(
                exceptionFeature.Error,
                "Unhandled server error for {OriginalPath}. RequestId: {RequestId}",
                exceptionFeature.Path,
                RequestId);
        }

        SetMessage(ErrorStatusCode);
        var originalPath = exceptionFeature?.Path ?? statusCodeFeature?.OriginalPath;
        if (originalPath?.StartsWith("/api", StringComparison.OrdinalIgnoreCase) == true ||
            originalPath?.StartsWith("/openapi", StringComparison.OrdinalIgnoreCase) == true)
        {
            return new ObjectResult(new ProblemDetails
            {
                Status = ErrorStatusCode,
                Title = Title,
                Detail = Message,
                Instance = originalPath
            })
            {
                StatusCode = ErrorStatusCode,
                ContentTypes = { "application/problem+json" }
            };
        }

        return Page();
    }

    private void SetMessage(int statusCode)
    {
        (Title, Message) = statusCode switch
        {
            StatusCodes.Status400BadRequest =>
                ("No pudimos procesar la solicitud", "Revisa la información e intenta nuevamente."),
            StatusCodes.Status403Forbidden =>
                ("No tienes acceso a esta página", "Tu cuenta no tiene permiso para realizar esta acción."),
            StatusCodes.Status404NotFound =>
                ("No encontramos esta página", "Es posible que el enlace haya cambiado o ya no esté disponible."),
            StatusCodes.Status429TooManyRequests =>
                ("Demasiadas solicitudes", "Espera un momento antes de volver a intentarlo."),
            StatusCodes.Status502BadGateway or
                StatusCodes.Status503ServiceUnavailable or
                StatusCodes.Status504GatewayTimeout =>
                ("Servicio temporalmente no disponible", "No pudimos conectar con uno de nuestros servicios. Intenta nuevamente más tarde."),
            _ when statusCode >= StatusCodes.Status500InternalServerError =>
                ("Ocurrió un error", "El servicio tuvo un problema. Intenta nuevamente más tarde."),
            _ => ("No pudimos completar tu solicitud", "Intenta nuevamente o vuelve al inicio.")
        };
    }
}
