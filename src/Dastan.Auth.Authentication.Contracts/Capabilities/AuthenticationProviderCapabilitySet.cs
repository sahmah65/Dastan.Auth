using Dastan.Auth.Authentication.Contracts.Providers;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Structurally compatible configuration metadata for one provider revision.</summary>
/// <remarks>Does not establish registration, approval, runtime eligibility, or availability.</remarks>
public sealed class AuthenticationProviderCapabilitySet
{
    public const int MaxCapabilityCount = CapabilityContractValidation.MaxCapabilityCount;

    public AuthenticationProviderCapabilitySet(
        AuthenticationProviderDescriptor provider,
        AuthenticationProviderKitDescriptor kit,
        IEnumerable<AuthenticationCapabilityId> configuredCapabilities)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(kit);
        ArgumentNullException.ThrowIfNull(configuredCapabilities);
        if (provider.TypeId != kit.TypeId)
            throw new ArgumentException("Provider and kit types must match.", nameof(kit));

        var snapshot = CapabilityContractValidation.Snapshot(configuredCapabilities, nameof(configuredCapabilities));
        if (!snapshot.IsSubsetOf(kit.SupportedCapabilities))
            throw new ArgumentException("Configured capabilities must be supported by the selected kit.", nameof(configuredCapabilities));
        if (provider.Status == AuthenticationProviderStatus.Enabled && snapshot.Count == 0)
            throw new ArgumentException("An enabled provider must configure at least one capability.", nameof(configuredCapabilities));

        ProviderReference = provider.Reference;
        KitId = kit.KitId;
        ConfiguredCapabilities = snapshot;
    }

    public AuthenticationProviderReference ProviderReference { get; }
    public AuthenticationProviderKitId KitId { get; }
    public IReadOnlySet<AuthenticationCapabilityId> ConfiguredCapabilities { get; }

    public bool IsConfigured(AuthenticationCapabilityId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return ConfiguredCapabilities.Contains(id);
    }
}
