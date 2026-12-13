using System.Globalization;
using Dastan.Auth.Authentication.Contracts.Evidence;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Evidence;

public sealed class AuthenticationMethodIdTests
{
    private const string ExpectedParameterName = "value";

    [Theory]
    [InlineData("a")]
    [InlineData("test.password")]
    [InlineData("a1.b2")]
    [InlineData("company.custom")]
    [InlineData("a--b")]
    public void AcceptsExistingGrammar(string value) =>
        Assert.Equal(value, new AuthenticationMethodId(value).Value);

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
        Assert.Throws<ArgumentException>(ExpectedParameterName, () => new AuthenticationMethodId(value));

    [Fact]
    public void RejectsNull() =>
        Assert.Throws<ArgumentNullException>(ExpectedParameterName, () => new AuthenticationMethodId(null!));

    [Fact]
    public void PreservesPublicLengthBoundary()
    {
        Assert.Equal(128, AuthenticationMethodId.MaxLength);
        var valid = new string('a', 128);
        Assert.Equal(valid, new AuthenticationMethodId(valid).Value);
        Assert.Throws<ArgumentException>(ExpectedParameterName, () => new AuthenticationMethodId(valid + "a"));
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("fa-IR")]
    [InlineData("tr-TR")]
    public void IdentityIsCultureIndependent(string cultureName)
    {
        var expected = new AuthenticationMethodId("test.password");
        var previous = CultureInfo.CurrentCulture;
        var previousUi = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);
            var actual = new AuthenticationMethodId(expected.Value);
            Assert.Equal(expected, actual);
            Assert.Equal(expected.GetHashCode(), actual.GetHashCode());
            Assert.NotEqual(expected, new AuthenticationMethodId("test.security-key"));
            Assert.Throws<ArgumentException>(() => new AuthenticationMethodId("PASSWORD"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
            CultureInfo.CurrentUICulture = previousUi;
        }
    }
}
