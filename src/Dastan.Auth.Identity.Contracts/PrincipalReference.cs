namespace Dastan.Auth.Identity.Contracts;

/// <summary>Domain-scoped principal reference, not proof of identity.</summary>
public sealed record PrincipalReference
{
    public PrincipalReference(IdentityDomainId identityDomainId, PrincipalId principalId)
    {
        ArgumentNullException.ThrowIfNull(identityDomainId);
        ArgumentNullException.ThrowIfNull(principalId);
        IdentityDomainId = identityDomainId;
        PrincipalId = principalId;
    }

    public IdentityDomainId IdentityDomainId { get; }
    public PrincipalId PrincipalId { get; }
}
