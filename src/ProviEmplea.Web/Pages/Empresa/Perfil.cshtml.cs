using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ProviEmplea.Web.Contracts.Company;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Empresa;

[Authorize(Roles = "empresa")]
public sealed class PerfilModel(CompanyService companyService) : PageModel
{
    [BindProperty, ValidateNever]
    public UpdateCompanyProfileRequest Input { get; set; } = new();

    public CompanyProfileResponse? Profile { get; private set; }
    public IReadOnlyList<CompanyCatalogOption> Industries { get; private set; } = [];
    public IReadOnlyList<CompanyCatalogOption> CompanyTypes { get; private set; } = [];
    public IReadOnlyList<CommuneCatalogOption> Communes { get; private set; } = [];

    [TempData]
    public string? Notice { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadAsync(cancellationToken, populateInput: true);
        return Profile is null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!TryValidateModel(Input, nameof(Input)))
        {
            await LoadCatalogsAsync(cancellationToken);
            Profile = await companyService.GetProfileAsync(CurrentUserId, cancellationToken);
            return Page();
        }

        try
        {
            var profile = await companyService.UpdateProfileAsync(CurrentUserId, Input, cancellationToken);
            if (profile is null)
            {
                return NotFound();
            }
        }
        catch (InvalidRegistrationReferenceException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await LoadCatalogsAsync(cancellationToken);
            Profile = await companyService.GetProfileAsync(CurrentUserId, cancellationToken);
            return Page();
        }

        Notice = "El perfil de empresa fue actualizado. El estado de validación no cambia al editar.";
        return RedirectToPage();
    }

    private async Task LoadAsync(CancellationToken cancellationToken, bool populateInput)
    {
        await LoadCatalogsAsync(cancellationToken);
        Profile = await companyService.GetProfileAsync(CurrentUserId, cancellationToken);
        if (!populateInput || Profile is null)
        {
            return;
        }

        Input = new UpdateCompanyProfileRequest
        {
            NombreEmpresa = Profile.NombreEmpresa,
            Presentacion = Profile.Presentacion,
            Beneficios = Profile.Beneficios,
            NombreContacto = Profile.NombreContacto,
            TelefonoContacto = Profile.TelefonoContacto ?? string.Empty,
            Direccion = Profile.Direccion ?? string.Empty,
            IdComuna = Profile.IdComuna ?? 0,
            TelefonoEmpresa = Profile.TelefonoEmpresa ?? string.Empty,
            SitioWeb = Profile.SitioWeb,
            IdRubro = Profile.IdRubro,
            IdTipoEmpresa = Profile.IdTipoEmpresa,
            NombresContacto = Profile.NombresContacto ?? string.Empty,
            ApellidosContacto = Profile.ApellidosContacto ?? string.Empty,
            CargoContacto = Profile.CargoContacto ?? string.Empty
        };
    }

    private async Task LoadCatalogsAsync(CancellationToken cancellationToken)
    {
        var catalogs = await companyService.GetRegistrationCatalogsAsync(cancellationToken);
        Industries = catalogs.Industries;
        CompanyTypes = catalogs.Types;
        Communes = catalogs.Communes;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
