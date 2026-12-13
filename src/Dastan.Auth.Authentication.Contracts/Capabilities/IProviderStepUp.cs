using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Outcomes;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Transport-neutral, capability-specific port; the approved coordinator establishes invocation eligibility.</summary>
public interface IProviderStepUp<TRequest, TAssertion, TInteraction>
    where TRequest : class where TAssertion : class where TInteraction : class
{
    Task<InteractiveIdentityOutcome<TAssertion, TInteraction>> StepUpAsync(
        AuthenticationInvocationContext invocation, TRequest request,
        CancellationToken cancellationToken);
}
