using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Admin;

[Authorize(Roles = "admin")]
[EnableRateLimiting("auth-write")]
public sealed class CrearUsuarioModel(AdminUserService adminUserService) : PageModel
{
    [BindProperty]
    public AdminInput Input { get; set; } = new();

    [TempData]
    public string? Notice { get; set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var created = await adminUserService.CreateAdminAsync(
            Input.Correo,
            Input.Password,
            cancellationToken);
        if (!created)
        {
            ModelState.AddModelError(
                $"{nameof(Input)}.{nameof(Input.Correo)}",
                "Este correo ya tiene una cuenta.");
            return Page();
        }

        Notice = "Administrador creado correctamente.";
        return RedirectToPage("/Admin/Funcionarios");
    }

    public sealed class AdminInput
    {
        [Required(ErrorMessage = "Ingresa el correo del administrador.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [MaxLength(255, ErrorMessage = "El correo no puede superar los 255 caracteres.")]
        [Display(Name = "Correo")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa una contraseña.")]
        [MinLength(12, ErrorMessage = "La contraseña debe tener al menos 12 caracteres.")]
        [MaxLength(128, ErrorMessage = "La contraseña no puede superar los 128 caracteres.")]
        [RegularExpression(
            @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$",
            ErrorMessage = "La contraseña debe incluir mayúscula, minúscula, número y símbolo.")]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Repite la contraseña.")]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}
