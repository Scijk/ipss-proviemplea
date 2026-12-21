using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using ProviEmplea.Web.Contracts.Admin;
using ProviEmplea.Web.Contracts.Auth;
using ProviEmplea.Web.Contracts.Selection;
using ProviEmplea.Web.Contracts.Talent;
using Xunit;

namespace ProviEmplea.UnitTests;

public sealed class BusinessContractTests
{
    [Theory]
    [InlineData("Solicitado", true)]
    [InlineData("Contactado", true)]
    [InlineData("Entrevista", true)]
    [InlineData("Seleccionado", true)]
    [InlineData("No seleccionado", true)]
    [InlineData("Cerrado", true)]
    [InlineData("Pendiente", false)]
    [InlineData("contactado", false)]
    public void RecruitmentStatus_ValidationAcceptsOnlyPublishedStates(
        string status,
        bool expected)
    {
        var request = new UpdateRecruitmentRequest { Estado = status };

        Assert.Equal(expected, IsValid(request));
    }

    [Theory]
    [InlineData("Pendiente", true)]
    [InlineData("Aprobado", true)]
    [InlineData("Rechazado", true)]
    [InlineData("Requiere contacto", false)]
    [InlineData("aprobado", false)]
    public void MunicipalValidationStatus_AcceptsOnlyPublishedStates(
        string status,
        bool expected)
    {
        var request = new UpdateValidationStatusRequest { EstadoValidacion = status };

        Assert.Equal(expected, IsValid(request));
    }

    [Fact]
    public void TalentAndRecruitmentContracts_EnforceTextLimitsAtBoundary()
    {
        Assert.True(IsValid(new SaveTalentPreferencesRequest
        {
            DesiredWorkSchedule = new string('a', 30),
            DesiredWorkModality = new string('b', 30)
        }));
        Assert.False(IsValid(new SaveTalentPreferencesRequest
        {
            DesiredWorkSchedule = new string('a', 31)
        }));
        Assert.True(IsValid(new UpdateRecruitmentRequest
        {
            Estado = "Contactado",
            NotasInternas = new string('a', 4000)
        }));
        Assert.False(IsValid(new UpdateRecruitmentRequest
        {
            Estado = "Contactado",
            NotasInternas = new string('a', 4001)
        }));
    }

    [Fact]
    public void CompanyRegistration_RequiresTermsAndValidContactData()
    {
        Assert.True(IsValid(CreateCompanyRegistration()));
        Assert.False(IsValid(CreateCompanyRegistration(acceptedTerms: false)));
        Assert.False(IsValid(CreateCompanyRegistration(email: "correo-invalido")));
        Assert.False(IsValid(CreateCompanyRegistration(contactPhone: "123")));
        Assert.False(IsValid(CreateCompanyRegistration(firstNames: "1234")));
    }

    [Fact]
    public void BlindTalentResponse_SerializesOnlyPublishedInformation()
    {
        var response = new BlindTalentResponse(
            Guid.NewGuid(),
            [new BlindEducationResponse("Universitaria", "Ingeniería", "Institución", new DateTime(2024, 1, 1))],
            [new BlindTrainingResponse("Curso", "Institución", 2025)],
            [new BlindWorkExperienceResponse("Empresa", "Cargo", new DateTime(2023, 1, 1), null)],
            [new TalentCompetencyResponse(1, "SQL")],
            [new TalentLanguageResponse(1, "Inglés", "Avanzado")],
            "completa",
            "remoto",
            false);

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(response));
        var root = document.RootElement;

        Assert.Equal(
            [
                "competencias",
                "educacion",
                "experiencia",
                "id_talento",
                "idiomas",
                "jornada_deseada",
                "modalidad_deseada",
                "perfeccionamiento",
                "solicitud_activa"
            ],
            root.EnumerateObject().Select(property => property.Name).Order().ToArray());
        Assert.Equal(
            ["carrera", "fecha_terminacion", "institucion", "nivel_educacional"],
            root.GetProperty("educacion")[0]
                .EnumerateObject().Select(property => property.Name).Order().ToArray());
        Assert.Equal(
            ["anio_certificacion", "institucion", "nombre_curso"],
            root.GetProperty("perfeccionamiento")[0]
                .EnumerateObject().Select(property => property.Name).Order().ToArray());
        Assert.Equal(
            ["cargo", "fecha_fin", "fecha_inicio", "lugar_trabajo"],
            root.GetProperty("experiencia")[0]
                .EnumerateObject().Select(property => property.Name).Order().ToArray());
        Assert.Equal(
            ["id", "nombre"],
            root.GetProperty("competencias")[0]
                .EnumerateObject().Select(property => property.Name).Order().ToArray());
        Assert.Equal(
            ["id_idioma", "nivel", "nombre"],
            root.GetProperty("idiomas")[0]
                .EnumerateObject().Select(property => property.Name).Order().ToArray());
    }

    private static bool IsValid(object instance) => Validator.TryValidateObject(
        instance,
        new ValidationContext(instance),
        [],
        validateAllProperties: true);

    private static RegisterCompanyRequest CreateCompanyRegistration(
        bool acceptedTerms = true,
        string email = "empresa@example.invalid",
        string contactPhone = "+56912345678",
        string firstNames = "Ana") =>
        new()
        {
            Correo = email,
            Password = "QaTemporal2026",
            RutEmpresa = "123456785",
            NombreEmpresa = "Empresa QA",
            IdRubro = 1,
            IdTipoEmpresa = 1,
            TelefonoContacto = contactPhone,
            NombresContacto = firstNames,
            ApellidosContacto = "Pérez",
            CargoContacto = "Representante",
            Direccion = "Dirección QA 123",
            IdComuna = 1,
            TelefonoEmpresa = "+56221234567",
            AceptaTerminos = acceptedTerms
        };
}
