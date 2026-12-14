using LocalPort = Dastan.Auth.Authentication.Contracts.Capabilities.ILocalCredentialSignIn<Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.LocalRequest, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.LocalAssertion, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FixtureInteraction>;
using LocalOutcome = Dastan.Auth.Authentication.Contracts.Outcomes.InteractiveIdentityOutcome<Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.LocalAssertion, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FixtureInteraction>;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance;

public sealed class LocalSignInConformanceTests
{
    [Fact]
    public async Task LocalOnlyAdapterComposesWithTypedConsumer()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.LocalCredentialSignIn);
        var tx = new FixtureTransaction<LocalAssertion>(scenario.Invocation);
        var adapter = new LocalFixtureAdapter(tx);
        var registry = new FixtureRegistration(scenario);
        registry.Add<LocalPort>(scenario.Kit, AuthenticationCapabilities.LocalCredentialSignIn, adapter);
        var port = registry.Activate<LocalPort>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<LocalAssertion>(tx, new FixtureIdentityResolver().ResolveLocal);
        var outcome = await FixtureLocalConsumer.SignInAsync(port, consumer, scenario.Invocation,
            new LocalRequest.Initial(FixtureInput.Accepted), CancellationToken.None);
        var established = Assert.IsType<ActorEstablishmentOutcome.Established>(outcome);
        Assert.Equal(FixtureScenario.Principal, established.Context.Principal);
        Assert.Equal(scenario.Invocation.InvocationId, established.InvocationId);
        Assert.Equal(1, consumer.EstablishedCount);
        Assert.Equal(1, tx.CompletionCount);
        Assert.Equal(1, adapter.CallCount);
        Assert.Equal(typeof(LocalPort), Assert.Single(adapter.GetType().GetInterfaces()));
    }

    [Fact]
    public async Task AdditionalInteractionMustCompleteBeforeActorAndCannotBeReused()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.LocalCredentialSignIn);
        var tx = new FixtureTransaction<LocalAssertion>(scenario.Invocation);
        var adapter = new LocalFixtureAdapter(tx);
        var consumer = new FixtureActorConsumer<LocalAssertion>(tx, new FixtureIdentityResolver().ResolveLocal);
        var initial = await adapter.SignInAsync(scenario.Invocation, new LocalRequest.Initial(FixtureInput.AdditionalInteraction), CancellationToken.None);
        var interaction = Assert.IsType<LocalOutcome.InteractionRequired>(initial);
        Assert.Null(consumer.ConsumeInteractive(initial));
        Assert.Equal(0, consumer.ResolutionCount);
        Assert.Equal(0, tx.CompletionCount);
        var wrong = await adapter.SignInAsync(scenario.Invocation, new LocalRequest.Continuation(new FixtureInteraction("wrong")), CancellationToken.None);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(wrong));
        Assert.Equal(0, consumer.EstablishedCount);
        var continuation = new LocalRequest.Continuation(interaction.Interaction);
        var verified = await adapter.SignInAsync(scenario.Invocation, continuation, CancellationToken.None);
        Assert.IsType<ActorEstablishmentOutcome.Established>(consumer.ConsumeInteractive(verified));
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(verified));
        var replay = await adapter.SignInAsync(scenario.Invocation, continuation, CancellationToken.None);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(replay));
        Assert.Equal(1, tx.CompletionCount);
        Assert.Equal(1, consumer.EstablishedCount);
    }

    [Fact]
    public async Task ContinuationBeforeInitialInteractionIsRejected()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.LocalCredentialSignIn);
        var tx = new FixtureTransaction<LocalAssertion>(scenario.Invocation);
        var adapter = new LocalFixtureAdapter(tx);
        var outcome = await adapter.SignInAsync(scenario.Invocation, new LocalRequest.Continuation(new FixtureInteraction("test-continuation")), CancellationToken.None);
        Assert.IsType<LocalOutcome.Failed>(outcome);
        Assert.Equal(0, tx.CompletionCount);
    }

    [Theory]
    [InlineData(0, AuthenticationFailureKind.Rejected)]
    [InlineData(3, AuthenticationFailureKind.Unsupported)]
    [InlineData(4, AuthenticationFailureKind.Unavailable)]
    public async Task FailureDoesNotEstablishActorOrFallBack(int input, AuthenticationFailureKind expected)
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.LocalCredentialSignIn);
        var tx = new FixtureTransaction<LocalAssertion>(scenario.Invocation);
        var adapter = new LocalFixtureAdapter(tx);
        var alternate = new FederatedFixtureAdapter(new FixtureTransaction<FederatedAssertion>(
            new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn).Invocation), FixtureIdentityResolver.FederatedAccount);
        var consumer = new FixtureActorConsumer<LocalAssertion>(tx, new FixtureIdentityResolver().ResolveLocal);
        var result = await FixtureLocalConsumer.SignInAsync(adapter, consumer, scenario.Invocation, new LocalRequest.Initial((FixtureInput)input), CancellationToken.None);
        Assert.Equal(expected, Assert.IsType<ActorEstablishmentOutcome.Failed>(result).Failure.Kind);
        Assert.Equal(1, adapter.CallCount);
        Assert.Equal(0, alternate.CallCount);
        Assert.Equal(0, consumer.ResolutionCount);
        Assert.Equal(0, consumer.EstablishedCount);
    }

    [Fact]
    public async Task PreCancellationPropagatesWithoutDispatch()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.LocalCredentialSignIn);
        var tx = new FixtureTransaction<LocalAssertion>(scenario.Invocation);
        var adapter = new LocalFixtureAdapter(tx);
        var consumer = new FixtureActorConsumer<LocalAssertion>(tx, new FixtureIdentityResolver().ResolveLocal);
        using var source = new CancellationTokenSource();
        source.Cancel();
        var outcome = await FixtureLocalConsumer.SignInAsync(adapter, consumer, scenario.Invocation, new LocalRequest.Initial(FixtureInput.Accepted), source.Token);
        Assert.Equal(AuthenticationFailureKind.CancelledBeforeEffect, Assert.IsType<ActorEstablishmentOutcome.Failed>(outcome).Failure.Kind);
        Assert.Equal(source.Token, adapter.LastToken);
        Assert.Equal(0, adapter.DispatchCount);
        Assert.Equal(0, consumer.EstablishedCount);
    }
}
