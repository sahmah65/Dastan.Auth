using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Grants;

namespace Dastan.Auth.Authentication.Contracts.Outcomes;

/// <summary>Closed operation-specific result. Correlation is metadata, not proof of trust.</summary>
public abstract class CredentialRenewalOutcome
{
    private CredentialRenewalOutcome(AuthenticationInvocationId invocationId)
    {
        ArgumentNullException.ThrowIfNull(invocationId);
        InvocationId = invocationId;
    }

    public AuthenticationInvocationId InvocationId { get; }

    public sealed class Prepared : CredentialRenewalOutcome
    {
        public Prepared(AuthenticationInvocationId invocationId, CredentialRenewalPreparationId preparationId)
            : base(invocationId)
        {
            ArgumentNullException.ThrowIfNull(preparationId);
            PreparationId = preparationId;
        }

        public CredentialRenewalPreparationId PreparationId { get; }
    }

    public sealed class Failed : CredentialRenewalOutcome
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
