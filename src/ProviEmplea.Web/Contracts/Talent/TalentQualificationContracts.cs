using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProviEmplea.Web.Contracts.Talent;

public sealed class SaveTalentEducationRequest
{
    [JsonPropertyName("nivel_educacional")]
    [Required(ErrorMessage = "El nivel educacional es obligatorio.")]
    [MaxLength(100)]
    public string EducationLevel { get; init; } = string.Empty;

    [JsonPropertyName("carrera")]
    [MaxLength(150)]
    public string? Career { get; init; }

    [JsonPropertyName("institucion")]
    [MaxLength(150)]
    public string? Institution { get; init; }

    [JsonPropertyName("fecha_terminacion")]
    public DateTime? CompletionDate { get; init; }
}

public sealed record TalentEducationResponse(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("nivel_educacional")] string EducationLevel,
    [property: JsonPropertyName("carrera")] string? Career,
    [property: JsonPropertyName("institucion")] string? Institution,
    [property: JsonPropertyName("fecha_terminacion")] DateTime? CompletionDate);

public sealed class SaveTalentTrainingRequest
{
    [JsonPropertyName("nombre_curso")]
    [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
    [MaxLength(200)]
    public string CourseName { get; init; } = string.Empty;

    [JsonPropertyName("institucion")]
    [MaxLength(150)]
    public string? Institution { get; init; }

    [JsonPropertyName("anio_certificacion")]
    [Range(1000, 9999, ErrorMessage = "Ingresa un año de certificación válido.")]
    public int? CertificationYear { get; init; }
}

public sealed record TalentTrainingResponse(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("nombre_curso")] string CourseName,
    [property: JsonPropertyName("institucion")] string? Institution,
    [property: JsonPropertyName("anio_certificacion")] int? CertificationYear);

public sealed record TalentCompetencyResponse(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("nombre")] string Name);

public sealed record TalentLanguageResponse(
    [property: JsonPropertyName("id_idioma")] int Id,
    [property: JsonPropertyName("nombre")] string Name,
    [property: JsonPropertyName("nivel")] string? ProficiencyLevel);

public sealed class SaveTalentLanguagesRequest
{
    [JsonPropertyName("idiomas")]
    public IReadOnlyList<TalentLanguageSelection> Languages { get; init; } = [];
}

public sealed class TalentLanguageSelection
{
    [JsonPropertyName("id_idioma")]
    [Range(1, int.MaxValue)]
    public int LanguageId { get; init; }

    [JsonPropertyName("nivel")]
    [Required]
    public string ProficiencyLevel { get; init; } = string.Empty;
}

public sealed class SaveTalentCompetenciesRequest
{
    [JsonPropertyName("competencias")]
    public IReadOnlyList<int> CompetencyIds { get; init; } = [];
}

public sealed class SaveTalentPreferencesRequest
{
    [JsonPropertyName("jornada_deseada")]
    [MaxLength(30)]
    public string? DesiredWorkSchedule { get; init; }

    [JsonPropertyName("modalidad_deseada")]
    [MaxLength(30)]
    public string? DesiredWorkModality { get; init; }
}

public sealed record TalentPreferencesResponse(
    [property: JsonPropertyName("jornada_deseada")] string? DesiredWorkSchedule,
    [property: JsonPropertyName("modalidad_deseada")] string? DesiredWorkModality);
