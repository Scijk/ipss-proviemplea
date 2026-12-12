using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProviEmplea.Web.Contracts.Auth;

public sealed class RegisterCompanyRequest
{
    [JsonPropertyName("correo")]
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    [MaxLength(255, ErrorMessage = "El correo electrónico no puede superar los 255 caracteres.")]
    public string Correo { get; init; } = string.Empty;

    [JsonPropertyName("password")]
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [MaxLength(128, ErrorMessage = "La contraseña no puede superar los 128 caracteres.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "La contraseña debe tener una mayúscula, una minúscula y un número.")]
    public string Password { get; init; } = string.Empty;

    [JsonPropertyName("rut_empresa")]
    [Required(ErrorMessage = "El RUT de la empresa es obligatorio.")]
    [MaxLength(20, ErrorMessage = "El RUT de la empresa no puede superar los 20 caracteres.")]
    public string RutEmpresa { get; init; } = string.Empty;

    [JsonPropertyName("nombre_empresa")]
    [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
    [MinLength(3, ErrorMessage = "El nombre de la empresa debe tener al menos 3 caracteres.")]
    [MaxLength(255, ErrorMessage = "El nombre de la empresa no puede superar los 255 caracteres.")]
    public string NombreEmpresa { get; init; } = string.Empty;

    [JsonPropertyName("id_rubro")]
    [Required(ErrorMessage = "Selecciona un rubro.")]
    [Range(1, int.MaxValue, ErrorMessage = "El rubro seleccionado no es válido.")]
    public int IdRubro { get; init; }

    [JsonPropertyName("id_tipo_empresa")]
    [Required(ErrorMessage = "Selecciona un tipo de empresa.")]
    [Range(1, int.MaxValue, ErrorMessage = "El tipo de empresa seleccionado no es válido.")]
    public int IdTipoEmpresa { get; init; }

    [JsonPropertyName("nombre_contacto")]
    [MaxLength(255, ErrorMessage = "El nombre de contacto no puede superar los 255 caracteres.")]
    public string? NombreContacto { get; init; }

    [JsonPropertyName("telefono_contacto")]
    [Required(ErrorMessage = "El teléfono de contacto es obligatorio.")]
    [RegularExpression(@"^\+?[0-9\s().-]{8,20}$", ErrorMessage = "Ingresa un número de teléfono válido.")]
    public string TelefonoContacto { get; init; } = string.Empty;

    [JsonPropertyName("nombres_contacto")]
    [Required, MinLength(2), MaxLength(100)]
    [RegularExpression(@"^[\p{L}\s'-]+$", ErrorMessage = "Ingresa nombres válidos.")]
    public string NombresContacto { get; init; } = string.Empty;

    [JsonPropertyName("apellidos_contacto")]
    [Required, MinLength(2), MaxLength(100)]
    [RegularExpression(@"^[\p{L}\s'-]+$", ErrorMessage = "Ingresa apellidos válidos.")]
    public string ApellidosContacto { get; init; } = string.Empty;

    [JsonPropertyName("cargo_contacto")]
    [Required, MinLength(2), MaxLength(150)]
    public string CargoContacto { get; init; } = string.Empty;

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

    [JsonPropertyName("descripcion")]
    [MaxLength(2000)]
    public string? Descripcion { get; init; }

    [JsonPropertyName("acepta_terminos")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "Debes aceptar los términos y la política de privacidad.")]
    public bool AceptaTerminos { get; init; }
}
