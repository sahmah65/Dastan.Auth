using FederatedPort = Dastan.Auth.Authentication.Contracts.Capabilities.IFederatedInteractiveSignIn<Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FederatedStart, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FederatedCallback, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FederatedAssertion, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FixtureInteraction>;
using FederatedOutcome = Dastan.Auth.Authentication.Contracts.Outcomes.InteractiveIdentityOutcome<Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FederatedAssertion, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FixtureInteraction>;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance;

public sealed class FederatedSignInConformanceTests
{
    [Fact]
    public async Task BeginThenCompleteMapsOnlyAfterVerification()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var adapter = new FederatedFixtureAdapter(tx, FixtureIdentityResolver.FederatedAccount);
        var registry = new FixtureRegistration(scenario);
        registry.Add<FederatedPort>(scenario.Kit, AuthenticationCapabilities.FederatedInteractiveSignIn, adapter);
        var port = registry.Activate<FederatedPort>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var begin = Assert.IsType<InteractionStartOutcome<FixtureInteraction>.InteractionRequired>(
            await port.BeginAsync(scenario.Invocation, new FederatedStart(), CancellationToken.None));
        Assert.Equal(scenario.Invocation.InvocationId, begin.InvocationId);
        Assert.Equal(0, consumer.EstablishedCount);
        var complete = await port.CompleteAsync(scenario.Invocation, new FederatedCallback(begin.Interaction), CancellationToken.None);
        var actor = Assert.IsType<ActorEstablishmentOutcome.Established>(consumer.ConsumeInteractive(complete));
        Assert.Equal(FixtureScenario.Principal, actor.Context.Principal);
        Assert.Equal(FixtureIdentityResolver.FederatedAccount.AuthenticatedAtUtc, actor.Context.Evidence.AuthenticatedAtUtc);
        Assert.Equal(1, tx.CompletionCount);
        Assert.Equal(2, adapter.CallCount);
    }

    [Fact]
    public async Task CallbackBeforeBeginOrRepeatedCallbackCannotEstablishActor()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var adapter = new FederatedFixtureAdapter(tx, FixtureIdentityResolver.FederatedAccount);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var early = await adapter.CompleteAsync(scenario.Invocation, new FederatedCallback(new FixtureInteraction("test-continuation")), CancellationToken.None);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(early));
        var begin = Assert.IsType<InteractionStartOutcome<FixtureInteraction>.InteractionRequired>(await adapter.BeginAsync(scenario.Invocation, new FederatedStart(), CancellationToken.None));
        var callback = new FederatedCallback(begin.Interaction);
        var complete = await adapter.CompleteAsync(scenario.Invocation, callback, CancellationToken.None);
        Assert.IsType<ActorEstablishmentOutcome.Established>(consumer.ConsumeInteractive(complete));
        var replay = await adapter.CompleteAsync(scenario.Invocation, callback, CancellationToken.None);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(replay));
        Assert.Equal(1, consumer.EstablishedCount);
    }

    [Fact]
    public async Task ContinuationFromAnotherFixtureTransactionIsRejected()
    {
        var first = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var second = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn, new FixtureBindingOptions { Invocation = 50 });
        var tx = new FixtureTransaction<FederatedAssertion>(first.Invocation);
        var adapter = new FederatedFixtureAdapter(tx, FixtureIdentityResolver.FederatedAccount);
        var other = new FederatedFixtureAdapter(new FixtureTransaction<FederatedAssertion>(second.Invocation), FixtureIdentityResolver.FederatedAccount);
        var own = Assert.IsType<InteractionStartOutcome<FixtureInteraction>.InteractionRequired>(await adapter.BeginAsync(first.Invocation, new FederatedStart(), CancellationToken.None));
        var foreign = Assert.IsType<InteractionStartOutcome<FixtureInteraction>.InteractionRequired>(await other.BeginAsync(second.Invocation, new FederatedStart(), CancellationToken.None));
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var wrong = await adapter.CompleteAsync(first.Invocation, new FederatedCallback(foreign.Interaction), CancellationToken.None);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(wrong));
        Assert.Equal(0, consumer.EstablishedCount);
        var correct = await adapter.CompleteAsync(first.Invocation, new FederatedCallback(own.Interaction), CancellationToken.None);
        Assert.IsType<ActorEstablishmentOutcome.Established>(consumer.ConsumeInteractive(correct));
        Assert.Equal(1, tx.CompletionCount);
    }

    [Theory]
    [InlineData("invocation")]
    [InlineData("domain")]
    [InlineData("provider")]
    [InlineData("provider-revision")]
    [InlineData("route")]
    [InlineData("route-revision")]
    [InlineData("entry-point")]
    [InlineData("kit")]
    [InlineData("capability")]
    public async Task CallbackWithSubstitutedBindingIsRejected(string field)
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var adapter = new FederatedFixtureAdapter(tx, FixtureIdentityResolver.FederatedAccount);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var begin = Assert.IsType<InteractionStartOutcome<FixtureInteraction>.InteractionRequired>(await adapter.BeginAsync(scenario.Invocation, new FederatedStart(), CancellationToken.None));
        var options = new FixtureBindingOptions();
        var changed = field switch
        {
            "invocation" => options with { Invocation = 40 },
            "domain" => options with { Domain = 40 },
            "provider" => options with { Provider = 40 },
            "provider-revision" => options with { ProviderRevision = 40 },
            "route" => options with { Route = 40 },
            "route-revision" => options with { RouteRevision = 40 },
            "entry-point" => options with { EntryPoint = "test.alternate" },
            "kit" => options with { KitId = "test.alternate" },
            _ => options
        };
        var substitute = new FixtureScenario(field == "capability" ? AuthenticationCapabilities.AccessTokenValidation
            : AuthenticationCapabilities.FederatedInteractiveSignIn, changed);
        var outcome = await adapter.CompleteAsync(substitute.Invocation, new FederatedCallback(begin.Interaction), CancellationToken.None);
        Assert.IsType<FederatedOutcome.Failed>(outcome);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(outcome));
        Assert.Equal(0, consumer.ResolutionCount);
        Assert.Equal(0, tx.CompletionCount);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task CurrentRevisionChangeBlocksCallbackOrFinalization(bool providerChanged, bool afterVerification)
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var adapter = new FederatedFixtureAdapter(tx, FixtureIdentityResolver.FederatedAccount);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var begin = Assert.IsType<InteractionStartOutcome<FixtureInteraction>.InteractionRequired>(await adapter.BeginAsync(scenario.Invocation, new FederatedStart(), CancellationToken.None));
        var options = providerChanged ? new FixtureBindingOptions { ProviderRevision = 6 } : new FixtureBindingOptions { RouteRevision = 4 };
        var current = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn, options).Invocation;
        if (!afterVerification)
            tx.Current = current;
        var result = await adapter.CompleteAsync(scenario.Invocation, new FederatedCallback(begin.Interaction), CancellationToken.None);
        if (afterVerification)
        {
            Assert.IsType<FederatedOutcome.Verified>(result);
            tx.Current = current;
        }
        else
            Assert.Equal(AuthenticationFailureKind.StaleBinding, Assert.IsType<FederatedOutcome.Failed>(result).Failure.Kind);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(result));
        Assert.Equal(0, consumer.EstablishedCount);
    }

    [Fact]
    public async Task EquivalentBindingValuesDoNotRequireSameDescriptorReference()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var equivalent = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        Assert.NotSame(scenario.Invocation.Binding, equivalent.Invocation.Binding);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var adapter = new FederatedFixtureAdapter(tx, FixtureIdentityResolver.FederatedAccount);
        var begin = Assert.IsType<InteractionStartOutcome<FixtureInteraction>.InteractionRequired>(await adapter.BeginAsync(scenario.Invocation, new FederatedStart(), CancellationToken.None));
        var outcome = await adapter.CompleteAsync(equivalent.Invocation, new FederatedCallback(begin.Interaction), CancellationToken.None);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        Assert.IsType<ActorEstablishmentOutcome.Established>(consumer.ConsumeInteractive(outcome));
    }
}
