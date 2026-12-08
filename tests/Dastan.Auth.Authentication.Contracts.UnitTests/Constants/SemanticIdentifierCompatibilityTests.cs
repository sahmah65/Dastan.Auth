using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Providers;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Constants;

public sealed class SemanticIdentifierCompatibilityTests
{
    [Theory]
    [InlineData("a")]
    [InlineData("local")]
    [InlineData("a1.b2")]
    [InlineData("company.custom-auth")]
    [InlineData("a--b")]
    public void AllIdentifierTypesAcceptExistingGrammar(string value)
    {
        Assert.Equal(value, new AuthenticationProviderTypeId(value).Value);
        Assert.Equal(value, new AuthenticationCapabilityId(value).Value);
        Assert.Equal(value, new AuthenticationProviderKitId(value).Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("OIDC")]
    [InlineData("a..b")]
    [InlineData("a-.b")]
    [InlineData("a.-b")]
    [InlineData("a-")]
    [InlineData("a.1b")]
    [InlineData("a ")]
    [InlineData("محلی")]
    [InlineData("a۱")]
    [InlineData("a\u202E")]
    [InlineData("a\n")]
    public void AllIdentifierTypesRejectExistingInvalidGrammar(string value)

    {
        Assert.Throws<ArgumentException>(
    nameof(value),
    () => new AuthenticationProviderTypeId(value));
    
        Assert.Throws<ArgumentException>(nameof(value), () => new AuthenticationCapabilityId(value));
        Assert.Throws<ArgumentException>(nameof(value), () => new AuthenticationProviderKitId(value));
    }

    [Fact]
    public void AllIdentifierTypesRejectNull()
    {
        Assert.Throws<ArgumentNullException>("value", () => new AuthenticationProviderTypeId(null!));
        Assert.Throws<ArgumentNullException>("value", () => new AuthenticationCapabilityId(null!));
        Assert.Throws<ArgumentNullException>("value", () => new AuthenticationProviderKitId(null!));
    }

    [Fact]
    public void PublicLengthLimitsAndBoundaryBehaviorArePreserved()
    {
        Assert.Equal(128, AuthenticationProviderTypeId.MaxLength);
        Assert.Equal(128, AuthenticationCapabilityId.MaxLength);
        Assert.Equal(128, AuthenticationProviderKitId.MaxLength);
        var valid = new string('a', 128);
        Assert.Equal(valid, new AuthenticationProviderTypeId(valid).Value);
        Assert.Equal(valid, new AuthenticationCapabilityId(valid).Value);
        Assert.Equal(valid, new AuthenticationProviderKitId(valid).Value);
        var invalid = valid + "a";
        Assert.Throws<ArgumentException>("value", () => new AuthenticationProviderTypeId(invalid));
        Assert.Throws<ArgumentException>("value", () => new AuthenticationCapabilityId(invalid));
        Assert.Throws<ArgumentException>("value", () => new AuthenticationProviderKitId(invalid));
    }
}
