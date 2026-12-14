using LocalPort = Dastan.Auth.Authentication.Contracts.Capabilities.ILocalCredentialSignIn<Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.LocalRequest, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.LocalAssertion, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FixtureInteraction>;
using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance;

public sealed class CapabilityRegistrationConformanceTests
{
    private static readonly AuthenticationCapabilityId LocalCapability = AuthenticationCapabilities.LocalCredentialSignIn;
    private static readonly AuthenticationCapabilityId SignOutCapability = AuthenticationCapabilities.ProviderSignOut;

    [Fact]
    public void MissingExecutableRegistrationBlocksActivation()
    {
        var scenario = new FixtureScenario(LocalCapability);
        var registry = new FixtureRegistration(scenario);
        Assert.Throws<InvalidOperationException>(() => registry.Activate<LocalPort>(scenario.Invocation));
    }

    [Fact]
    public void AllConfiguredCapabilitiesMustBeRegisteredBeforeActivation()
    {
        var scenario = new FixtureScenario(LocalCapability, supported: [LocalCapability, SignOutCapability], configured: [LocalCapability, SignOutCapability]);
        var registry = new FixtureRegistration(scenario);
        var adapter = new LocalFixtureAdapter(new FixtureTransaction<LocalAssertion>(scenario.Invocation));
        registry.Add<LocalPort>(scenario.Kit, LocalCapability, adapter);
        Assert.Throws<InvalidOperationException>(() => registry.Activate<LocalPort>(scenario.Invocation));
        registry.Add<IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>>(scenario.Kit, SignOutCapability, new SignOutFixtureAdapter());
        Assert.Same(adapter, registry.Activate<LocalPort>(scenario.Invocation));
        Assert.Equal(0, adapter.CallCount);
    }

    [Fact]
    public void ActivatedFixtureRegistrationCannotBeEdited()
    {
        var scenario = new FixtureScenario(LocalCapability, supported: [LocalCapability, SignOutCapability]);
        var registry = new FixtureRegistration(scenario);
        var adapter = new LocalFixtureAdapter(new FixtureTransaction<LocalAssertion>(scenario.Invocation));
        registry.Add<LocalPort>(scenario.Kit, LocalCapability, adapter);
        Assert.Same(adapter, registry.Activate<LocalPort>(scenario.Invocation));
        Assert.Throws<InvalidOperationException>(() => registry.Add<IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>>(
            scenario.Kit, SignOutCapability, new SignOutFixtureAdapter()));
        Assert.Same(adapter, registry.Activate<LocalPort>(scenario.Invocation));
    }

    [Fact]
    public void DifferentClosedGenericProfileIsRejected()
    {
        var scenario = new FixtureScenario(LocalCapability);
        var registry = new FixtureRegistration(scenario);
        Assert.Throws<InvalidOperationException>(() => registry.Add<ILocalCredentialSignIn<FixtureCredential, LocalAssertion, FixtureInteraction>>(
            scenario.Kit, LocalCapability, new AlternateLocalProfile()));
        Assert.Throws<InvalidOperationException>(() => registry.Activate<LocalPort>(scenario.Invocation));
    }

    [Fact]
    public void WrongPortFamilyIsRejectedEvenWhenImplementationMatchesThatFamily()
    {
        var scenario = new FixtureScenario(LocalCapability);
        var registry = new FixtureRegistration(scenario);
        Assert.Throws<InvalidOperationException>(() => registry.Add<IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>>(
            scenario.Kit, LocalCapability, new SignOutFixtureAdapter()));
    }

    [Fact]
    public void DuplicateRegistrationDoesNotReplaceApprovedImplementation()
    {
        var scenario = new FixtureScenario(LocalCapability);
        var registry = new FixtureRegistration(scenario);
        var first = new LocalFixtureAdapter(new FixtureTransaction<LocalAssertion>(scenario.Invocation));
        var second = new LocalFixtureAdapter(new FixtureTransaction<LocalAssertion>(scenario.Invocation));
        registry.Add<LocalPort>(scenario.Kit, LocalCapability, first);
        Assert.Throws<InvalidOperationException>(() => registry.Add<LocalPort>(scenario.Kit, LocalCapability, first));
        Assert.Throws<InvalidOperationException>(() => registry.Add<LocalPort>(scenario.Kit, LocalCapability, second));
        Assert.Same(first, registry.Activate<LocalPort>(scenario.Invocation));
    }

    [Fact]
    public void WrongMechanismOrKitCannotRegister()
    {
        var scenario = new FixtureScenario(LocalCapability);
        var registry = new FixtureRegistration(scenario);
        var adapter = new LocalFixtureAdapter(new FixtureTransaction<LocalAssertion>(scenario.Invocation));
        var wrongMechanism = new AuthenticationProviderKitDescriptor(scenario.Kit.KitId, AuthenticationProviderTypes.Oidc, [LocalCapability]);
        var wrongKit = new AuthenticationProviderKitDescriptor(new AuthenticationProviderKitId("test.other"), scenario.Kit.TypeId, [LocalCapability]);
        Assert.Throws<InvalidOperationException>(() => registry.Add<LocalPort>(wrongMechanism, LocalCapability, adapter));
        Assert.Throws<InvalidOperationException>(() => registry.Add<LocalPort>(wrongKit, LocalCapability, adapter));
    }

    [Fact]
    public void UndeclaredCapabilityCannotRegisterEvenWithCorrectPort()
    {
        var scenario = new FixtureScenario(LocalCapability);
        var registry = new FixtureRegistration(scenario);
        Assert.Throws<InvalidOperationException>(() => registry.Add<IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>>(
            scenario.Kit, SignOutCapability, new SignOutFixtureAdapter()));
    }

    [Fact]
    public void SupportedButUnconfiguredCapabilityCannotReplaceApprovedSelection()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn,
            supported: [AuthenticationCapabilities.FederatedInteractiveSignIn, SignOutCapability]);
        var registry = new FixtureRegistration(scenario);
        var adapter = new FederatedFixtureAdapter(new FixtureTransaction<FederatedAssertion>(scenario.Invocation), FixtureIdentityResolver.FederatedAccount);
        registry.Add<IFederatedInteractiveSignIn<FederatedStart, FederatedCallback, FederatedAssertion, FixtureInteraction>>(
            scenario.Kit, AuthenticationCapabilities.FederatedInteractiveSignIn, adapter);
        registry.Add<IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>>(scenario.Kit, SignOutCapability, new SignOutFixtureAdapter());
        Assert.False(scenario.Capabilities.IsConfigured(SignOutCapability));
        var alternate = new FixtureScenario(SignOutCapability, supported: [AuthenticationCapabilities.FederatedInteractiveSignIn, SignOutCapability]);
        Assert.Throws<InvalidOperationException>(() => registry.Activate<IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>>(alternate.Invocation));
    }

    private sealed class AlternateLocalProfile : ILocalCredentialSignIn<FixtureCredential, LocalAssertion, FixtureInteraction>
    {
        public Task<InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>> SignInAsync(AuthenticationInvocationContext invocation,
            FixtureCredential request, CancellationToken cancellationToken) => Task.FromResult<InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>>(
                new InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>.Failed(invocation.InvocationId, FixtureScenario.Rejected));
    }
}
