namespace Dastan.Auth.Authentication.Contracts.Providers;

/// <summary>A positive security version scoped to one configured provider instance.</summary>
public sealed record ProviderSecurityRevision
{
    public ProviderSecurityRevision(long value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        Value = value;
    }

    public long Value { get; }
}
