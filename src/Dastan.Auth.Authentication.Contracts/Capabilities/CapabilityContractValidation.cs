using System.Collections.Frozen;

namespace Dastan.Auth.Authentication.Contracts.Capabilities;

internal static class CapabilityContractValidation
{
    internal const int MaxCapabilityCount = 128;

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
