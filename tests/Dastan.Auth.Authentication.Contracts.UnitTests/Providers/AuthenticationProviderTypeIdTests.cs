using System.Globalization;
using Dastan.Auth.Authentication.Contracts.Providers;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Providers;

public sealed class AuthenticationProviderTypeIdTests
{
    [Theory]
    [InlineData("local")]
    [InlineData("oidc")]
    [InlineData("company.custom-auth")]
    [InlineData("a1.b2")]
    [InlineData("company.unregistered")]
    public void AcceptsValidIdentifiers(string value) =>
        Assert.Equal(value, new AuthenticationProviderTypeId(value).Value);

    [Fact]
    public void RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderTypeId(null!));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("OIDC")]
    [InlineData("1local")]
    [InlineData(".local")]
    [InlineData("local.")]
    [InlineData("a..b")]
    [InlineData("a.1b")]
    [InlineData("a-.b")]
    [InlineData("a.-b")]
    [InlineData("a-")]
    [InlineData("a/b")]
    [InlineData("a_b")]
    [InlineData("a b")]
    [InlineData("oidc ")]
    [InlineData("a\n")]
    [InlineData("محلی")]
    [InlineData("a۱")]
    [InlineData("a\u202E")]
    public void RejectsInvalidIdentifiers(string value) =>
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderTypeId(value));

    [Fact]
    public void EnforcesMaximumLength()
    {
        var boundary = new string('a', 128);
        Assert.Equal(boundary, new AuthenticationProviderTypeId(boundary).Value);
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderTypeId(boundary + "a"));
    }

    [Theory]
    [InlineData("fa-IR")]
    [InlineData("en-US")]
    [InlineData("tr-TR")]
    public void EqualityAndValidationAreCultureIndependent(string cultureName)
    {
        var expected = new AuthenticationProviderTypeId("oidc");
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);
            var actual = new AuthenticationProviderTypeId("oidc");
            Assert.Equal(expected, actual);
            Assert.Equal(expected.GetHashCode(), actual.GetHashCode());
            Assert.NotEqual(expected, new AuthenticationProviderTypeId("local"));
            Assert.Throws<ArgumentException>(() => new AuthenticationProviderTypeId("OIDC"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }
}
