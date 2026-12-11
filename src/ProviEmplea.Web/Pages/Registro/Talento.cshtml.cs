using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using ProviEmplea.Web.Configuration;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Registro;

/// <summary>
/// Registro de talento, paso 1 de 2: datos de identidad y credenciales.
/// Crea la cuenta y el perfil, deja la sesión iniciada y continúa al certificado de residencia.
/// </summary>
[EnableRateLimiting("auth-write")]
public sealed class TalentoModel(
    AuthService authService,
    IOptions<JwtSettings> jwtSettings,
    IOptions<TalentRegistrationSettings> registrationSettings,
    IWebHostEnvironment environment) : PageModel
{
    [BindProperty]
    public RegistrationInput Input { get; set; } = new();

    public string MaxBirthDate =>
        DateTime.Today.AddYears(-registrationSettings.Value.MinimumAge).ToString("yyyy-MM-dd");

    public IActionResult OnGet()
    {
        if (User.IsInRole("talento"))
        {
            return RedirectToPage("/Registro/TalentoCertificado");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var minimumAge = registrationSettings.Value.MinimumAge;
        if (Input.FechaNacimiento is { } birthDate && AgeOn(birthDate, DateTime.Today) < minimumAge)
        {
            ModelState.AddModelError(
                $"{nameof(Input)}.{nameof(Input.FechaNacimiento)}",
                $"Debes tener al menos {minimumAge} años para registrarte.");
        }

        if (Input.FechaNacimiento is { } date && date.Year < 1900)
        {
            ModelState.AddModelError(
                $"{nameof(Input)}.{nameof(Input.FechaNacimiento)}",
                "Ingresa una fecha de nacimiento válida.");
        }

        if (!string.IsNullOrWhiteSpace(Input.Rut) && ChileanNationalId.NormalizeAndValidate(Input.Rut) is null)
        {
            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.Rut)}", "Ingresa un RUT chileno válido.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await authService.RegisterTalentWithIdentityAsync(
            new TalentIdentityRegistration(
                Input.Nombres,
                Input.Apellidos,
                Input.Rut,
                Input.FechaNacimiento!.Value,
                Input.Telefono,
                Input.Correo,
                Input.Password),
            cancellationToken);

        switch (result.Error)
        {
            case TalentRegistrationError.InvalidRut:
                ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.Rut)}", "Ingresa un RUT chileno válido.");
                return Page();
            case TalentRegistrationError.EmailTaken:
                ModelState.AddModelError(
                    $"{nameof(Input)}.{nameof(Input.Correo)}",
                    "Este correo ya está registrado. Inicia sesión para continuar.");
                return Page();
            case TalentRegistrationError.RutTaken:
                ModelState.AddModelError(
                    $"{nameof(Input)}.{nameof(Input.Rut)}",
                    "Este RUT ya tiene una cuenta. Inicia sesión o contacta a la OMIL.");
                return Page();
        }

        var token = await authService.CreateTokenAsync(result.User!, cancellationToken);
        AuthCookie.Append(HttpContext, token, jwtSettings.Value.ExpiresMinutes, environment.IsDevelopment());
        return RedirectToPage("/Registro/TalentoCertificado");
    }

    private static int AgeOn(DateTime birthDate, DateTime today)
    {
        var age = today.Year - birthDate.Year;
        return birthDate.Date > today.AddYears(-age) ? age - 1 : age;
    }

    public sealed class RegistrationInput
    {
        [Required(ErrorMessage = "Ingresa tus nombres.")]
        [MinLength(2, ErrorMessage = "Los nombres deben tener al menos 2 caracteres.")]
        [MaxLength(95, ErrorMessage = "Los nombres no pueden superar los 95 caracteres.")]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tus apellidos.")]
        [MinLength(2, ErrorMessage = "Los apellidos deben tener al menos 2 caracteres.")]
        [MaxLength(100, ErrorMessage = "Los apellidos no pueden superar los 100 caracteres.")]
        [Display(Name = "Apellidos")]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu RUT.")]
        [MaxLength(12, ErrorMessage = "El RUT no puede superar los 12 caracteres.")]
        [Display(Name = "RUT")]
        public string Rut { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu fecha de nacimiento.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [Required(ErrorMessage = "Ingresa tu teléfono.")]
        [RegularExpression(@"^\+?[0-9\s().-]{8,20}$", ErrorMessage = "Ingresa un número de teléfono válido.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [MaxLength(255, ErrorMessage = "El correo electrónico no puede superar los 255 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa una contraseña.")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [MaxLength(128, ErrorMessage = "La contraseña no puede superar los 128 caracteres.")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Usa al menos 8 caracteres, una mayúscula y un número.")]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Repite tu contraseña.")]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}
