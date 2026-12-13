namespace Dastan.Auth.Authentication.Contracts.Grants;

/// <summary>Opaque preparation reference, not a credential, grant ID or proof of commitment.</summary>
public sealed record CredentialRenewalPreparationId
{
    public CredentialRenewalPreparationId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("The identifier must not be empty.", nameof(value));
        Value = value;
    }

    public Guid Value { get; }
}
