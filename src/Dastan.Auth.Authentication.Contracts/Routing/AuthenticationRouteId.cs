namespace Dastan.Auth.Authentication.Contracts.Routing;

/// <summary>Opaque non-empty route identity; not evidence of approval.</summary>
public sealed record AuthenticationRouteId
{
    public AuthenticationRouteId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("The identifier must not be empty.", nameof(value));
        Value = value;
    }

    public Guid Value { get; }
}
