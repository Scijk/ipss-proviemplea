namespace ProviEmplea.Web.Configuration;

/// <summary>
/// Textos del registro de talento que dependen de definiciones de la OMIL.
/// Se configuran en appsettings (sección "RegistroTalento") para cambiarlos sin tocar código.
/// </summary>
public sealed class TalentRegistrationSettings
{
    public const string SectionName = "RegistroTalento";

    /// <summary>Antigüedad máxima aceptada del certificado, por ejemplo "3 meses".</summary>
    public string CertificateMaxAge { get; set; } = "[X meses — por confirmar con la OMIL]";

    /// <summary>Plazo de revisión que se informa al vecino, por ejemplo "48 horas hábiles".</summary>
    public string ValidationTime { get; set; } = "[48 horas hábiles — por confirmar]";

    /// <summary>Enlace al trámite municipal en línea del certificado, si existe.</summary>
    public string? MunicipalCertificateUrl { get; set; }

    /// <summary>Edad mínima para registrarse. Los programas de empleo exigen mayoría de edad.</summary>
    public int MinimumAge { get; set; } = 18;
}
