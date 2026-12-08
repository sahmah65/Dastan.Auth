using Dastan.Auth.Authentication.Contracts.Internal;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Stable semantic provider kit identifier; not proof of registration or trust.</summary>
public sealed record AuthenticationProviderKitId
{
    public const int MaxLength = SemanticIdentifierValidation.MaxLength;

    public AuthenticationProviderKitId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!SemanticIdentifierValidation.IsValid(value))
            throw new ArgumentException("Invalid authentication provider kit identifier.", nameof(value));
        Value = value;
    }

    public string Value { get; }
}
