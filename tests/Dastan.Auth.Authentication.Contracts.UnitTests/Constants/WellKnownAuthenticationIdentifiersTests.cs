using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Providers;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Constants;

public sealed class WellKnownAuthenticationIdentifiersTests
{
    [Fact]
    public void ProviderTypesPreserveStableValues()
    {
        Assert.Equal(new AuthenticationProviderTypeId("local"), AuthenticationProviderTypes.Local);
        Assert.Equal(new AuthenticationProviderTypeId("oidc"), AuthenticationProviderTypes.Oidc);
        Assert.NotEqual(AuthenticationProviderTypes.Local, AuthenticationProviderTypes.Oidc);
    }

    [Fact]
    public void CapabilitiesPreserveStableValues()
    {
        Assert.Equal(new AuthenticationCapabilityId("local-credential-sign-in"), AuthenticationCapabilities.LocalCredentialSignIn);
        Assert.Equal(new AuthenticationCapabilityId("federated-interactive-sign-in"), AuthenticationCapabilities.FederatedInteractiveSignIn);
        Assert.Equal(new AuthenticationCapabilityId("access-token-validation"), AuthenticationCapabilities.AccessTokenValidation);
        Assert.Equal(new AuthenticationCapabilityId("credential-renewal"), AuthenticationCapabilities.CredentialRenewal);
        Assert.Equal(new AuthenticationCapabilityId("provider-step-up"), AuthenticationCapabilities.ProviderStepUp);
        Assert.Equal(new AuthenticationCapabilityId("provider-sign-out"), AuthenticationCapabilities.ProviderSignOut);
    }

    [Fact]
    public void WellKnownValuesCanBeUsedInCapabilityConfiguration()
    {
        var kit = new AuthenticationProviderKitDescriptor(
            new AuthenticationProviderKitId("example.oidc"),
            AuthenticationProviderTypes.Oidc,
            [AuthenticationCapabilities.FederatedInteractiveSignIn]);

        Assert.True(kit.Supports(new AuthenticationCapabilityId("federated-interactive-sign-in")));
        Assert.False(kit.Supports(AuthenticationCapabilities.CredentialRenewal));
    }

    [Fact]
    public void CustomIdentifiersRemainSupported()
    {
        var customType = new AuthenticationProviderTypeId("example.custom");
        var customCapability = new AuthenticationCapabilityId("example.custom-operation");
        var kit = new AuthenticationProviderKitDescriptor(
            new AuthenticationProviderKitId("example.custom-kit"), customType, [customCapability]);

        Assert.True(kit.Supports(customCapability));
        Assert.Equal(customType, kit.TypeId);
    }
}
