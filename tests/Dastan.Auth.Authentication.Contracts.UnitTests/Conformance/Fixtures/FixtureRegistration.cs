using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Providers;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;

// Exact closed-port profiles approved at the fixture composition site. No scanning or loading.
internal sealed class FixtureRegistration(FixtureScenario scenario)
{
    private sealed record Registration(AuthenticationProviderTypeId TypeId, Type PortType, object Implementation);
    // The scenario scopes this dictionary to one approved kit ID.
    private readonly Dictionary<AuthenticationCapabilityId, Registration> _ports = [];
    private bool _activated;

    internal void Add<TPort>(AuthenticationProviderKitDescriptor kit, AuthenticationCapabilityId capability, TPort implementation)
        where TPort : class
    {
        ArgumentNullException.ThrowIfNull(implementation);
        if (_activated || kit.KitId != scenario.Kit.KitId || kit.TypeId != scenario.Kit.TypeId
            || !kit.Supports(capability) || !scenario.Kit.Supports(capability)
            || typeof(TPort) != ApprovedProfile(capability))
            throw new InvalidOperationException("Incompatible fixture registration.");
        if (!_ports.TryAdd(capability, new Registration(kit.TypeId, typeof(TPort), implementation)))
            throw new InvalidOperationException("Duplicate fixture registration.");
    }

    // Validate the entire candidate before returning any selected executable reference.
    internal TPort Activate<TPort>(AuthenticationInvocationContext invocation) where TPort : class
    {
        if (!FixtureScenario.Matches(scenario.Invocation, invocation)
            || !scenario.Capabilities.ConfiguredCapabilities.All(_ports.ContainsKey)
            || !scenario.Capabilities.IsConfigured(invocation.Binding.CapabilityId)
            || typeof(TPort) != ApprovedProfile(invocation.Binding.CapabilityId)
            || !_ports.TryGetValue(invocation.Binding.CapabilityId, out var port)
            || port.TypeId != scenario.Kit.TypeId || port.PortType != typeof(TPort)
            || port.Implementation is not TPort typed)
            throw new InvalidOperationException("Fixture activation rejected.");
        _activated = true;
        return typed;
    }

    private static Type? ApprovedProfile(AuthenticationCapabilityId capability)
    {
        if (capability == AuthenticationCapabilities.LocalCredentialSignIn)
            return typeof(ILocalCredentialSignIn<LocalRequest, LocalAssertion, FixtureInteraction>);
        if (capability == AuthenticationCapabilities.FederatedInteractiveSignIn)
            return typeof(IFederatedInteractiveSignIn<FederatedStart, FederatedCallback, FederatedAssertion, FixtureInteraction>);
        if (capability == AuthenticationCapabilities.AccessTokenValidation)
            return typeof(IAccessTokenValidator<FixtureCredential, FederatedAssertion>);
        if (capability == AuthenticationCapabilities.CredentialRenewal)
            return typeof(ICredentialRenewal<FixtureRenewalRequest>);
        if (capability == AuthenticationCapabilities.ProviderStepUp)
            return typeof(IProviderStepUp<FixtureCredential, FederatedAssertion, FixtureInteraction>);
        if (capability == AuthenticationCapabilities.ProviderSignOut)
            return typeof(IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>);
        return null;
    }
}
