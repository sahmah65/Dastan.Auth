namespace Dastan.Auth.Authentication.Contracts.Routing;

/// <summary>A positive revision scoped to a route, independent of provider revision.</summary>
/// <remarks>Monotonicity and non-reuse are enforced by authoritative configuration persistence.</remarks>
public sealed record AuthenticationRouteRevision
{
    public AuthenticationRouteRevision(long value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        Value = value;
    }

    public long Value { get; }
}
