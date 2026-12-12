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
    public bool ShowAllSteps { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        await LoadCatalogsAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            ShowAllSteps = true;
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
                    TelefonoContacto = Input.TelefonoContacto,
                    Direccion = Input.Direccion,
                    IdComuna = Input.IdComuna,
                    TelefonoEmpresa = Input.TelefonoEmpresa,
                    SitioWeb = Input.SitioWeb,
                    Descripcion = Input.Descripcion,
                    AceptaTerminos = Input.AceptaTerminos
                },
                cancellationToken);
        }
        catch (InvalidRegistrationReferenceException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            ShowAllSteps = true;
            await LoadCatalogsAsync(cancellationToken);
            return Page();
        }

        if (registered is null)
        {
            ModelState.AddModelError(string.Empty, "El correo o RUT de empresa ya está registrado.");
            ShowAllSteps = true;
            await LoadCatalogsAsync(cancellationToken);
            return Page();
        }

        return RedirectToPage("/Registro/EmpresaEnviada");
    }

    private async Task LoadCatalogsAsync(CancellationToken cancellationToken)
    {
        var catalogs = await companyService.GetRegistrationCatalogsAsync(cancellationToken);
        Industries = catalogs.Industries;
        CompanyTypes = catalogs.Types;
        Communes = catalogs.Communes;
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
        [RegularExpression(@"^[\p{L}\s'-]+$", ErrorMessage = "Usa solo letras, espacios, apóstrofes o guiones.")]
        [Display(Name = "Nombres")]
        public string NombresContacto { get; set; } = string.Empty;

        [Required, MinLength(2), MaxLength(100)]
        [RegularExpression(@"^[\p{L}\s'-]+$", ErrorMessage = "Usa solo letras, espacios, apóstrofes o guiones.")]
        [Display(Name = "Apellidos")]
        public string ApellidosContacto { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [Display(Name = "Cargo")]
        public string CargoContacto { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\+?[0-9\s().-]{8,20}$", ErrorMessage = "Ingresa un número de teléfono válido.")]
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
        [RegularExpression(@"^\+?[0-9\s().-]{8,20}$", ErrorMessage = "Ingresa un número de teléfono válido.")]
        [Display(Name = "Teléfono de la empresa")]
        public string TelefonoEmpresa { get; set; } = string.Empty;

        [Url(ErrorMessage = "Ingresa una dirección web completa, por ejemplo https://www.empresa.cl")]
        [MaxLength(255)]
        [Display(Name = "Sitio web")]
        public string? SitioWeb { get; set; }

        [MaxLength(2000)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }
    }
}
