using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Providers;
using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.Routing;

/// <summary>Immutable route metadata targeting one provider instance and capability.</summary>
/// <remarks>Reference equality is intentional. Compare Reference for revision identity.
/// Enabled metadata alone does not establish authoritative approval.</remarks>
public sealed class AuthenticationRouteDescriptor
{
    public AuthenticationRouteDescriptor(
        AuthenticationRouteReference reference,
        AuthenticationEntryPointId entryPointId,
        IdentityDomainId identityDomainId,
        AuthenticationProviderInstanceId providerInstanceId,
        AuthenticationCapabilityId capabilityId,
        bool isEnabled)
    {
        ArgumentNullException.ThrowIfNull(reference);
        ArgumentNullException.ThrowIfNull(entryPointId);
        ArgumentNullException.ThrowIfNull(identityDomainId);
        ArgumentNullException.ThrowIfNull(providerInstanceId);
        ArgumentNullException.ThrowIfNull(capabilityId);
        Reference = reference;
        EntryPointId = entryPointId;
        IdentityDomainId = identityDomainId;
        ProviderInstanceId = providerInstanceId;
        CapabilityId = capabilityId;
        IsEnabled = isEnabled;
    }

    public AuthenticationRouteReference Reference { get; }
    public AuthenticationEntryPointId EntryPointId { get; }
    public IdentityDomainId IdentityDomainId { get; }
    public AuthenticationProviderInstanceId ProviderInstanceId { get; }
    public AuthenticationCapabilityId CapabilityId { get; }
    public bool IsEnabled { get; }
}
