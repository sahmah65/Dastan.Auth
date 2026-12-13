using Dastan.Auth.Authentication.Contracts.Internal;

namespace Dastan.Auth.Authentication.Contracts.Routing;

/// <summary>Semantic authentication use-case identity; not proof of host registration.</summary>
public sealed record AuthenticationEntryPointId
{
    public const int MaxLength = SemanticIdentifierValidation.MaxLength;

    public AuthenticationEntryPointId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!SemanticIdentifierValidation.IsValid(value))
            throw new ArgumentException("Invalid authentication entry point identifier.", nameof(value));
        Value = value;
    }

    public string Value { get; }
}
