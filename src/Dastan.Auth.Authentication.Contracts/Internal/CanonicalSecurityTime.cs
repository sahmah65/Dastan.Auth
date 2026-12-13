namespace Dastan.Auth.Authentication.Contracts.Internal;

/// <summary>Structural instant validation only; runtime owns clocks, skew and freshness.</summary>
internal static class CanonicalSecurityTime
{
    internal static void Validate(DateTimeOffset value, string parameterName)
    {
        if (value.Offset != TimeSpan.Zero || value == default)
            throw new ArgumentException("A non-default UTC instant is required.", parameterName);
    }
}
