using System.Globalization;
using Dastan.Auth.Authentication.Contracts.Capabilities;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Capabilities;

public sealed class AuthenticationCapabilityIdTests
{
    [Theory]
    [InlineData("local")]
    [InlineData("oidc")]
    [InlineData("company.custom-auth")]
    [InlineData("a1.b2")]
    [InlineData("company.unregistered")]
    public void AcceptsValidIdentifiers(string value) =>
        Assert.Equal(value, new AuthenticationCapabilityId(value).Value);

    [Fact]
    public void RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new AuthenticationCapabilityId(null!));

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
        Assert.Throws<ArgumentException>(() => new AuthenticationCapabilityId(value));

    [Fact]
    public void EnforcesMaximumLength()
    {
        var boundary = new string('a', 128);
        Assert.Equal(boundary, new AuthenticationCapabilityId(boundary).Value);
        Assert.Throws<ArgumentException>(() => new AuthenticationCapabilityId(boundary + "a"));
    }

    [Theory]
    [InlineData("fa-IR")]
    [InlineData("en-US")]
    [InlineData("tr-TR")]
    public void EqualityAndValidationAreCultureIndependent(string cultureName)
    {
        var expected = new AuthenticationCapabilityId("oidc");
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);
            var actual = new AuthenticationCapabilityId("oidc");
            Assert.Equal(expected, actual);
            Assert.Equal(expected.GetHashCode(), actual.GetHashCode());
            Assert.NotEqual(expected, new AuthenticationCapabilityId("local"));
            Assert.Throws<ArgumentException>(() => new AuthenticationCapabilityId("OIDC"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }
}
