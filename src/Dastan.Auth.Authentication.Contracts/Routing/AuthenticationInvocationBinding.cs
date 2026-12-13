using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Providers;
using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.Routing;

/// <summary>Immutable structural projection of a selected route, provider revision, kit and capability.</summary>
/// <remarks>Not a token, authentication evidence, authorization, or proof of registry approval.
/// Trusted routing policy, entry point generation, registration and current revisions must be
/// checked separately at invocation and security-state commitment.</remarks>
public sealed class AuthenticationInvocationBinding
{
    public AuthenticationInvocationBinding(
        AuthenticationRouteDescriptor route,
        AuthenticationProviderDescriptor provider,
        AuthenticationProviderKitDescriptor kit,
        AuthenticationProviderCapabilitySet capabilitySet)
    {
        ArgumentNullException.ThrowIfNull(route);
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(kit);
        ArgumentNullException.ThrowIfNull(capabilitySet);

        if (!route.IsEnabled)
            throw new ArgumentException("The route must be enabled.", nameof(route));
        if (provider.Status != AuthenticationProviderStatus.Enabled)
            throw new ArgumentException("The provider must be enabled.", nameof(provider));
        if (route.ProviderInstanceId != provider.InstanceId)
            throw new ArgumentException("The route targets a different provider instance.", nameof(provider));
        if (route.IdentityDomainId != provider.IdentityDomainId)
            throw new ArgumentException("The route and provider identity domains must match.", nameof(provider));
        if (capabilitySet.ProviderReference != provider.Reference)
            throw new ArgumentException("The capability set must reference the exact provider revision.", nameof(capabilitySet));
        if (capabilitySet.KitId != kit.KitId)
            throw new ArgumentException("The capability set must reference the selected kit.", nameof(kit));
        if (provider.TypeId != kit.TypeId)
            throw new ArgumentException("Provider and kit types must match.", nameof(kit));
        if (!kit.Supports(route.CapabilityId))
            throw new ArgumentException("The required capability must be supported by the kit.", nameof(kit));
        if (!capabilitySet.IsConfigured(route.CapabilityId))
            throw new ArgumentException("The required capability must be configured.", nameof(capabilitySet));
        if (!capabilitySet.ConfiguredCapabilities.IsSubsetOf(kit.SupportedCapabilities))
            throw new ArgumentException("All configured capabilities must be supported by the selected kit.", nameof(capabilitySet));

        RouteReference = route.Reference;
        EntryPointId = route.EntryPointId;
        IdentityDomainId = route.IdentityDomainId;
        ProviderReference = provider.Reference;
        KitId = kit.KitId;
        CapabilityId = route.CapabilityId;
    }

    public AuthenticationRouteReference RouteReference { get; }
    public AuthenticationEntryPointId EntryPointId { get; }
    public IdentityDomainId IdentityDomainId { get; }
    public AuthenticationProviderReference ProviderReference { get; }
    public AuthenticationProviderKitId KitId { get; }
    public AuthenticationCapabilityId CapabilityId { get; }
}
