using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Outcomes;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;

internal sealed record FederatedStart;
internal sealed record FederatedCallback(FixtureInteraction Interaction);
internal sealed record FederatedAssertion(string Issuer, string Subject, DateTimeOffset? AuthenticatedAtUtc);

// OIDC-shaped only: no protocol handling, tokens, state/nonce/PKCE, cryptography or network.
internal sealed class FederatedFixtureAdapter(FixtureTransaction<FederatedAssertion> transaction, FederatedAssertion assertion)
    : IFederatedInteractiveSignIn<FederatedStart, FederatedCallback, FederatedAssertion, FixtureInteraction>
{
    internal int CallCount { get; private set; }

    public Task<InteractionStartOutcome<FixtureInteraction>> BeginAsync(AuthenticationInvocationContext invocation,
        FederatedStart request, CancellationToken cancellationToken)
    {
        CallCount++;
        if (cancellationToken.IsCancellationRequested)
            return Task.FromResult<InteractionStartOutcome<FixtureInteraction>>(new InteractionStartOutcome<FixtureInteraction>.Failed(invocation.InvocationId, FixtureScenario.Cancelled));
        var interaction = transaction.Begin(invocation);
        return Task.FromResult<InteractionStartOutcome<FixtureInteraction>>(interaction is null
            ? new InteractionStartOutcome<FixtureInteraction>.Failed(invocation.InvocationId, FixtureScenario.Rejected)
            : new InteractionStartOutcome<FixtureInteraction>.InteractionRequired(invocation.InvocationId, interaction));
    }

    public Task<InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>> CompleteAsync(AuthenticationInvocationContext invocation,
        FederatedCallback request, CancellationToken cancellationToken)
    {
        CallCount++;
        InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction> Failed(AuthenticationFailure failure) =>
            new InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>.Failed(invocation.InvocationId, failure);
        if (cancellationToken.IsCancellationRequested)
            return Task.FromResult(Failed(FixtureScenario.Cancelled));
        if (!transaction.IsCurrent(invocation))
            return Task.FromResult(Failed(FixtureScenario.Stale));
        var verified = request.Interaction is null ? null : transaction.Issue(invocation, assertion, request.Interaction);
        return Task.FromResult<InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>>(verified is null
            ? Failed(FixtureScenario.Rejected)
            : new InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>.Verified(verified));
    }
}
