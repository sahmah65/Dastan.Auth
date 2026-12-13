using System.Globalization;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes;

public sealed class AuthenticationDiagnosticCodeTests
{
    [Theory]
    [InlineData("auth.credential.rejected")]
    [InlineData("company.custom-diagnostic")]
    [InlineData("a--b.c9")]
    public void PreservesValidCode(string value)
    {
        var code = new AuthenticationDiagnosticCode(value);
        Assert.Equal(value, code.Value);
        Assert.Equal(new AuthenticationDiagnosticCode(value), code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("AUTH")]
    [InlineData("auth..code")]
    [InlineData("auth-.code")]
    [InlineData("auth.code-")]
    [InlineData(" auth.code")]
    [InlineData("auth.code ")]
    [InlineData("auth.9code")]
    [InlineData("auth.خطا")]
    [InlineData("auth.\u202Ecode")]
    public void RejectsMalformedCode(string value) => Assert.Throws<ArgumentException>(() => new AuthenticationDiagnosticCode(value));

    [Fact]
    public void RejectsNull() => Assert.Throws<ArgumentNullException>(() => new AuthenticationDiagnosticCode(null!));

    [Fact]
    public void EnforcesLengthBoundary()
    {
        Assert.Equal(128, AuthenticationDiagnosticCode.MaxLength);
        var maximum = new string('a', 128);
        Assert.Equal(maximum, new AuthenticationDiagnosticCode(maximum).Value);
        Assert.Throws<ArgumentException>(() => new AuthenticationDiagnosticCode(new string('a', 129)));
    }

    [Theory]
    [InlineData("fa-IR")]
    [InlineData("en-US")]
    [InlineData("tr-TR")]
    public void CultureDoesNotChangeIdentity(string cultureName)
    {
        var expected = new AuthenticationDiagnosticCode("auth.identity.rejected");
        var previous = CultureInfo.CurrentCulture;
        var previousUi = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);
            var actual = new AuthenticationDiagnosticCode("auth.identity.rejected");
            Assert.Equal(expected, actual);
            Assert.Equal(expected.GetHashCode(), actual.GetHashCode());
            Assert.NotEqual(expected, new AuthenticationDiagnosticCode("auth.credential.rejected"));
            Assert.Throws<ArgumentException>(() => new AuthenticationDiagnosticCode("AUTH"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
            CultureInfo.CurrentUICulture = previousUi;
        }
    }
}
