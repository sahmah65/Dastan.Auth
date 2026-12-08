namespace Dastan.Auth.Authentication.Contracts.Capabilities;

/// <summary>Stable semantic capability identifier; not proof of registration or trust.</summary>
public sealed record AuthenticationCapabilityId
{
    public const int MaxLength = CapabilityContractValidation.MaxIdentifierLength;

    public AuthenticationCapabilityId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!CapabilityContractValidation.IsValidIdentifier(value))
            throw new ArgumentException("Invalid authentication capability identifier.", nameof(value));
        Value = value;
    }

    public string Value { get; }
}
