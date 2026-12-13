using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Outcomes;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Transport-neutral, capability-specific port; the approved coordinator establishes invocation eligibility.</summary>
public interface IAccessTokenValidator<TCredential, TAssertion>
    where TCredential : class where TAssertion : class
{
    Task<IdentityVerificationOutcome<TAssertion>> ValidateAsync(
        AuthenticationInvocationContext invocation, TCredential credential,
        CancellationToken cancellationToken);
}
