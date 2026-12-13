namespace Dastan.Auth.Identity.Contracts;

/// <summary>Opaque persistent principal identifier. Construction does not establish trust.</summary>
public sealed record PrincipalId
{
    public PrincipalId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("The identifier must not be empty.", nameof(value));
        Value = value;
    }

    public Guid Value { get; }
}
