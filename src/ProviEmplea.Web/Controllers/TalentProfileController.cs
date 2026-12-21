using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProviEmplea.Web.Contracts;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Services;

namespace ProviEmplea.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Authorize(Roles = "talento")]
[Route("api/v1/talento")]
public sealed class TalentProfileController(
    TalentProfileService profileService,
    TalentQualificationsService qualificationsService,
    TalentDocumentService documentService) : ControllerBase
{
    [HttpGet("perfil")]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var profile = await profileService.GetProfileAsync(CurrentUserId, cancellationToken);
        return Ok(new ApiResponse<TalentProfileResponse?>(
            true,
            profile is null ? "Completa los datos básicos de tu perfil." : "Perfil obtenido.",
            profile));
    }

    [HttpPut("perfil")]
    public async Task<IActionResult> SaveProfile(
        [FromBody] SaveTalentProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await profileService.SaveProfileAsync(CurrentUserId, request, cancellationToken);
        if (result.Error is not null)
        {
            return BadRequest(new ApiResponse<object>(false, result.Error));
        }

        return Ok(new ApiResponse<TalentProfileResponse?>(true, "Perfil guardado.", result.Profile));
    }

    [HttpGet("experiencia")]
    public async Task<IActionResult> GetExperiences(CancellationToken cancellationToken)
    {
        var experiences = await profileService.GetWorkExperiencesAsync(CurrentUserId, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<WorkExperienceResponse>>(true, "Experiencia obtenida.", experiences));
    }

    [HttpPost("experiencia")]
    public async Task<IActionResult> AddExperience(
        [FromBody] SaveWorkExperienceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await profileService.AddWorkExperienceAsync(CurrentUserId, request, cancellationToken);
        if (result.Error is not null)
        {
            return BadRequest(new ApiResponse<object>(false, result.Error));
        }

        return StatusCode(StatusCodes.Status201Created,
            new ApiResponse<WorkExperienceResponse?>(true, "Experiencia agregada.", result.Experience));
    }

    [HttpPut("experiencia/{id:guid}")]
    public async Task<IActionResult> UpdateExperience(
        Guid id,
        [FromBody] SaveWorkExperienceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await profileService.UpdateWorkExperienceAsync(
            CurrentUserId,
            id,
            request,
            cancellationToken);
        if (result.Error == "Experiencia no encontrada.")
        {
            return NotFound(new ApiResponse<object>(false, result.Error));
        }

        return result.Error is not null
            ? BadRequest(new ApiResponse<object>(false, result.Error))
            : Ok(new ApiResponse<WorkExperienceResponse?>(true, "Experiencia actualizada.", result.Experience));
    }

    [HttpDelete("experiencia/{id:guid}")]
    public async Task<IActionResult> DeleteExperience(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await profileService.DeleteWorkExperienceAsync(CurrentUserId, id, cancellationToken);
        return deleted
            ? Ok(new ApiResponse<object>(true, "Experiencia eliminada."))
            : NotFound(new ApiResponse<object>(false, "Experiencia no encontrada."));
    }

    [HttpGet("educacion")]
    public async Task<IActionResult> GetEducation(CancellationToken cancellationToken)
    {
        var records = await qualificationsService.GetEducationAsync(CurrentUserId, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<TalentEducationResponse>>(true, "Antecedentes obtenidos.", records));
    }

    [HttpPost("educacion")]
    public async Task<IActionResult> AddEducation(
        [FromBody] SaveTalentEducationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await qualificationsService.SaveEducationAsync(
            CurrentUserId,
            null,
            request,
            cancellationToken);
        return result.Error is not null
            ? BadRequest(new ApiResponse<object>(false, result.Error))
            : StatusCode(StatusCodes.Status201Created,
                new ApiResponse<TalentEducationResponse?>(true, "Antecedente agregado.", result.Education));
    }

    [HttpPut("educacion/{id:guid}")]
    public async Task<IActionResult> UpdateEducation(
        Guid id,
        [FromBody] SaveTalentEducationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await qualificationsService.SaveEducationAsync(
            CurrentUserId,
            id,
            request,
            cancellationToken);
        if (result.Error == "Antecedente educacional no encontrado.")
        {
            return NotFound(new ApiResponse<object>(false, result.Error));
        }

        return result.Error is not null
            ? BadRequest(new ApiResponse<object>(false, result.Error))
            : Ok(new ApiResponse<TalentEducationResponse?>(true, "Antecedente actualizado.", result.Education));
    }

    [HttpDelete("educacion/{id:guid}")]
    public async Task<IActionResult> DeleteEducation(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await qualificationsService.DeleteEducationAsync(CurrentUserId, id, cancellationToken);
        return deleted
            ? Ok(new ApiResponse<object>(true, "Antecedente eliminado."))
            : NotFound(new ApiResponse<object>(false, "Antecedente educacional no encontrado."));
    }

    [HttpGet("perfeccionamiento")]
    public async Task<IActionResult> GetTraining(CancellationToken cancellationToken)
    {
        var records = await qualificationsService.GetTrainingAsync(CurrentUserId, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<TalentTrainingResponse>>(true, "Perfeccionamiento obtenido.", records));
    }

    [HttpPost("perfeccionamiento")]
    public async Task<IActionResult> AddTraining(
        [FromBody] SaveTalentTrainingRequest request,
        CancellationToken cancellationToken)
    {
        var result = await qualificationsService.SaveTrainingAsync(
            CurrentUserId,
            null,
            request,
            cancellationToken);
        return result.Error is not null
            ? BadRequest(new ApiResponse<object>(false, result.Error))
            : StatusCode(StatusCodes.Status201Created,
                new ApiResponse<TalentTrainingResponse?>(true, "Curso agregado.", result.Training));
    }

    [HttpPut("perfeccionamiento/{id:guid}")]
    public async Task<IActionResult> UpdateTraining(
        Guid id,
        [FromBody] SaveTalentTrainingRequest request,
        CancellationToken cancellationToken)
    {
        var result = await qualificationsService.SaveTrainingAsync(
            CurrentUserId,
            id,
            request,
            cancellationToken);
        if (result.Error == "Antecedente de perfeccionamiento no encontrado.")
        {
            return NotFound(new ApiResponse<object>(false, result.Error));
        }

        return result.Error is not null
            ? BadRequest(new ApiResponse<object>(false, result.Error))
            : Ok(new ApiResponse<TalentTrainingResponse?>(true, "Curso actualizado.", result.Training));
    }

    [HttpDelete("perfeccionamiento/{id:guid}")]
    public async Task<IActionResult> DeleteTraining(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await qualificationsService.DeleteTrainingAsync(CurrentUserId, id, cancellationToken);
        return deleted
            ? Ok(new ApiResponse<object>(true, "Curso eliminado."))
            : NotFound(new ApiResponse<object>(false, "Antecedente de perfeccionamiento no encontrado."));
    }

    [HttpGet("competencias")]
    public async Task<IActionResult> GetCompetencies(CancellationToken cancellationToken)
    {
        var ids = await qualificationsService.GetTalentCompetencyIdsAsync(CurrentUserId, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<int>>(true, "Competencias obtenidas.", ids));
    }

    [HttpPut("competencias")]
    public async Task<IActionResult> SaveCompetencies(
        [FromBody] SaveTalentCompetenciesRequest request,
        CancellationToken cancellationToken)
    {
        var error = await qualificationsService.SaveCompetenciesAsync(
            CurrentUserId,
            request.CompetencyIds,
            cancellationToken);
        return error is not null
            ? BadRequest(new ApiResponse<object>(false, error))
            : Ok(new ApiResponse<object>(true, "Competencias actualizadas."));
    }

    [HttpGet("idiomas")]
    public async Task<IActionResult> GetLanguages(CancellationToken cancellationToken)
    {
        var records = await qualificationsService.GetTalentLanguagesAsync(CurrentUserId, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<TalentLanguageResponse>>(true, "Idiomas obtenidos.", records));
    }

    [HttpPut("idiomas")]
    public async Task<IActionResult> SaveLanguages(
        [FromBody] SaveTalentLanguagesRequest request,
        CancellationToken cancellationToken)
    {
        var error = await qualificationsService.SaveLanguagesAsync(
            CurrentUserId,
            request.Languages,
            cancellationToken);
        return error is not null
            ? BadRequest(new ApiResponse<object>(false, error))
            : Ok(new ApiResponse<object>(true, "Idiomas actualizados."));
    }

    [HttpPut("preferencias")]
    public async Task<IActionResult> SavePreferences(
        [FromBody] SaveTalentPreferencesRequest request,
        CancellationToken cancellationToken)
    {
        var error = await qualificationsService.SavePreferencesAsync(CurrentUserId, request, cancellationToken);
        return error is not null
            ? BadRequest(new ApiResponse<object>(false, error))
            : Ok(new ApiResponse<object>(true, "Preferencias laborales guardadas."));
    }

    [HttpPost("certificado-residencia")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    public async Task<IActionResult> UploadProof(
        [FromForm(Name = "archivo")] IFormFile? file,
        CancellationToken cancellationToken)
    {
        var result = await documentService.UploadProofOfResidenceAsync(CurrentUserId, file, cancellationToken);
        if (result.Error is not null)
        {
            return BadRequest(new ApiResponse<object>(false, result.Error));
        }

        return StatusCode(StatusCodes.Status201Created,
            new ApiResponse<TalentDocumentResponse?>(true, "Certificado cargado.", result.Document));
    }

    [HttpGet("certificado-residencia")]
    public async Task<IActionResult> DownloadOwnProof(CancellationToken cancellationToken)
    {
        var document = await documentService.GetOwnedProofDocumentAsync(CurrentUserId, null, cancellationToken);
        return document is null
            ? NotFound(new ApiResponse<object>(false, "No se encontró el certificado cargado."))
            : PhysicalFile(
                document.FullPath!,
                "application/octet-stream",
                "certificado-residencia." + document.Extension);
    }

    [HttpPost("curriculum")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    public async Task<IActionResult> UploadResume(
        [FromForm(Name = "archivo")] IFormFile? file,
        CancellationToken cancellationToken)
    {
        var result = await documentService.UploadResumeAsync(CurrentUserId, file, cancellationToken);
        return result.Error is not null
            ? BadRequest(new ApiResponse<object>(false, result.Error))
            : StatusCode(StatusCodes.Status201Created,
                new ApiResponse<TalentDocumentResponse?>(true, "Currículum cargado.", result.Document));
    }

    [HttpGet("curriculum")]
    public async Task<IActionResult> DownloadOwnResume(CancellationToken cancellationToken)
    {
        var document = await documentService.GetOwnedResumeDocumentAsync(CurrentUserId, cancellationToken);
        if (document?.FullPath is null) return NotFound(new ApiResponse<object>(false, "No se encontró el currículum cargado."));
        Response.Headers.XContentTypeOptions = "nosniff";
        return PhysicalFile(document.FullPath, "application/pdf", "curriculum-vitae.pdf");
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
