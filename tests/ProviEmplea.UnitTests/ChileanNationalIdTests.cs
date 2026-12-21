using ProviEmplea.Web.Services;
using Xunit;

namespace ProviEmplea.UnitTests;

public sealed class ChileanNationalIdTests
{
    [Theory]
    [InlineData("12.345.678-5", "123456785")]
    [InlineData("7.000.013-k", "7000013K")]
    [InlineData(" 11 111 111-1 ", "111111111")]
    public void NormalizeAndValidate_AcceptsValidRut(string value, string expected)
    {
        Assert.Equal(expected, ChileanNationalId.NormalizeAndValidate(value));
    }

    [Theory]
    [InlineData("12.345.678-9")]
    [InlineData("123")]
    [InlineData("abcdefgh")]
    public void NormalizeAndValidate_RejectsInvalidRut(string value)
    {
        Assert.Null(ChileanNationalId.NormalizeAndValidate(value));
    }

    [Theory]
    [InlineData("111111113")]
    [InlineData("222222226")]
    [InlineData("760864287")]
    [InlineData("760864295")]
    public void NormalizeAndValidate_RejectsCurrentInvalidFixtureCandidates(string value)
    {
        Assert.Null(ChileanNationalId.NormalizeAndValidate(value));
    }

    [Theory]
    [InlineData("123456785", "12.345.678-5")]
    [InlineData("7617343k", "7.617.343-K")]
    public void Format_FormatsSyntacticallyValidRut(string value, string expected)
    {
        Assert.Equal(expected, ChileanNationalId.Format(value));
    }

    [Fact]
    public void Format_LeavesInvalidValueUnchanged()
    {
        Assert.Equal("sin-rut", ChileanNationalId.Format("sin-rut"));
    }
}
