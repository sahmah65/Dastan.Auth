namespace Dastan.Auth.Authentication.Contracts.Contexts;

/// <summary>Current authentication acceptance mechanism, not the historical login mechanism.</summary>
public enum AuthenticationContextOrigin
{
    DirectCredential = 1,
    ApplicationSession = 2
}
