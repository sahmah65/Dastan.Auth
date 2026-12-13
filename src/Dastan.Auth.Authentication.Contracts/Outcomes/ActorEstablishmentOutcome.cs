using Dastan.Auth.Authentication.Contracts.Contexts;

namespace Dastan.Auth.Authentication.Contracts.Outcomes;

/// <summary>Closed operation-specific result. Correlation is metadata, not proof of trust.</summary>
public abstract class ActorEstablishmentOutcome
{
    private ActorEstablishmentOutcome(AuthenticationInvocationId invocationId)
    {
        ArgumentNullException.ThrowIfNull(invocationId);
        InvocationId = invocationId;
    }

    public AuthenticationInvocationId InvocationId { get; }

    public sealed class Established : ActorEstablishmentOutcome
    {
        public Established(AuthenticatedActorContext context)
            : base((context ?? throw new ArgumentNullException(nameof(context))).Evidence.OriginInvocation.InvocationId)
        {
            Context = context;
        }

        public AuthenticatedActorContext Context { get; }
    }

    public sealed class Failed : ActorEstablishmentOutcome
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
