using Dastan.Auth.Authentication.Contracts.Contexts;

namespace Dastan.Auth.Authentication.Contracts.Outcomes;

/// <summary>Closed operation-specific result. Correlation is metadata, not proof of trust.</summary>
public abstract class ProviderSignOutOutcome<TInteraction>
    where TInteraction : class
{
    private ProviderSignOutOutcome(AuthenticationInvocationId invocationId)
    {
        ArgumentNullException.ThrowIfNull(invocationId);
        InvocationId = invocationId;
    }

    public AuthenticationInvocationId InvocationId { get; }

    public sealed class Acknowledged : ProviderSignOutOutcome<TInteraction>
    {
        public Acknowledged(AuthenticationInvocationId invocationId)
            : base(invocationId)
        {
        }
    }

    public sealed class InteractionRequired : ProviderSignOutOutcome<TInteraction>
    {
        public InteractionRequired(AuthenticationInvocationId invocationId, TInteraction interaction)
            : base(invocationId)
        {
            ArgumentNullException.ThrowIfNull(interaction);
            Interaction = interaction;
        }

        public TInteraction Interaction { get; }
    }

    public sealed class Failed : ProviderSignOutOutcome<TInteraction>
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
