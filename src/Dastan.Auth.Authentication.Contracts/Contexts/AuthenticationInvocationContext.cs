using Dastan.Auth.Authentication.Contracts.Internal;
using Dastan.Auth.Authentication.Contracts.Routing;

namespace Dastan.Auth.Authentication.Contracts.Contexts;

/// <summary>Immutable invocation metadata. Does not establish authenticated identity.</summary>
public sealed class AuthenticationInvocationContext
{
    public AuthenticationInvocationContext(
        AuthenticationInvocationId invocationId,
        AuthenticationInvocationBinding binding,
        DateTimeOffset startedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(invocationId);
        ArgumentNullException.ThrowIfNull(binding);
        CanonicalSecurityTime.Validate(startedAtUtc, nameof(startedAtUtc));
        InvocationId = invocationId;
        Binding = binding;
        StartedAtUtc = startedAtUtc;
    }

    public AuthenticationInvocationId InvocationId { get; }
    public AuthenticationInvocationBinding Binding { get; }
    public DateTimeOffset StartedAtUtc { get; }
}
