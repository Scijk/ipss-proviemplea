using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Pages.Talento;

[Authorize(Roles = "talento")]
[EnableRateLimiting("auth-write")]
public sealed class PerfilModel(
    TalentProfileService profileService,
    TalentQualificationsService qualificationsService,
    TalentDocumentService documentService) : PageModel
{
    [BindProperty, ValidateNever]
    public SaveTalentProfileRequest Input { get; set; } = new();

    [BindProperty, ValidateNever]
    public SaveWorkExperienceRequest Experience { get; set; } = new();

    [BindProperty, ValidateNever]
    public SaveTalentEducationRequest Education { get; set; } = new();

    [BindProperty, ValidateNever]
    public SaveTalentTrainingRequest Training { get; set; } = new();

    [BindProperty, ValidateNever]
    public SaveTalentPreferencesRequest Preferences { get; set; } = new();

    [BindProperty]
    public List<int> SelectedCompetencyIds { get; set; } = [];

    [BindProperty]
    public List<TalentLanguageSelection> LanguageSelections { get; set; } = [];

    [BindProperty]
    public IFormFile? Certificado { get; set; }

    [BindProperty]
    public IFormFile? Curriculum { get; set; }

    [BindProperty]
    public string? OtherCompetencies { get; set; }

    [BindProperty]
    public string? OtherLanguage { get; set; }

    [BindProperty]
    public string? OtherLanguageLevel { get; set; }

    public TalentProfileResponse? Profile { get; private set; }
    public TalentProofDetails? Proof { get; private set; }
    public TalentProofDetails? Resume { get; private set; }
    public IReadOnlyList<WorkExperienceResponse> Experiences { get; private set; } = [];
    public IReadOnlyList<TalentEducationResponse> Educations { get; private set; } = [];
    public IReadOnlyList<TalentTrainingResponse> Trainings { get; private set; } = [];
    public IReadOnlyList<TalentCompetencyResponse> CompetencyCatalog { get; private set; } = [];
    public IReadOnlyList<TalentLanguageResponse> LanguageCatalog { get; private set; } = [];
    public IReadOnlyList<TalentLanguageResponse> Languages { get; private set; } = [];
    public IReadOnlyDictionary<string, string> WorkSchedules => TalentQualificationsService.WorkSchedules;
    public IReadOnlyDictionary<string, string> WorkModalities => TalentQualificationsService.WorkModalities;
    public IReadOnlyList<string> EducationLevels => TalentQualificationsService.EducationLevels;
    public IReadOnlyList<string> LanguageLevels => TalentQualificationsService.LanguageLevels;
    public string Email => User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
    public string ValidationStatus => User.FindFirstValue("estado_validacion") ?? "Pendiente";

    [TempData]
    public string? Notice { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadAsync(cancellationToken);
    }

    public async Task<IActionResult> OnGetCertificadoAsync(bool descargar, CancellationToken cancellationToken)
    {
        var proof = await documentService.GetOwnProofDetailsAsync(CurrentUserId, cancellationToken);
        if (proof is null || !proof.FileAvailable)
        {
            return NotFound();
        }

        var fileName = "certificado-residencia." + proof.Extension;
        Response.Headers.XContentTypeOptions = "nosniff";
        var canPreview = proof.Extension is "pdf" or "jpg" or "jpeg" or "png";
        if (descargar || !canPreview)
        {
            return PhysicalFile(proof.FullPath, "application/octet-stream", fileName);
        }

        Response.Headers.ContentDisposition = $"inline; filename=\"{fileName}\"";
        return PhysicalFile(proof.FullPath, proof.ContentType);
    }

    public async Task<IActionResult> OnGetCurriculumAsync(bool descargar, CancellationToken cancellationToken)
    {
        var resume = await documentService.GetOwnedResumeDocumentAsync(CurrentUserId, cancellationToken);
        if (resume?.FullPath is null) return NotFound();
        Response.Headers.CacheControl = "no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        Response.Headers.ContentDisposition = descargar
            ? "attachment; filename=curriculum-vitae.pdf"
            : "inline; filename=curriculum-vitae.pdf";
        return PhysicalFile(resume.FullPath, "application/pdf");
    }

    public async Task<IActionResult> OnPostCurriculumAsync(CancellationToken cancellationToken)
    {
        var result = await documentService.UploadResumeAsync(CurrentUserId, Curriculum, cancellationToken);
        if (result.Error is not null)
        {
            ModelState.AddModelError(string.Empty, result.Error);
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = "Tu currículum PDF se guardó correctamente.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        // La página tiene dos formularios; se descarta el estado del que no se envió.
        ModelState.Clear();
        if (!TryValidateModel(Input, nameof(Input)))
        {
            await LoadAsync(cancellationToken, populateInput: false);
            return Page();
        }

        var saved = await profileService.SaveProfileAsync(CurrentUserId, Input, cancellationToken);
        if (saved.Error is not null)
        {
            ModelState.AddModelError(string.Empty, saved.Error);
            await LoadAsync(cancellationToken, populateInput: false);
            return Page();
        }

        if (Certificado is not null)
        {
            var uploaded = await documentService.UploadProofOfResidenceAsync(
                CurrentUserId,
                Certificado,
                cancellationToken);
            if (uploaded.Error is not null)
            {
                ModelState.AddModelError(string.Empty, uploaded.Error);
                await LoadAsync(cancellationToken, populateInput: false);
                return Page();
            }
        }

        Notice = "Tus datos se guardaron. La OMIL revisará el certificado y validará tu cuenta.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostExperienceAsync(
        Guid? id,
        CancellationToken cancellationToken)
    {
        // La página tiene dos formularios; se descarta el estado del que no se envió.
        ModelState.Clear();
        if (!TryValidateModel(Experience, nameof(Experience)))
        {
            await LoadAsync(cancellationToken, populateInput: false);
            return Page();
        }

        var result = id.HasValue
            ? await profileService.UpdateWorkExperienceAsync(CurrentUserId, id.Value, Experience, cancellationToken)
            : await profileService.AddWorkExperienceAsync(CurrentUserId, Experience, cancellationToken);
        if (result.Error is not null)
        {
            ModelState.AddModelError(string.Empty, result.Error);
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = id.HasValue ? "Experiencia actualizada." : "Experiencia agregada.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteExperienceAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await profileService.DeleteWorkExperienceAsync(CurrentUserId, id, cancellationToken);
        Notice = deleted ? "Experiencia eliminada." : null;
        if (!deleted)
        {
            ModelState.AddModelError(string.Empty, "No se encontró la experiencia.");
            await LoadAsync(cancellationToken);
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEducationAsync(Guid? id, CancellationToken cancellationToken)
    {
        ModelState.Clear();
        if (!TryValidateModel(Education, nameof(Education)))
        {
            await LoadAsync(cancellationToken);
            return Page();
        }

        var result = await qualificationsService.SaveEducationAsync(
            CurrentUserId,
            id,
            Education,
            cancellationToken);
        if (result.Error is not null)
        {
            ModelState.AddModelError(string.Empty, result.Error);
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = id.HasValue ? "Antecedente educacional actualizado." : "Antecedente educacional agregado.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteEducationAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await qualificationsService.DeleteEducationAsync(CurrentUserId, id, cancellationToken);
        if (!deleted)
        {
            ModelState.AddModelError(string.Empty, "No se encontró el antecedente educacional.");
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = "Antecedente educacional eliminado.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostTrainingAsync(Guid? id, CancellationToken cancellationToken)
    {
        ModelState.Clear();
        if (!TryValidateModel(Training, nameof(Training)))
        {
            await LoadAsync(cancellationToken);
            return Page();
        }

        var result = await qualificationsService.SaveTrainingAsync(
            CurrentUserId,
            id,
            Training,
            cancellationToken);
        if (result.Error is not null)
        {
            ModelState.AddModelError(string.Empty, result.Error);
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = id.HasValue ? "Curso actualizado." : "Curso agregado.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteTrainingAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await qualificationsService.DeleteTrainingAsync(CurrentUserId, id, cancellationToken);
        if (!deleted)
        {
            ModelState.AddModelError(string.Empty, "No se encontró el antecedente de perfeccionamiento.");
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = "Curso eliminado.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCompetenciesAsync(CancellationToken cancellationToken)
    {
        var error = await qualificationsService.SaveCompetenciesAsync(
            CurrentUserId,
            SelectedCompetencyIds,
            cancellationToken,
            OtherCompetencies);
        if (error is not null)
        {
            ModelState.AddModelError(string.Empty, error);
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = "Competencias actualizadas.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostLanguagesAsync(CancellationToken cancellationToken)
    {
        var error = await qualificationsService.SaveLanguagesAsync(
            CurrentUserId,
            LanguageSelections,
            cancellationToken,
            OtherLanguage,
            OtherLanguageLevel);
        if (error is not null)
        {
            ModelState.AddModelError(string.Empty, error);
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = "Idiomas actualizados.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostPreferencesAsync(CancellationToken cancellationToken)
    {
        ModelState.Clear();
        if (!TryValidateModel(Preferences, nameof(Preferences)))
        {
            await LoadAsync(cancellationToken);
            return Page();
        }

        var error = await qualificationsService.SavePreferencesAsync(CurrentUserId, Preferences, cancellationToken);
        if (error is not null)
        {
            ModelState.AddModelError(string.Empty, error);
            await LoadAsync(cancellationToken);
            return Page();
        }

        Notice = "Preferencias laborales guardadas.";
        return RedirectToPage();
    }

    private async Task LoadAsync(CancellationToken cancellationToken, bool populateInput = true)
    {
        Profile = await profileService.GetProfileAsync(CurrentUserId, cancellationToken);
        Proof = await documentService.GetOwnProofDetailsAsync(CurrentUserId, cancellationToken);
        Resume = await documentService.GetOwnResumeDetailsAsync(CurrentUserId, cancellationToken);
        Experiences = await profileService.GetWorkExperiencesAsync(CurrentUserId, cancellationToken);
        Educations = await qualificationsService.GetEducationAsync(CurrentUserId, cancellationToken);
        Trainings = await qualificationsService.GetTrainingAsync(CurrentUserId, cancellationToken);
        CompetencyCatalog = await qualificationsService.GetCompetencyCatalogAsync(cancellationToken);
        SelectedCompetencyIds = (await qualificationsService.GetTalentCompetencyIdsAsync(
            CurrentUserId,
            cancellationToken)).ToList();
        LanguageCatalog = await qualificationsService.GetLanguageCatalogAsync(cancellationToken);
        Languages = await qualificationsService.GetTalentLanguagesAsync(CurrentUserId, cancellationToken);
        Preferences = await qualificationsService.GetPreferencesAsync(CurrentUserId, cancellationToken) is { } preferences
            ? new SaveTalentPreferencesRequest
            {
                DesiredWorkSchedule = preferences.DesiredWorkSchedule,
                DesiredWorkModality = preferences.DesiredWorkModality
            }
            : new SaveTalentPreferencesRequest();
        LanguageSelections = LanguageCatalog
            .Select(language =>
            {
                var selected = Languages.SingleOrDefault(item => item.Id == language.Id);
                return new TalentLanguageSelection
                {
                    LanguageId = language.Id,
                    ProficiencyLevel = selected?.ProficiencyLevel ?? string.Empty
                };
            })
            .ToList();
        if (populateInput && Profile is not null)
        {
            Input = new SaveTalentProfileRequest
            {
                NombreCompleto = Profile.NombreCompleto,
                Rut = ChileanNationalId.Format(Profile.Rut),
                Telefono = Profile.Telefono,
                Resumen = Profile.Resumen,
                DisabilityProgramOptIn = Profile.DisabilityProgramOptIn
            };
        }
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
