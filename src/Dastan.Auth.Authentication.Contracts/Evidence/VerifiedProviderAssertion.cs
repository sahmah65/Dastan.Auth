using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Internal;

namespace Dastan.Auth.Authentication.Contracts.Evidence;

/// <summary>Invocation-bound envelope for approved adapter-owned verified facts; construction alone does not establish trust.</summary>
/// <remarks>The assertion payload must be safely owned or immutable and contain no raw credentials.</remarks>
public sealed class VerifiedProviderAssertion<TAssertion> where TAssertion : class
{
    public VerifiedProviderAssertion(AuthenticationInvocationContext invocation, DateTimeOffset observedAtUtc, TAssertion assertion)
    {
        ArgumentNullException.ThrowIfNull(invocation);
        ArgumentNullException.ThrowIfNull(assertion);
        CanonicalSecurityTime.Validate(observedAtUtc, nameof(observedAtUtc));
        if (observedAtUtc < invocation.StartedAtUtc)
            throw new ArgumentException("Observation must not precede invocation start.", nameof(observedAtUtc));

        Invocation = invocation;
        ObservedAtUtc = observedAtUtc;
        Assertion = assertion;
    }

    public AuthenticationInvocationContext Invocation { get; }

    public DateTimeOffset ObservedAtUtc { get; }

    public TAssertion Assertion { get; }
}
