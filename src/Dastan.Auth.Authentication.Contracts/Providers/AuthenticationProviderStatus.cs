namespace Dastan.Auth.Authentication.Contracts.Providers;

/// <summary>Administrative lifecycle, not operational health or proof of trust.</summary>
public enum AuthenticationProviderStatus
{
    Draft = 0,
    Enabled = 1,
    Disabled = 2,
    Retired = 3
}
