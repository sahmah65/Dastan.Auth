namespace Dastan.Auth.Identity.Contracts;

/// <summary>An opaque, non-empty identity. Construction does not establish trust.</summary>
public sealed record IdentityDomainId
{
    public IdentityDomainId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("The identifier must not be empty.", nameof(value));
        Value = value;
    }

    public Guid Value { get; }
}
