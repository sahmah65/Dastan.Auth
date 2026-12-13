namespace Dastan.Auth.Authentication.Contracts.Contexts;

/// <summary>Logical authentication invocation correlation identifier. Construction does not establish trust.</summary>
public sealed record AuthenticationInvocationId
{
    public AuthenticationInvocationId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("The identifier must not be empty.", nameof(value));
        Value = value;
    }

    public Guid Value { get; }
}
