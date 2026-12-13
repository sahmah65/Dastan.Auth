using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Outcomes;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Transport-neutral, capability-specific port; the approved coordinator establishes invocation eligibility.</summary>
public interface ICredentialRenewal<TRequest> where TRequest : class
{
    Task<CredentialRenewalOutcome> RenewAsync(
        AuthenticationInvocationContext invocation, TRequest request,
        CancellationToken cancellationToken);
}
