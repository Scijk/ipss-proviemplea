using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using ProviEmplea.Web.Data;
using ProviEmplea.Web.Contracts.Talent;
using ProviEmplea.Web.Services;
using Xunit;

namespace ProviEmplea.UnitTests;

public sealed class ProfileSecurityTests
{
    [Theory]
    [InlineData("16.987.596-0", "169875960")]
    [InlineData("12.345.678-5", "123456785")]
    public void RutValidator_NormalizesValidRut(string input, string expected)
    {
        Assert.Equal(expected, ChileanNationalId.NormalizeAndValidate(input));
    }

    [Theory]
    [InlineData("16.987.596-1")]
    [InlineData("1234")]
    [InlineData("12.345.678-X")]
    public void RutValidator_RejectsInvalidRut(string input)
    {
        Assert.Null(ChileanNationalId.NormalizeAndValidate(input));
    }

    [Theory]
    [InlineData("169875960", "16.987.596-0")]
    [InlineData("123456785", "12.345.678-5")]
    public void RutFormatter_ReturnsChileanDisplayFormat(string input, string expected)
    {
        Assert.Equal(expected, ChileanNationalId.Format(input));
    }

    [Fact]
    public void ProfileRequest_RequiresIdentityAndContactFields()
    {
        var request = new SaveTalentProfileRequest();
        var errors = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.False(valid);
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SaveTalentProfileRequest.NombreCompleto)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SaveTalentProfileRequest.Rut)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SaveTalentProfileRequest.Telefono)));
    }

    [Fact]
    public void ProfileRequest_RejectsInvalidPhone()
    {
        var request = new SaveTalentProfileRequest
        {
            NombreCompleto = "Persona de prueba",
            Rut = "16.987.596-0",
            Telefono = "teléfono"
        };
        var errors = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.False(valid);
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SaveTalentProfileRequest.Telefono)));
    }

    [Theory]
    [InlineData("curriculum.jpg", "image/jpeg")]
    [InlineData("curriculum.docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
    public async Task ResumeUpload_RejectsNonPdfFiles(string fileName, string contentType)
    {
        var db = new ProviEmpleaDbContext(new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<ProviEmpleaDbContext>().Options);
        var environment = new TestWebHostEnvironment();
        var service = new TalentDocumentService(db, new ConfigurationBuilder().Build(), environment);
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("not a pdf"));
        var file = new FormFile(stream, 0, stream.Length, "archivo", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };

        var result = await service.UploadResumeAsync(Guid.NewGuid(), file, CancellationToken.None);

        Assert.Null(result.Document);
        Assert.Equal("Formato no permitido. El currículum debe estar en PDF.", result.Error);
    }

    private sealed class TestWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "UnitTests";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = Path.GetTempPath();
        public string EnvironmentName { get; set; } = "Testing";
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}



