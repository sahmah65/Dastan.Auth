namespace Dastan.Auth.Identity.Contracts;

/// <summary>Authoritative identity classification, not a role or permission.</summary>
public enum PrincipalKind
{
    UserAccount = 1,
    Workload = 2
}
