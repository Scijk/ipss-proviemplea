using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using ProviEmplea.Web.Configuration;
using ProviEmplea.Web.Contracts.Auth;
using ProviEmplea.Web.Data.Entities;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages;

[EnableRateLimiting("login")]
public sealed class LoginModel(
    AuthService authService,
    TalentDocumentService documentService,
    IOptions<JwtSettings> jwtSettings,
    IWebHostEnvironment environment) : PageModel
{
    [BindProperty]
    public LoginRequest Input { get; set; } = new();

    [TempData]
    public string? RegistrationNotice { get; set; }

    [TempData]
    public string? CompanyApprovalNotice { get; set; }

    public CompanyLoginStatus? CompanyStatusNotice { get; private set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var attempt = await authService.LoginAsync(Input, cancellationToken);
        if (attempt is null)
        {
            ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
            return Page();
        }

        if (!attempt.CanAccess)
        {
            AuthCookie.Delete(HttpContext);
            CompanyStatusNotice = attempt.CompanyStatus;
            if (CompanyStatusNotice is null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible verificar el estado de la empresa. Contacta al equipo municipal de ProviEmplea.");
            }
            return Page();
        }

        var user = attempt.User;
        if (user.IdRol == 3 && attempt.CompanyStatus is { Status: "Validada" } companyStatus)
        {
            CompanyApprovalNotice = companyStatus.UpdatedAt is { } validatedAt
                ? $"Tu empresa fue validada el {validatedAt.ToLocalTime():dd/MM/yyyy}."
                : "Tu empresa fue validada. Ya puedes usar las funciones disponibles para empresas.";
        }
        var token = await authService.CreateTokenAsync(user, cancellationToken);
        AuthCookie.Append(HttpContext, token, jwtSettings.Value.ExpiresMinutes, environment.IsDevelopment());

        // Un talento que aún no está validado vuelve al flujo de registro:
        // al paso 2 si le falta el certificado, o a la pantalla de validación si ya lo subió.
        if (user.IdRol == 2 && user.EstadoValidacion != "Aprobado")
        {
            var proofId = await documentService.GetLatestProofIdAsync(user.IdUsuario, cancellationToken);
            return RedirectToPage(proofId is null
                ? "/Registro/TalentoCertificado"
                : "/Registro/TalentoEnValidacion");
        }

        return user.IdRol switch
        {
            1 => RedirectToPage("/Admin/Bandeja"),
            2 => RedirectToPage("/Talento/Perfil"),
            3 => RedirectToPage("/Empresa/Inicio"),
            4 => RedirectToPage("/Admin/Bandeja"),
            _ => RedirectToPage("/Index")
        };
    }

}
