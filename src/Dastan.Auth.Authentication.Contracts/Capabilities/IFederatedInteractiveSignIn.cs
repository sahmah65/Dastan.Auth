using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Outcomes;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Transport-neutral, capability-specific port; the approved coordinator establishes invocation eligibility.</summary>
public interface IFederatedInteractiveSignIn<TStart, TCallback, TAssertion, TInteraction>
    where TStart : class where TCallback : class
    where TAssertion : class where TInteraction : class
{
    Task<InteractionStartOutcome<TInteraction>> BeginAsync(
        AuthenticationInvocationContext invocation, TStart request,
        CancellationToken cancellationToken);
    Task<InteractiveIdentityOutcome<TAssertion, TInteraction>> CompleteAsync(
        AuthenticationInvocationContext invocation, TCallback request,
        CancellationToken cancellationToken);
}
