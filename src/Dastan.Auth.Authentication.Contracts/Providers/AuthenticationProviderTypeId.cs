using Dastan.Auth.Authentication.Contracts.Internal;

namespace Dastan.Auth.Authentication.Contracts.Providers;

/// <summary>A case-sensitive semantic mechanism identifier, not a provider registration.</summary>
public sealed record AuthenticationProviderTypeId
{
    public const int MaxLength = SemanticIdentifierValidation.MaxLength;

    public AuthenticationProviderTypeId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!SemanticIdentifierValidation.IsValid(value))
            throw new ArgumentException("Invalid authentication provider type identifier.", nameof(value));
        Value = value;
    }

    public string Value { get; }
}
