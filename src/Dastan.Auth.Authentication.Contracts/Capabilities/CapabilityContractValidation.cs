using System.Collections.Frozen;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

internal static class CapabilityContractValidation
{
    internal const int MaxIdentifierLength = 128;
    internal const int MaxCapabilityCount = 128;

    // Keep this grammar aligned with AuthenticationProviderTypeId (AUTH1-01).
    internal static bool IsValidIdentifier(string value)
    {
        if (value.Length is 0 or > MaxIdentifierLength)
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

    internal static FrozenSet<AuthenticationCapabilityId> Snapshot(
        IEnumerable<AuthenticationCapabilityId> capabilities, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(capabilities, parameterName);
        var snapshot = new HashSet<AuthenticationCapabilityId>();
        foreach (var capability in capabilities)
        {
            if (snapshot.Count == MaxCapabilityCount)
                throw new ArgumentException("Too many capability entries.", parameterName);
            if (capability is null)
                throw new ArgumentException("Capability entries must not be null.", parameterName);
            if (!snapshot.Add(capability))
                throw new ArgumentException("Duplicate capability entry.", parameterName);
        }
        return snapshot.ToFrozenSet();
    }
}
