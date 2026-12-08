namespace Dastan.Auth.Authentication.Contracts.Providers;

/// <summary>A case-sensitive semantic mechanism identifier, not a provider registration.</summary>
public sealed record AuthenticationProviderTypeId
{
    public const int MaxLength = 128;

    public AuthenticationProviderTypeId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!IsValid(value))
            throw new ArgumentException("Invalid authentication provider type identifier.", nameof(value));
        Value = value;
    }

    public string Value { get; }

    private static bool IsValid(string value)
    {
        if (value.Length is 0 or > MaxLength)
            return false;

        var atSegmentStart = true;
        var previousWasHyphen = false;
        foreach (var character in value)
        {
            if (atSegmentStart)
            {
                if (character is not (>= 'a' and <= 'z'))
                    return false;
                atSegmentStart = false;
                previousWasHyphen = false;
            }
            else if (character == '.')
            {
                if (previousWasHyphen)
                    return false;
                atSegmentStart = true;
            }
            else if (character is (>= 'a' and <= 'z') or (>= '0' and <= '9') or '-')
            {
                previousWasHyphen = character == '-';
            }
            else
            {
                return false;
            }
        }

        return !atSegmentStart && !previousWasHyphen;
    }
}
