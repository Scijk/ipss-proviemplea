using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using ProviEmplea.Web.Contracts.Auth;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Registro;

[EnableRateLimiting("auth-write")]
public sealed class EmpresaModel(AuthService authService, CompanyService companyService) : PageModel
{
    [BindProperty]
    public RegistrationInput Input { get; set; } = new();

    public IReadOnlyList<CompanyCatalogOption> Industries { get; private set; } = [];
    public IReadOnlyList<CompanyCatalogOption> CompanyTypes { get; private set; } = [];
    public IReadOnlyList<CommuneCatalogOption> Communes { get; private set; } = [];
    public int CurrentStep { get; private set; } = 1;

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        await LoadCatalogsAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            SetCurrentStepFromValidationErrors();
            await LoadCatalogsAsync(cancellationToken);
            return Page();
        }

        if (ChileanNationalId.NormalizeAndValidate(Input.RutEmpresa) is null)
        {
            ModelState.AddModelError(
                "Input.RutEmpresa",
                "Ingresa un RUT válido, por ejemplo 77.123.456-9.");
            CurrentStep = 2;
            await LoadCatalogsAsync(cancellationToken);
            return Page();
        }

        RegisteredUser? registered;
        try
        {
            registered = await authService.RegisterCompanyAsync(
                new RegisterCompanyRequest
                {
                    Correo = Input.Correo,
                    Password = Input.Password,
                    RutEmpresa = Input.RutEmpresa,
                    NombreEmpresa = Input.NombreEmpresa,
                    IdRubro = Input.IdRubro,
                    IdTipoEmpresa = Input.IdTipoEmpresa,
                    NombreContacto = $"{Input.NombresContacto} {Input.ApellidosContacto}",
                    NombresContacto = Input.NombresContacto,
                    ApellidosContacto = Input.ApellidosContacto,
                    CargoContacto = Input.CargoContacto,
                    TelefonoContacto = $"+56{Input.TelefonoContacto.Replace(" ", string.Empty)}",
                    Direccion = Input.Direccion,
                    IdComuna = Input.IdComuna,
                    TelefonoEmpresa = $"+56{Input.TelefonoEmpresa.Replace(" ", string.Empty)}",
                    SitioWeb = NormalizeWebsiteUrl(Input.SitioWeb),
                    Descripcion = Input.Descripcion,
                    AceptaTerminos = Input.AceptaTerminos
                },
                cancellationToken);
        }
        catch (InvalidRegistrationReferenceException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            CurrentStep = 2;
            await LoadCatalogsAsync(cancellationToken);
            return Page();
        }

        if (registered is null)
        {
            if (await authService.IsEmailRegisteredAsync(Input.Correo, cancellationToken))
            {
                ModelState.AddModelError("Input.Correo", "Este correo ya tiene una cuenta. Inicia sesión o usa otro correo.");
                CurrentStep = 1;
            }
            else
            {
                ModelState.AddModelError(
                    "Input.RutEmpresa",
                    "Este RUT ya está registrado. Escribe a la municipalidad para solicitar ayuda.");
                CurrentStep = 2;
            }
            await LoadCatalogsAsync(cancellationToken);
            return Page();
        }

        TempData[nameof(EmpresaEnviadaModel.CompanyName)] = Input.NombreEmpresa.Trim();
        TempData[nameof(EmpresaEnviadaModel.ContactEmail)] = Input.Correo.Trim();
        return RedirectToPage("/Registro/EmpresaEnviada");
    }

    public async Task<IActionResult> OnPostEmailAvailabilityAsync(
        [FromForm] string email,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            email.Length > 255 ||
            !new EmailAddressAttribute().IsValid(email))
        {
            return BadRequest();
        }

        var available = !await authService.IsEmailRegisteredAsync(email, cancellationToken);
        return new JsonResult(new { available });
    }

    private async Task LoadCatalogsAsync(CancellationToken cancellationToken)
    {
        var catalogs = await companyService.GetRegistrationCatalogsAsync(cancellationToken);
        Industries = catalogs.Industries;
        CompanyTypes = catalogs.Types;
        Communes = catalogs.Communes;
    }

    private static string? NormalizeWebsiteUrl(string? website)
    {
        if (string.IsNullOrWhiteSpace(website))
        {
            return null;
        }

        var trimmed = website.Trim();
        return System.Text.RegularExpressions.Regex.IsMatch(
            trimmed, @"^[a-z][a-z\d+.-]*://", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            ? trimmed
            : $"https://{trimmed}";
    }

    private void SetCurrentStepFromValidationErrors()
    {
        var stepOneFields = new[]
        {
            nameof(Input.Correo), nameof(Input.Password), nameof(Input.ConfirmarPassword),
            nameof(Input.NombresContacto), nameof(Input.ApellidosContacto), nameof(Input.CargoContacto),
            nameof(Input.TelefonoContacto), nameof(Input.AceptaTerminos)
        };
        var stepOneHasErrors = stepOneFields.Any(field =>
            ModelState.Any(entry => entry.Key.EndsWith(field, StringComparison.OrdinalIgnoreCase) &&
                                    entry.Value?.Errors.Count > 0));
        if (stepOneHasErrors)
        {
            CurrentStep = 1;
            return;
        }

        CurrentStep = 2;
    }

    public sealed class RegistrationInput
    {
        [Required, EmailAddress, MaxLength(255)]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Required, MinLength(8), MaxLength(128)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Usa al menos 8 caracteres, una mayúscula, una minúscula y un número.")]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required, Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;

        [Required, MinLength(2), MaxLength(100)]
        [RegularExpression(@"^[\p{L}\s-]+$", ErrorMessage = "Usa solo letras, espacios y guiones.")]
        [Display(Name = "Nombres")]
        public string NombresContacto { get; set; } = string.Empty;

        [Required, MinLength(2), MaxLength(100)]
        [RegularExpression(@"^[\p{L}\s-]+$", ErrorMessage = "Usa solo letras, espacios y guiones.")]
        [Display(Name = "Apellidos")]
        public string ApellidosContacto { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [Display(Name = "Cargo")]
        public string CargoContacto { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^[0-9]( ?[0-9]{4}){2}$", ErrorMessage = "Ingresa un teléfono móvil chileno de 9 dígitos.")]
        [Display(Name = "Teléfono")]
        public string TelefonoContacto { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "Debes aceptar los términos y la política de privacidad.")]
        public bool AceptaTerminos { get; set; }

        [Required, MaxLength(20)]
        [Display(Name = "RUT de la empresa")]
        public string RutEmpresa { get; set; } = string.Empty;

        [Required, MinLength(3), MaxLength(255)]
        [Display(Name = "Razón social")]
        public string NombreEmpresa { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un rubro.")]
        [Display(Name = "Rubro")]
        public int IdRubro { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un tipo de empresa.")]
        [Display(Name = "Tipo de empresa")]
        public int IdTipoEmpresa { get; set; }

        [Required, MaxLength(255)]
        [Display(Name = "Dirección")]
        public string Direccion { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una comuna.")]
        [Display(Name = "Comuna")]
        public int IdComuna { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]( ?[0-9]{4}){2}$", ErrorMessage = "Ingresa un teléfono chileno de 9 dígitos.")]
        [Display(Name = "Teléfono de la empresa")]
        public string TelefonoEmpresa { get; set; } = string.Empty;

        [WebsiteAddress]
        [MaxLength(255)]
        [Display(Name = "Sitio web")]
        public string? SitioWeb { get; set; }

        [MaxLength(2000)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }
    }
}

public sealed class WebsiteAddressAttribute : ValidationAttribute
{
    public WebsiteAddressAttribute() =>
        ErrorMessage = "Ingresa un sitio web válido, por ejemplo www.empresa.cl.";

    public override bool IsValid(object? value)
    {
        if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return true;
        }

        var address = value.ToString()!.Trim();
        var candidate = System.Text.RegularExpressions.Regex.IsMatch(
            address, @"^[a-z][a-z\d+.-]*://", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            ? address
            : $"https://{address}";

        return Uri.TryCreate(candidate, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) &&
               (uri.Host.Contains('.') || uri.IsLoopback);
    }
}
