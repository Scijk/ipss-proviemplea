using System.Text.Json.Serialization;

namespace ProviEmplea.Web.Contracts.Auth;

public sealed record AuthenticatedUser(
    [property: JsonPropertyName("id_usuario")] Guid IdUsuario,
    [property: JsonPropertyName("correo")] string Correo,
    [property: JsonPropertyName("id_rol")] int IdRol,
    [property: JsonPropertyName("estado_validacion")] string EstadoValidacion,
    [property: JsonPropertyName("estado_validacion_municipal")] string? EstadoValidacionMunicipal = null);

public sealed record LoginData(
    [property: JsonPropertyName("token")] string Token,
    [property: JsonPropertyName("usuario")] AuthenticatedUser Usuario);

public sealed record LoginAttempt(
    AuthenticatedUser User,
    bool CanAccess,
    CompanyLoginStatus? CompanyStatus);

public sealed record CompanyLoginStatus(
    [property: JsonPropertyName("estado")] string Status,
    [property: JsonPropertyName("empresa")] string CompanyName,
    [property: JsonPropertyName("motivo")] string? Reason,
    [property: JsonPropertyName("comentario")] string? Comment,
    [property: JsonPropertyName("fecha_actualizacion")] DateTime? UpdatedAt);

public sealed record RegisteredUser(
    [property: JsonPropertyName("id_usuario")] Guid IdUsuario,
    [property: JsonPropertyName("correo")] string Correo,
    [property: JsonPropertyName("estado_validacion")] string EstadoValidacion,
    [property: JsonPropertyName("estado_validacion_municipal")] string? EstadoValidacionMunicipal = null);
