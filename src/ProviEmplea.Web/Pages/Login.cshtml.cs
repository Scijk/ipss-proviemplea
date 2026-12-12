using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using ProviEmplea.Web.Configuration;
using ProviEmplea.Web.Contracts.Auth;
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

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await authService.LoginAsync(Input, cancellationToken);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
            return Page();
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
            1 => RedirectToPage("/Admin/Talentos"),
            2 => RedirectToPage("/Talento/Perfil"),
            3 => RedirectToPage("/Empresa/Inicio"),
            _ => RedirectToPage("/Index")
        };
    }

}
