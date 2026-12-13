using System.Globalization;
using Dastan.Auth.Authentication.Contracts.Routing;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Routing;

public sealed class AuthenticationEntryPointIdTests
{
    private const string ExpectedParameterName = "value";

    [Theory]
    [InlineData("a")]
    [InlineData("personnel.employee-sign-in")]
    [InlineData("a1.b2")]
    [InlineData("company.custom")]
    [InlineData("a--b")]
    public void AcceptsExistingGrammar(string value) =>
        Assert.Equal(value, new AuthenticationEntryPointId(value).Value);

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("OIDC")]
    [InlineData("a..b")]
    [InlineData("a-.b")]
    [InlineData("a.-b")]
    [InlineData("a-")]
    [InlineData("a.1b")]
    [InlineData("a ")]
    [InlineData("a_b")]
    [InlineData("محلی")]
    [InlineData("a۱")]
    [InlineData("a\u202E")]
    [InlineData("a\n")]
    [InlineData(".a")]
    [InlineData("a.")]
    public void RejectsInvalidGrammar(string value) =>
        Assert.Throws<ArgumentException>(ExpectedParameterName, () => new AuthenticationEntryPointId(value));

    [Fact]
    public void RejectsNull() =>
        Assert.Throws<ArgumentNullException>(ExpectedParameterName, () => new AuthenticationEntryPointId(null!));

    [Fact]
    public void PreservesPublicLengthBoundary()
    {
        Assert.Equal(128, AuthenticationEntryPointId.MaxLength);
        var valid = new string('a', 128);
        Assert.Equal(valid, new AuthenticationEntryPointId(valid).Value);
        Assert.Throws<ArgumentException>(ExpectedParameterName, () => new AuthenticationEntryPointId(valid + "a"));
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("fa-IR")]
    [InlineData("tr-TR")]
    public void IdentityIsCultureIndependent(string cultureName)
    {
        var expected = new AuthenticationEntryPointId("personnel.employee-sign-in");
        var previous = CultureInfo.CurrentCulture;
        var previousUi = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);
            var actual = new AuthenticationEntryPointId(expected.Value);
            Assert.Equal(expected, actual);
            Assert.Equal(expected.GetHashCode(), actual.GetHashCode());
            Assert.NotEqual(expected, new AuthenticationEntryPointId("personnel.partner-sign-in"));
            Assert.Throws<ArgumentException>(() => new AuthenticationEntryPointId("PERSONNEL"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
            CultureInfo.CurrentUICulture = previousUi;
        }
    }
}
