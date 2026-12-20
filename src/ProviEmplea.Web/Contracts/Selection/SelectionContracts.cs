using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ProviEmplea.Web.Contracts.Talent;

namespace ProviEmplea.Web.Contracts.Selection;

public sealed class CreateRecruitmentRequest
{
    [JsonPropertyName("id_talento")]
    [Required(ErrorMessage = "Debes seleccionar un perfil de talento.")]
    public Guid IdTalento { get; init; }
}

public sealed class UpdateRecruitmentRequest
{
    [JsonPropertyName("estado")]
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^(Solicitado|Contactado|Entrevista|Seleccionado|No seleccionado|Cerrado)$",
        ErrorMessage = "El estado de seguimiento no es válido.")]
    public string Estado { get; init; } = string.Empty;

    [JsonPropertyName("notas_internas")]
    [MaxLength(4000, ErrorMessage = "Las notas no pueden superar los 4000 caracteres.")]
    public string? NotasInternas { get; init; }
}

public sealed record BlindTalentResponse(
    [property: JsonPropertyName("id_talento")] Guid IdTalento,
    [property: JsonPropertyName("educacion")] IReadOnlyList<BlindEducationResponse> Educacion,
    [property: JsonPropertyName("perfeccionamiento")] IReadOnlyList<BlindTrainingResponse> Perfeccionamiento,
    [property: JsonPropertyName("experiencia")] IReadOnlyList<BlindWorkExperienceResponse> Experiencia,
    [property: JsonPropertyName("competencias")] IReadOnlyList<TalentCompetencyResponse> Competencias,
    [property: JsonPropertyName("idiomas")] IReadOnlyList<TalentLanguageResponse> Idiomas,
    [property: JsonPropertyName("jornada_deseada")] string? JornadaDeseada,
    [property: JsonPropertyName("modalidad_deseada")] string? ModalidadDeseada,
    [property: JsonPropertyName("solicitud_activa")] bool SolicitudActiva);

public sealed record BlindEducationResponse(
    [property: JsonPropertyName("nivel_educacional")] string NivelEducacional,
    [property: JsonPropertyName("carrera")] string? Carrera,
    [property: JsonPropertyName("institucion")] string? Institucion,
    [property: JsonPropertyName("fecha_terminacion")] DateTime? FechaTerminacion);

public sealed record BlindTrainingResponse(
    [property: JsonPropertyName("nombre_curso")] string NombreCurso,
    [property: JsonPropertyName("institucion")] string? Institucion,
    [property: JsonPropertyName("anio_certificacion")] int? AnioCertificacion);

public sealed record BlindWorkExperienceResponse(
    [property: JsonPropertyName("lugar_trabajo")] string LugarTrabajo,
    [property: JsonPropertyName("cargo")] string Cargo,
    [property: JsonPropertyName("fecha_inicio")] DateTime? FechaInicio,
    [property: JsonPropertyName("fecha_fin")] DateTime? FechaFin);

public sealed record RecruitmentRequestResponse(
    [property: JsonPropertyName("id_solicitud")] Guid IdSolicitud,
    [property: JsonPropertyName("id_talento")] Guid IdTalento,
    [property: JsonPropertyName("empresa")] string Empresa,
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("fecha_solicitud")] DateTime FechaSolicitud,
    [property: JsonPropertyName("fecha_actualizacion")] DateTime FechaActualizacion,
    [property: JsonPropertyName("historial")] IReadOnlyList<RecruitmentStatusHistoryResponse> Historial);

public sealed record AdminRecruitmentRequestResponse(
    [property: JsonPropertyName("id_solicitud")] Guid IdSolicitud,
    [property: JsonPropertyName("id_talento")] Guid IdTalento,
    [property: JsonPropertyName("empresa")] string Empresa,
    [property: JsonPropertyName("rut_empresa")] string RutEmpresa,
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("notas_internas")] string? NotasInternas,
    [property: JsonPropertyName("fecha_solicitud")] DateTime FechaSolicitud,
    [property: JsonPropertyName("fecha_actualizacion")] DateTime FechaActualizacion,
    [property: JsonPropertyName("historial")] IReadOnlyList<AdminRecruitmentHistoryResponse> Historial,
    [property: JsonPropertyName("estados_permitidos")] IReadOnlyList<string> EstadosPermitidos);

public sealed record RecruitmentStatusHistoryResponse(
    [property: JsonPropertyName("evento")] string Evento,
    [property: JsonPropertyName("estado_anterior")] string? EstadoAnterior,
    [property: JsonPropertyName("estado_nuevo")] string EstadoNuevo,
    [property: JsonPropertyName("fecha")] DateTime Fecha);

public sealed record AdminRecruitmentHistoryResponse(
    [property: JsonPropertyName("evento")] string Evento,
    [property: JsonPropertyName("estado_anterior")] string? EstadoAnterior,
    [property: JsonPropertyName("estado_nuevo")] string EstadoNuevo,
    [property: JsonPropertyName("nota_interna")] string? NotaInterna,
    [property: JsonPropertyName("actor")] string? Actor,
    [property: JsonPropertyName("fecha")] DateTime Fecha);
