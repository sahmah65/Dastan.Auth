using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.Providers;

/// <summary>Immutable metadata projection. Neither a configuration nor proof of trust.</summary>
/// <remarks>Compare Reference for version identity; descriptor instances use reference equality.</remarks>
public sealed class AuthenticationProviderDescriptor
{
    public const int MaxDisplayNameLength = 200;

    public AuthenticationProviderDescriptor(
        AuthenticationProviderInstanceId instanceId,
        AuthenticationProviderTypeId typeId,
        IdentityDomainId identityDomainId,
        ProviderSecurityRevision securityRevision,
        AuthenticationProviderStatus status,
        string displayName)
    {
        ArgumentNullException.ThrowIfNull(instanceId);
        ArgumentNullException.ThrowIfNull(typeId);
        ArgumentNullException.ThrowIfNull(identityDomainId);
        ArgumentNullException.ThrowIfNull(securityRevision);
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown provider status.");
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        if (displayName.Length > MaxDisplayNameLength)
            throw new ArgumentException("The display name is too long.", nameof(displayName));

        Reference = new AuthenticationProviderReference(instanceId, securityRevision);
        TypeId = typeId;
        IdentityDomainId = identityDomainId;
        Status = status;
        DisplayName = displayName;
    }

    public AuthenticationProviderInstanceId InstanceId => Reference.InstanceId;
    public AuthenticationProviderTypeId TypeId { get; }
    public IdentityDomainId IdentityDomainId { get; }
    public ProviderSecurityRevision SecurityRevision => Reference.SecurityRevision;
    public AuthenticationProviderStatus Status { get; }
    public string DisplayName { get; }
    public AuthenticationProviderReference Reference { get; }
}
