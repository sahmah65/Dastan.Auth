using Dastan.Auth.Authentication.Contracts.Internal;

namespace Dastan.Auth.Authentication.Contracts.Evidence;

/// <summary>Canonical method identity, not raw provider claims or proof of assurance.</summary>
public sealed record AuthenticationMethodId
{
    public const int MaxLength = SemanticIdentifierValidation.MaxLength;

    public AuthenticationMethodId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!SemanticIdentifierValidation.IsValid(value))
            throw new ArgumentException("Invalid authentication method identifier.", nameof(value));
        Value = value;
    }

    public string Value { get; }
}
