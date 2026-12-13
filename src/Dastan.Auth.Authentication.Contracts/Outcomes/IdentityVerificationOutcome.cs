using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Evidence;

namespace Dastan.Auth.Authentication.Contracts.Outcomes;

/// <summary>Closed operation-specific result. Correlation is metadata, not proof of trust.</summary>
public abstract class IdentityVerificationOutcome<TAssertion>
    where TAssertion : class
{
    private IdentityVerificationOutcome(AuthenticationInvocationId invocationId)
    {
        ArgumentNullException.ThrowIfNull(invocationId);
        InvocationId = invocationId;
    }

    public AuthenticationInvocationId InvocationId { get; }

    public sealed class Verified : IdentityVerificationOutcome<TAssertion>
    {
        public Verified(VerifiedProviderAssertion<TAssertion> assertion)
            : base((assertion ?? throw new ArgumentNullException(nameof(assertion))).Invocation.InvocationId)
        {
            Assertion = assertion;
        }

        public VerifiedProviderAssertion<TAssertion> Assertion { get; }
    }

    public sealed class Failed : IdentityVerificationOutcome<TAssertion>
    {
        public Failed(AuthenticationInvocationId invocationId, AuthenticationFailure failure)
            : base(invocationId)
        {
            ArgumentNullException.ThrowIfNull(failure);
            Failure = failure;
        }

        public AuthenticationFailure Failure { get; }
    }
}
