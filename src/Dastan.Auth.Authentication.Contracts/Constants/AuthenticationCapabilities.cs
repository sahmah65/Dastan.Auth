using Dastan.Auth.Authentication.Contracts.Capabilities;

namespace Dastan.Auth.Authentication.Contracts.Constants;

/// <summary>Well-known semantic identifiers; not a registry or proof of trust.</summary>
public static class AuthenticationCapabilities
{
    public static readonly AuthenticationCapabilityId LocalCredentialSignIn =
        new("local-credential-sign-in");

    public static readonly AuthenticationCapabilityId FederatedInteractiveSignIn =
        new("federated-interactive-sign-in");

    public static readonly AuthenticationCapabilityId AccessTokenValidation =
        new("access-token-validation");

    public static readonly AuthenticationCapabilityId CredentialRenewal =
        new("credential-renewal");

    public static readonly AuthenticationCapabilityId ProviderStepUp =
        new("provider-step-up");

    public static readonly AuthenticationCapabilityId ProviderSignOut =
        new("provider-sign-out");
}
