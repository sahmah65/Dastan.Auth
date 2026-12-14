using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Outcomes;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;

internal abstract record LocalRequest
{
    private LocalRequest() { }
    internal sealed record Initial(FixtureInput Input) : LocalRequest;
    internal sealed record Continuation(FixtureInteraction Interaction) : LocalRequest;
}
internal sealed record LocalAssertion(string Store, string AccountKey, DateTimeOffset? AuthenticatedAtUtc);

internal sealed class LocalFixtureAdapter(FixtureTransaction<LocalAssertion> transaction)
    : ILocalCredentialSignIn<LocalRequest, LocalAssertion, FixtureInteraction>
{
    internal int CallCount { get; private set; }
    internal int DispatchCount { get; private set; }
    internal CancellationToken LastToken { get; private set; }

    public Task<InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>> SignInAsync(
        AuthenticationInvocationContext invocation, LocalRequest request, CancellationToken cancellationToken)
    {
        CallCount++;
        LastToken = cancellationToken;
        InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction> Failed(AuthenticationFailure failure) =>
            new InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>.Failed(invocation.InvocationId, failure);
        if (cancellationToken.IsCancellationRequested)
            return Task.FromResult(Failed(FixtureScenario.Cancelled));
        DispatchCount++;
        if (!transaction.IsCurrent(invocation))
            return Task.FromResult(Failed(FixtureScenario.Stale));
        if (request is LocalRequest.Initial initial)
        {
            if (initial.Input == FixtureInput.AdditionalInteraction)
            {
                var interaction = transaction.Begin(invocation);
                return Task.FromResult<InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>>(interaction is null
                    ? Failed(FixtureScenario.Rejected)
                    : new InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>.InteractionRequired(invocation.InvocationId, interaction));
            }
            if (initial.Input != FixtureInput.Accepted)
            {
                transaction.Reject(invocation);
                return Task.FromResult(Failed(initial.Input switch
                {
                    FixtureInput.Unsupported => FixtureScenario.Unsupported,
                    FixtureInput.Unavailable => FixtureScenario.Unavailable,
                    _ => FixtureScenario.Rejected
                }));
            }
        }
        else if (request is not LocalRequest.Continuation { Interaction: not null })
            return Task.FromResult(Failed(FixtureScenario.Rejected));

        var assertion = transaction.Issue(invocation, FixtureIdentityResolver.LocalAccount,
            (request as LocalRequest.Continuation)?.Interaction);
        return Task.FromResult<InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>>(assertion is null
            ? Failed(FixtureScenario.Rejected)
            : new InteractiveIdentityOutcome<LocalAssertion, FixtureInteraction>.Verified(assertion));
    }
}
