using Dastan.Auth.Authentication.Contracts.Providers;

namespace Dastan.Auth.Authentication.Contracts.Constants;

/// <summary>Well-known semantic identifiers; not a registry or proof of trust.</summary>
public static class AuthenticationProviderTypes
{
    public static readonly AuthenticationProviderTypeId Local =
        new("local");

    public static readonly AuthenticationProviderTypeId Oidc =
        new("oidc");
}
