using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Evidence;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;

// Models an approved fixture ingress. Never use as a Trusted Context Factory.
internal sealed class FixtureActorConsumer<TAssertion>(FixtureTransaction<TAssertion> transaction,
    Func<IdentityDomainId, TAssertion, FixtureResolvedIdentity?> resolve) where TAssertion : class
{
    private ActorEstablishmentOutcome.Established? _issuedActor;

    // Test-owned result identity, not authorization or a production trust boundary.
    internal bool IsIssuedActor(ActorEstablishmentOutcome candidate) =>
        _issuedActor is not null && ReferenceEquals(_issuedActor, candidate) && transaction.IsCurrent(transaction.Expected);

    internal int ResolutionCount { get; private set; }
    internal int EstablishedCount { get; private set; }

    internal ActorEstablishmentOutcome? ConsumeInteractive<TInteraction>(InteractiveIdentityOutcome<TAssertion, TInteraction>? outcome,
        PrincipalReference? expectedPrincipal = null) where TInteraction : class
    {
        if (outcome is null || outcome.InvocationId != transaction.Expected.InvocationId)
            return Fail(FixtureScenario.Rejected);
        return outcome switch
        {
            InteractiveIdentityOutcome<TAssertion, TInteraction>.Verified verified => Establish(verified.Assertion, expectedPrincipal),
            InteractiveIdentityOutcome<TAssertion, TInteraction>.InteractionRequired => null,
            InteractiveIdentityOutcome<TAssertion, TInteraction>.Failed failed => Fail(failed.Failure),
            _ => Fail(FixtureScenario.Rejected)
        };
    }

    internal ActorEstablishmentOutcome ConsumeVerification(IdentityVerificationOutcome<TAssertion>? outcome)
    {
        if (outcome is null || outcome.InvocationId != transaction.Expected.InvocationId)
            return Fail(FixtureScenario.Rejected);
        return outcome switch
        {
            IdentityVerificationOutcome<TAssertion>.Verified verified => Establish(verified.Assertion, null),
            IdentityVerificationOutcome<TAssertion>.Failed failed => Fail(failed.Failure),
            _ => Fail(FixtureScenario.Rejected)
        };
    }

    private ActorEstablishmentOutcome Establish(VerifiedProviderAssertion<TAssertion> assertion, PrincipalReference? expectedPrincipal)
    {
        if (!transaction.Consume(assertion))
            return Fail(FixtureScenario.Rejected);
        ResolutionCount++;
        var identity = resolve(transaction.Expected.Binding.IdentityDomainId, assertion.Assertion);
        if (identity is null || !identity.Enabled || (expectedPrincipal is not null && identity.Principal != expectedPrincipal))
            return Fail(new AuthenticationFailure(AuthenticationFailureKind.Rejected, AuthenticationDiagnosticCodes.IdentityRejected));
        var evidence = new AuthenticationEvidence(assertion.Invocation, identity.Principal, PrincipalKind.UserAccount,
            assertion.ObservedAtUtc, identity.AuthenticatedAtUtc, [identity.Method]);
        var context = new AuthenticatedActorContext(evidence, AuthenticationContextOrigin.DirectCredential, null, assertion.ObservedAtUtc);
        EstablishedCount++;
        _issuedActor = new ActorEstablishmentOutcome.Established(context);
        return _issuedActor;
    }

    private ActorEstablishmentOutcome.Failed Fail(AuthenticationFailure failure) => new(transaction.Expected.InvocationId, failure);
}

internal static class FixtureLocalConsumer
{
    internal static async Task<ActorEstablishmentOutcome?> SignInAsync(
        ILocalCredentialSignIn<LocalRequest, LocalAssertion, FixtureInteraction> port,
        FixtureActorConsumer<LocalAssertion> consumer, AuthenticationInvocationContext invocation,
        LocalRequest request, CancellationToken cancellationToken)
    {
        var outcome = await port.SignInAsync(invocation, request, cancellationToken).ConfigureAwait(false);
        return consumer.ConsumeInteractive(outcome);
    }
}
