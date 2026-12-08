using Dastan.Auth.Authentication.Contracts.Providers;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Immutable declaration of kit support, not proof of executable registration.</summary>
public sealed class AuthenticationProviderKitDescriptor
{
    public const int MaxCapabilityCount = CapabilityContractValidation.MaxCapabilityCount;

    public AuthenticationProviderKitDescriptor(
        AuthenticationProviderKitId kitId,
        AuthenticationProviderTypeId typeId,
        IEnumerable<AuthenticationCapabilityId> supportedCapabilities)
    {
        ArgumentNullException.ThrowIfNull(kitId);
        ArgumentNullException.ThrowIfNull(typeId);
        SupportedCapabilities = CapabilityContractValidation.Snapshot(supportedCapabilities, nameof(supportedCapabilities));
        KitId = kitId;
        TypeId = typeId;
    }

    public AuthenticationProviderKitId KitId { get; }
    public AuthenticationProviderTypeId TypeId { get; }
    public IReadOnlySet<AuthenticationCapabilityId> SupportedCapabilities { get; }

    public bool Supports(AuthenticationCapabilityId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return SupportedCapabilities.Contains(id);
    }
}
