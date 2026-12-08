using Dastan.Auth.Authentication.Contracts.Internal;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Stable semantic capability identifier; not proof of registration or trust.</summary>
public sealed record AuthenticationCapabilityId
{
    public const int MaxLength = SemanticIdentifierValidation.MaxLength;

    public AuthenticationCapabilityId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!SemanticIdentifierValidation.IsValid(value))
            throw new ArgumentException("Invalid authentication capability identifier.", nameof(value));
        Value = value;
    }

    public string Value { get; }
}
