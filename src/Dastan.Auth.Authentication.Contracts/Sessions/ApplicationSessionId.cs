namespace Dastan.Auth.Authentication.Contracts.Sessions;

/// <summary>Application session reference, not a credential. Construction does not establish trust.</summary>
public sealed record ApplicationSessionId
{
    public ApplicationSessionId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("The identifier must not be empty.", nameof(value));
        Value = value;
    }

    public Guid Value { get; }
}
