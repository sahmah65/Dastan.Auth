using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Evidence;

namespace Dastan.Auth.Authentication.Contracts.Outcomes;

/// <summary>Closed operation-specific result. Correlation is metadata, not proof of trust.</summary>
public abstract class InteractiveIdentityOutcome<TAssertion, TInteraction>
    where TAssertion : class
    where TInteraction : class
{
    private InteractiveIdentityOutcome(AuthenticationInvocationId invocationId)
    {
        ArgumentNullException.ThrowIfNull(invocationId);
        InvocationId = invocationId;
    }

    public AuthenticationInvocationId InvocationId { get; }

    public sealed class Verified : InteractiveIdentityOutcome<TAssertion, TInteraction>
    {
        public Verified(VerifiedProviderAssertion<TAssertion> assertion)
            : base((assertion ?? throw new ArgumentNullException(nameof(assertion))).Invocation.InvocationId)
        {
            Assertion = assertion;
        }

        public VerifiedProviderAssertion<TAssertion> Assertion { get; }
    }

    public sealed class InteractionRequired : InteractiveIdentityOutcome<TAssertion, TInteraction>
    {
        public InteractionRequired(AuthenticationInvocationId invocationId, TInteraction interaction)
            : base(invocationId)
        {
            ArgumentNullException.ThrowIfNull(interaction);
            Interaction = interaction;
        }

        public TInteraction Interaction { get; }
    }

    public sealed class Failed : InteractiveIdentityOutcome<TAssertion, TInteraction>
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
