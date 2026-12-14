using FederatedOutcome = Dastan.Auth.Authentication.Contracts.Outcomes.InteractiveIdentityOutcome<Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FederatedAssertion, Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures.FixtureInteraction>;
using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Evidence;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance;

public sealed class AuthenticationOutcomeConsumptionTests
{
    private static async Task<AuthenticatedActorContext> EstablishLocalAsync()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.LocalCredentialSignIn);
        var transaction = new FixtureTransaction<LocalAssertion>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<LocalAssertion>(transaction, new FixtureIdentityResolver().ResolveLocal);
        var result = await FixtureLocalConsumer.SignInAsync(new LocalFixtureAdapter(transaction), consumer, scenario.Invocation,
            new LocalRequest.Initial(FixtureInput.Accepted), CancellationToken.None);
        return Assert.IsType<ActorEstablishmentOutcome.Established>(result).Context;
    }

    private static async Task<InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>> VerifyFederatedAsync(
        FixtureTransaction<FederatedAssertion> transaction, FederatedAssertion assertion)
    {
        var adapter = new FederatedFixtureAdapter(transaction, assertion);
        var begin = Assert.IsType<InteractionStartOutcome<FixtureInteraction>.InteractionRequired>(
            await adapter.BeginAsync(transaction.Expected, new FederatedStart(), CancellationToken.None));
        return await adapter.CompleteAsync(transaction.Expected, new FederatedCallback(begin.Interaction), CancellationToken.None);
    }

    [Fact]
    public async Task ExplicitLocalAndFederatedMappingsResolveSamePrincipalButKeepEvidenceDistinct()
    {
        var local = await EstablishLocalAsync();
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var result = await VerifyFederatedAsync(tx, FixtureIdentityResolver.FederatedAccount);
        var federated = Assert.IsType<ActorEstablishmentOutcome.Established>(consumer.ConsumeInteractive(result)).Context;
        Assert.Equal(local.Principal, federated.Principal);
        Assert.NotEqual(local.Evidence.OriginInvocation.InvocationId, federated.Evidence.OriginInvocation.InvocationId);
        Assert.NotEqual(local.Evidence.OriginInvocation.Binding.ProviderReference, federated.Evidence.OriginInvocation.Binding.ProviderReference);
        Assert.NotEqual(local.Evidence.AuthenticatedAtUtc, federated.Evidence.AuthenticatedAtUtc);
        Assert.Contains(FixtureIdentityResolver.LocalMethod, local.Evidence.VerifiedMethods);
        Assert.Contains(FixtureIdentityResolver.FederatedMethod, federated.Evidence.VerifiedMethods);
        Assert.DoesNotContain(FixtureIdentityResolver.LocalMethod, federated.Evidence.VerifiedMethods);
    }

    [Fact]
    public async Task FabricatedAssertionWithMatchingMetadataIsNotFixtureIssued()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var genuine = Assert.IsType<FederatedOutcome.Verified>(await VerifyFederatedAsync(tx, FixtureIdentityResolver.FederatedAccount));
        var forged = new FederatedOutcome.Verified(new VerifiedProviderAssertion<FederatedAssertion>(
            genuine.Assertion.Invocation, genuine.Assertion.ObservedAtUtc, genuine.Assertion.Assertion));
        Assert.Equal(genuine.InvocationId, forged.InvocationId);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(forged));
        Assert.Equal(0, consumer.ResolutionCount);
        var established = Assert.IsType<ActorEstablishmentOutcome.Established>(consumer.ConsumeInteractive(genuine));
        var fabricatedContext = new AuthenticatedActorContext(established.Context.Evidence, AuthenticationContextOrigin.DirectCredential,
            null, established.Context.ValidatedAtUtc);
        Assert.False(consumer.IsIssuedActor(new ActorEstablishmentOutcome.Established(fabricatedContext)));
        Assert.True(consumer.IsIssuedActor(established));
        Assert.Equal(1, consumer.EstablishedCount);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task MissingOrDisabledPrincipalCannotEstablishActor(bool enabled, bool includeBinding)
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver(enabled, includeBinding).ResolveFederated);
        var result = await VerifyFederatedAsync(tx, FixtureIdentityResolver.FederatedAccount);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(result));
        Assert.Equal(1, consumer.ResolutionCount);
        Assert.Equal(0, consumer.EstablishedCount);
    }

    [Fact]
    public async Task SameSubjectFromDifferentIssuerDoesNotResolve()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var result = await VerifyFederatedAsync(tx, FixtureIdentityResolver.FederatedAccount with { Issuer = "https://other.example.invalid" });
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive(result));
        Assert.Equal(0, consumer.EstablishedCount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UnknownOrHistoricalAuthenticationTimeIsNotReplacedByObservation(bool unknown)
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.FederatedInteractiveSignIn);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var assertion = FixtureIdentityResolver.FederatedAccount with { AuthenticatedAtUtc = unknown ? null : FixtureScenario.Start.AddHours(-2) };
        var result = await VerifyFederatedAsync(tx, assertion);
        var actor = Assert.IsType<ActorEstablishmentOutcome.Established>(consumer.ConsumeInteractive(result));
        Assert.Equal(assertion.AuthenticatedAtUtc, actor.Context.Evidence.AuthenticatedAtUtc);
        Assert.Equal(FixtureScenario.Observed, actor.Context.Evidence.ObservedAtUtc);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AccessTokenPortDoesNotInventApplicationSession(bool accepted)
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.AccessTokenValidation);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var registry = new FixtureRegistration(scenario);
        registry.Add<IAccessTokenValidator<FixtureCredential, FederatedAssertion>>(scenario.Kit, AuthenticationCapabilities.AccessTokenValidation, new AccessTokenFixtureAdapter(tx));
        var port = registry.Activate<IAccessTokenValidator<FixtureCredential, FederatedAssertion>>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var result = consumer.ConsumeVerification(await port.ValidateAsync(scenario.Invocation, new FixtureCredential(accepted), CancellationToken.None));
        if (accepted)
        {
            var actor = Assert.IsType<ActorEstablishmentOutcome.Established>(result);
            Assert.Equal(AuthenticationContextOrigin.DirectCredential, actor.Context.Origin);
            Assert.Null(actor.Context.SessionId);
            Assert.Equal(1, consumer.EstablishedCount);
        }
        else
        {
            Assert.IsType<ActorEstablishmentOutcome.Failed>(result);
            Assert.Equal(0, consumer.EstablishedCount);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task StepUpRequiresSamePrincipalBeforeCandidateContext(bool samePrincipal)
    {
        var original = await EstablishLocalAsync();
        var scenario = new FixtureScenario(AuthenticationCapabilities.ProviderStepUp);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var registry = new FixtureRegistration(scenario);
        var assertion = samePrincipal ? FixtureIdentityResolver.FederatedAccount : FixtureIdentityResolver.OtherAccount;
        registry.Add<IProviderStepUp<FixtureCredential, FederatedAssertion, FixtureInteraction>>(scenario.Kit,
            AuthenticationCapabilities.ProviderStepUp, new StepUpFixtureAdapter(tx, assertion));
        var port = registry.Activate<IProviderStepUp<FixtureCredential, FederatedAssertion, FixtureInteraction>>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        var outcome = await port.StepUpAsync(scenario.Invocation, new FixtureCredential(true), CancellationToken.None);
        var candidate = consumer.ConsumeInteractive(outcome, original.Principal);
        if (samePrincipal)
            Assert.Equal(original.Principal, Assert.IsType<ActorEstablishmentOutcome.Established>(candidate).Context.Principal);
        else
        {
            Assert.IsType<ActorEstablishmentOutcome.Failed>(candidate);
            Assert.Equal(0, consumer.EstablishedCount);
        }
        // A candidate is not an authoritative assurance/session upgrade.
        Assert.Equal(FixtureScenario.Start, original.Evidence.AuthenticatedAtUtc);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RenewalPreparationOrUncertaintyDoesNotReplaceActor(bool loseResponse)
    {
        var original = await EstablishLocalAsync();
        var scenario = new FixtureScenario(AuthenticationCapabilities.CredentialRenewal);
        var adapter = new RenewalFixtureAdapter();
        var registry = new FixtureRegistration(scenario);
        registry.Add<ICredentialRenewal<FixtureRenewalRequest>>(scenario.Kit, AuthenticationCapabilities.CredentialRenewal, adapter);
        var port = registry.Activate<ICredentialRenewal<FixtureRenewalRequest>>(scenario.Invocation);
        var consumer = new FixtureLifecycleConsumer(original);
        var result = await consumer.RenewAsync(port, scenario.Invocation, new FixtureRenewalRequest(loseResponse), CancellationToken.None);
        if (loseResponse)
        {
            Assert.Equal(AuthenticationFailureKind.OutcomeUncertain, Assert.IsType<CredentialRenewalOutcome.Failed>(result).Failure.Kind);
            Assert.True(consumer.RequiresRecovery);
            Assert.Null(consumer.Preparation);
            var retry = await consumer.RenewAsync(port, scenario.Invocation, new FixtureRenewalRequest(false), CancellationToken.None);
            Assert.Equal(AuthenticationFailureKind.OutcomeUncertain, Assert.IsType<CredentialRenewalOutcome.Failed>(retry).Failure.Kind);
        }
        else
        {
            Assert.IsType<CredentialRenewalOutcome.Prepared>(result);
            Assert.Equal(FixtureScenario.Preparation, consumer.Preparation);
            Assert.False(consumer.RequiresRecovery);
        }
        Assert.Equal(1, adapter.DispatchCount);
        Assert.Same(original, consumer.OriginalContext);
        Assert.Equal(FixtureScenario.Start, consumer.OriginalContext.Evidence.AuthenticatedAtUtc);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LocalSessionInvalidationIsIndependentOfProviderSignOut(bool providerAvailable)
    {
        var direct = await EstablishLocalAsync();
        var original = new AuthenticatedActorContext(direct.Evidence, AuthenticationContextOrigin.ApplicationSession,
            FixtureScenario.Session, direct.ValidatedAtUtc);
        var scenario = new FixtureScenario(AuthenticationCapabilities.ProviderSignOut);
        var registry = new FixtureRegistration(scenario);
        var adapter = new SignOutFixtureAdapter();
        registry.Add<IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>>(scenario.Kit, AuthenticationCapabilities.ProviderSignOut, adapter);
        var port = registry.Activate<IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>>(scenario.Invocation);
        var consumer = new FixtureLifecycleConsumer(original);
        Assert.True(consumer.LocalSessionActive);
        var result = await consumer.SignOutAsync(port, scenario.Invocation, new FixtureSignOutRequest(providerAvailable), CancellationToken.None);
        Assert.False(consumer.LocalSessionActive);
        Assert.Equal(providerAvailable, consumer.ProviderAcknowledged);
        if (providerAvailable)
            Assert.IsType<ProviderSignOutOutcome<FixtureInteraction>.Acknowledged>(result);
        else
            Assert.IsType<ProviderSignOutOutcome<FixtureInteraction>.Failed>(result);
        Assert.Equal(1, adapter.CallCount);
        Assert.Same(original, consumer.OriginalContext);
    }

    [Fact]
    public void NullAdapterOutcomeFailsSafely()
    {
        var scenario = new FixtureScenario(AuthenticationCapabilities.AccessTokenValidation);
        var tx = new FixtureTransaction<FederatedAssertion>(scenario.Invocation);
        var consumer = new FixtureActorConsumer<FederatedAssertion>(tx, new FixtureIdentityResolver().ResolveFederated);
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeVerification(null));
        Assert.IsType<ActorEstablishmentOutcome.Failed>(consumer.ConsumeInteractive<FixtureInteraction>(null));
        Assert.Equal(0, consumer.ResolutionCount);
        Assert.Equal(0, consumer.EstablishedCount);
    }

    [Fact]
    public async Task HeterogeneousOutcomesCanBeCorrelatedByExplicitIdentifier()
    {
        var original = await EstablishLocalAsync();
        var actor = new ActorEstablishmentOutcome.Established(original);
        var scenario = new FixtureScenario(AuthenticationCapabilities.CredentialRenewal);
        var renewal = await new RenewalFixtureAdapter().RenewAsync(scenario.Invocation, new FixtureRenewalRequest(false), CancellationToken.None);
        var recorder = new CorrelationRecorder();
        recorder.Observe(actor.InvocationId);
        recorder.Observe(renewal.InvocationId);
        Assert.Equal<AuthenticationInvocationId>([original.Evidence.OriginInvocation.InvocationId, scenario.Invocation.InvocationId], recorder.Observed);
    }

    private sealed class CorrelationRecorder
    {
        private readonly List<AuthenticationInvocationId> _observed = [];
        internal IReadOnlyList<AuthenticationInvocationId> Observed => _observed;
        internal void Observe(AuthenticationInvocationId id) => _observed.Add(id);
    }
}
