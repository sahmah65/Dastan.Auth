namespace Dastan.Auth.Authentication.Contracts.Internal;

/// <summary>Shared ASCII syntax; does not establish registration or trust.</summary>
internal static class SemanticIdentifierValidation
{
    internal const int MaxLength = 128;

    internal static bool IsValid(string value)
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
