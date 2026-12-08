namespace Dastan.Auth.Authentication.Contracts.Providers;

/// <summary>Identifies one security version of a provider; does not establish eligibility.</summary>
public sealed record AuthenticationProviderReference
{
    public AuthenticationProviderReference(
        AuthenticationProviderInstanceId instanceId,
        ProviderSecurityRevision securityRevision)
    {
        ArgumentNullException.ThrowIfNull(instanceId);
        ArgumentNullException.ThrowIfNull(securityRevision);
        InstanceId = instanceId;
        SecurityRevision = securityRevision;
    }

    public AuthenticationProviderInstanceId InstanceId { get; }
    public ProviderSecurityRevision SecurityRevision { get; }
}
