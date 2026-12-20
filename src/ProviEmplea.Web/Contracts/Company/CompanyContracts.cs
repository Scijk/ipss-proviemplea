using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProviEmplea.Web.Contracts.Company;

public sealed class UpdateCompanyProfileRequest
{
    [JsonPropertyName("nombre_empresa")]
    [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
    [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres.")]
    [MaxLength(255, ErrorMessage = "El nombre no puede superar los 255 caracteres.")]
    public string NombreEmpresa { get; init; } = string.Empty;

    [JsonPropertyName("presentacion")]
    [MaxLength(2000, ErrorMessage = "La presentación no puede superar los 2000 caracteres.")]
    public string? Presentacion { get; init; }

    [JsonPropertyName("beneficios")]
    [MaxLength(2000, ErrorMessage = "Los beneficios no pueden superar los 2000 caracteres.")]
    public string? Beneficios { get; init; }

    [JsonPropertyName("nombre_contacto")]
    [MaxLength(255, ErrorMessage = "El nombre de contacto no puede superar los 255 caracteres.")]
    public string? NombreContacto { get; init; }

    [JsonPropertyName("telefono_contacto")]
    [Required(ErrorMessage = "El teléfono de contacto es obligatorio.")]
    [RegularExpression(@"^\+?[0-9\s().-]{8,20}$", ErrorMessage = "Ingresa un número de teléfono válido.")]
    public string TelefonoContacto { get; init; } = string.Empty;

    [JsonPropertyName("direccion")]
    [Required, MaxLength(255)]
    public string Direccion { get; init; } = string.Empty;

    [JsonPropertyName("id_comuna")]
    [Range(1, int.MaxValue)]
    public int IdComuna { get; init; }

    [JsonPropertyName("telefono_empresa")]
    [Required, RegularExpression(@"^\+?[0-9\s().-]{8,20}$")]
    public string TelefonoEmpresa { get; init; } = string.Empty;

    [JsonPropertyName("sitio_web")]
    [Url, MaxLength(255)]
    public string? SitioWeb { get; init; }

    [JsonPropertyName("id_rubro")]
    [Range(1, int.MaxValue)]
    public int IdRubro { get; init; }

    [JsonPropertyName("id_tipo_empresa")]
    [Range(1, int.MaxValue)]
    public int IdTipoEmpresa { get; init; }

    [JsonPropertyName("nombres_contacto")]
    [Required, MaxLength(100)]
    public string NombresContacto { get; init; } = string.Empty;

    [JsonPropertyName("apellidos_contacto")]
    [Required, MaxLength(100)]
    public string ApellidosContacto { get; init; } = string.Empty;

    [JsonPropertyName("cargo_contacto")]
    [Required, MaxLength(150)]
    public string CargoContacto { get; init; } = string.Empty;
}

public sealed record CompanyProfileResponse(
    [property: JsonPropertyName("id_empresa")] Guid IdEmpresa,
    [property: JsonPropertyName("rut_empresa")] string RutEmpresa,
    [property: JsonPropertyName("nombre_empresa")] string NombreEmpresa,
    [property: JsonPropertyName("presentacion")] string? Presentacion,
    [property: JsonPropertyName("beneficios")] string? Beneficios,
    [property: JsonPropertyName("correo_contacto")] string CorreoContacto,
    [property: JsonPropertyName("nombre_contacto")] string NombreContacto,
    [property: JsonPropertyName("telefono_contacto")] string? TelefonoContacto,
    [property: JsonPropertyName("id_rubro")] int IdRubro,
    [property: JsonPropertyName("id_tipo_empresa")] int IdTipoEmpresa,
    [property: JsonPropertyName("rubro")] string Rubro,
    [property: JsonPropertyName("tipo_empresa")] string TipoEmpresa,
    [property: JsonPropertyName("direccion")] string? Direccion,
    [property: JsonPropertyName("id_comuna")] int? IdComuna,
    [property: JsonPropertyName("comuna")] string? Comuna,
    [property: JsonPropertyName("telefono_empresa")] string? TelefonoEmpresa,
    [property: JsonPropertyName("sitio_web")] string? SitioWeb,
    [property: JsonPropertyName("nombres_contacto")] string? NombresContacto,
    [property: JsonPropertyName("apellidos_contacto")] string? ApellidosContacto,
    [property: JsonPropertyName("cargo_contacto")] string? CargoContacto,
    [property: JsonPropertyName("estado_validacion")] string EstadoValidacion);

public sealed record CompanyValidationResponse(
    Guid CompanyId,
    string Name,
    string TaxId,
    string Email,
    string MunicipalityStatus,
    int ResubmissionCount,
    string? Reason,
    string? Comment,
    DateTime? ValidatedAt);

public sealed record CompanyReviewResponse(
    Guid CompanyId,
    string Name,
    string TaxId,
    string Email,
    string? ContactName,
    string? ContactPhone,
    string Industry,
    string CompanyType,
    string? Address,
    string? Commune,
    string? Phone,
    string? Website,
    string? Presentation,
    int IdRubro,
    int IdTipoEmpresa,
    string MunicipalityStatus,
    int ResubmissionCount,
    string? Reason,
    string? Comment,
    DateTime SubmittedAt,
    [property: JsonIgnore] Guid? AssignedStaffUserId,
    [property: JsonIgnore] DateTime? AssignedAt,
    [property: JsonIgnore] string? AssignedStaffEmail);
