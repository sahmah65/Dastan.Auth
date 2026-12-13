using Dastan.Auth.Authentication.Contracts.Internal;

namespace Dastan.Auth.Authentication.Contracts.Outcomes;

/// <summary>Stable diagnostic identity; not a localized message or proof of registration.</summary>
public sealed record AuthenticationDiagnosticCode
{
    public const int MaxLength = SemanticIdentifierValidation.MaxLength;

    public AuthenticationDiagnosticCode(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!SemanticIdentifierValidation.IsValid(value))
            throw new ArgumentException("Invalid authentication diagnostic code.", nameof(value));
        Value = value;
    }

    public string Value { get; }
}
