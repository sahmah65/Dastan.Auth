using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Grants;
using Dastan.Auth.Authentication.Contracts.Outcomes;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;

internal sealed record FixtureCredential(bool Accepted);
internal sealed record FixtureRenewalRequest(bool LoseResponse);
internal sealed record FixtureSignOutRequest(bool ProviderAvailable);

internal sealed class AccessTokenFixtureAdapter(FixtureTransaction<FederatedAssertion> transaction)
    : IAccessTokenValidator<FixtureCredential, FederatedAssertion>
{
    public Task<IdentityVerificationOutcome<FederatedAssertion>> ValidateAsync(AuthenticationInvocationContext invocation,
        FixtureCredential credential, CancellationToken cancellationToken)
    {
        var failure = cancellationToken.IsCancellationRequested ? FixtureScenario.Cancelled : FixtureScenario.Rejected;
        var assertion = !cancellationToken.IsCancellationRequested && credential.Accepted
            ? transaction.Issue(invocation, FixtureIdentityResolver.FederatedAccount) : null;
        return Task.FromResult<IdentityVerificationOutcome<FederatedAssertion>>(assertion is null
            ? new IdentityVerificationOutcome<FederatedAssertion>.Failed(invocation.InvocationId, failure)
            : new IdentityVerificationOutcome<FederatedAssertion>.Verified(assertion));
    }
}

internal sealed class StepUpFixtureAdapter(FixtureTransaction<FederatedAssertion> transaction, FederatedAssertion assertion)
    : IProviderStepUp<FixtureCredential, FederatedAssertion, FixtureInteraction>
{
    public Task<InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>> StepUpAsync(AuthenticationInvocationContext invocation,
        FixtureCredential request, CancellationToken cancellationToken)
    {
        var failure = cancellationToken.IsCancellationRequested ? FixtureScenario.Cancelled : FixtureScenario.Rejected;
        var verified = !cancellationToken.IsCancellationRequested && request.Accepted ? transaction.Issue(invocation, assertion) : null;
        return Task.FromResult<InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>>(verified is null
            ? new InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>.Failed(invocation.InvocationId, failure)
            : new InteractiveIdentityOutcome<FederatedAssertion, FixtureInteraction>.Verified(verified));
    }
}

internal sealed class RenewalFixtureAdapter : ICredentialRenewal<FixtureRenewalRequest>
{
    internal int DispatchCount { get; private set; }
    public Task<CredentialRenewalOutcome> RenewAsync(AuthenticationInvocationContext invocation,
        FixtureRenewalRequest request, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromResult<CredentialRenewalOutcome>(new CredentialRenewalOutcome.Failed(invocation.InvocationId, FixtureScenario.Cancelled));
        DispatchCount++;
        return Task.FromResult<CredentialRenewalOutcome>(request.LoseResponse
            ? new CredentialRenewalOutcome.Failed(invocation.InvocationId, FixtureScenario.Uncertain)
            : new CredentialRenewalOutcome.Prepared(invocation.InvocationId, FixtureScenario.Preparation));
    }
}

internal sealed class SignOutFixtureAdapter : IProviderSignOut<FixtureSignOutRequest, FixtureInteraction>
{
    internal int CallCount { get; private set; }
    public Task<ProviderSignOutOutcome<FixtureInteraction>> SignOutAsync(AuthenticationInvocationContext invocation,
        FixtureSignOutRequest request, CancellationToken cancellationToken)
    {
        CallCount++;
        return Task.FromResult<ProviderSignOutOutcome<FixtureInteraction>>(cancellationToken.IsCancellationRequested
            ? new ProviderSignOutOutcome<FixtureInteraction>.Failed(invocation.InvocationId, FixtureScenario.Cancelled)
            : request.ProviderAvailable
                ? new ProviderSignOutOutcome<FixtureInteraction>.Acknowledged(invocation.InvocationId)
                : new ProviderSignOutOutcome<FixtureInteraction>.Failed(invocation.InvocationId, FixtureScenario.Unavailable));
    }
}

// State only for the conformance experiment; no durable grant commit, revocation or real session.
internal sealed class FixtureLifecycleConsumer(AuthenticatedActorContext originalContext)
{
    internal AuthenticatedActorContext OriginalContext { get; } = originalContext;
    internal bool LocalSessionActive { get; private set; } = true;
    internal bool RequiresRecovery { get; private set; }
    internal CredentialRenewalPreparationId? Preparation { get; private set; }
    internal bool ProviderAcknowledged { get; private set; }

    internal async Task<CredentialRenewalOutcome> RenewAsync(ICredentialRenewal<FixtureRenewalRequest> port,
        AuthenticationInvocationContext invocation, FixtureRenewalRequest request, CancellationToken cancellationToken)
    {
        // Do not dispatch another renewal of the same fixture grant while recovery is required.
        if (RequiresRecovery)
            return new CredentialRenewalOutcome.Failed(invocation.InvocationId, FixtureScenario.Uncertain);
        var result = await port.RenewAsync(invocation, request, cancellationToken).ConfigureAwait(false);
        if (result is null || result.InvocationId != invocation.InvocationId)
        {
            RequiresRecovery = true;
            return new CredentialRenewalOutcome.Failed(invocation.InvocationId, FixtureScenario.Uncertain);
        }
        switch (result)
        {
            case CredentialRenewalOutcome.Prepared prepared:
                Preparation = prepared.PreparationId;
                break;
            case CredentialRenewalOutcome.Failed failed when failed.Failure.Kind == AuthenticationFailureKind.OutcomeUncertain:
                RequiresRecovery = true;
                break;
        }
        return result;
    }

    internal async Task<ProviderSignOutOutcome<FixtureInteraction>> SignOutAsync(IProviderSignOut<FixtureSignOutRequest, FixtureInteraction> port,
        AuthenticationInvocationContext invocation, FixtureSignOutRequest request, CancellationToken cancellationToken)
    {
        LocalSessionActive = false; // Independent fixture local effect, not real revocation.
        var result = await port.SignOutAsync(invocation, request, cancellationToken).ConfigureAwait(false);
        if (result is null || result.InvocationId != invocation.InvocationId)
            return new ProviderSignOutOutcome<FixtureInteraction>.Failed(invocation.InvocationId, FixtureScenario.Uncertain);
        ProviderAcknowledged = result is ProviderSignOutOutcome<FixtureInteraction>.Acknowledged;
        return result;
    }
}
