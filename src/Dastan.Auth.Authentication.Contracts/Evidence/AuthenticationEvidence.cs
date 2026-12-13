using System.Collections.Frozen;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Internal;
using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.Evidence;

/// <summary>Immutable normalized evidence metadata for a resolved internal actor.</summary>
/// <remarks>Construction validates structure, not credential validity, identity binding or assurance.
/// Empty method evidence does not mean authentication did not happen. Method count does not imply MFA.</remarks>
public sealed class AuthenticationEvidence
{
    public const int MaxVerifiedMethodCount = 32;

    public AuthenticationEvidence(
        AuthenticationInvocationContext originInvocation,
        PrincipalReference principal,
        PrincipalKind principalKind,
        DateTimeOffset observedAtUtc,
        DateTimeOffset? authenticatedAtUtc,
        IEnumerable<AuthenticationMethodId> verifiedMethods)
    {
        ArgumentNullException.ThrowIfNull(originInvocation);
        ArgumentNullException.ThrowIfNull(principal);
        ArgumentNullException.ThrowIfNull(verifiedMethods);
        if (principal.IdentityDomainId != originInvocation.Binding.IdentityDomainId)
            throw new ArgumentException("Principal must belong to the invocation identity domain.", nameof(principal));
        if (!Enum.IsDefined(principalKind))
            throw new ArgumentOutOfRangeException(nameof(principalKind), principalKind, "Unknown principal kind.");
        CanonicalSecurityTime.Validate(observedAtUtc, nameof(observedAtUtc));
        if (observedAtUtc < originInvocation.StartedAtUtc)
            throw new ArgumentException("Observation must not precede invocation start.", nameof(observedAtUtc));
        if (authenticatedAtUtc is { } knownTime)
        {
            CanonicalSecurityTime.Validate(knownTime, nameof(authenticatedAtUtc));
            if (knownTime > observedAtUtc)
                throw new ArgumentException("Authentication must not follow observation.", nameof(authenticatedAtUtc));
        }

        VerifiedMethods = Snapshot(verifiedMethods);
        OriginInvocation = originInvocation;
        Principal = principal;
        PrincipalKind = principalKind;
        ObservedAtUtc = observedAtUtc;
        AuthenticatedAtUtc = authenticatedAtUtc;
    }

    public AuthenticationInvocationContext OriginInvocation { get; }
    public PrincipalReference Principal { get; }
    public PrincipalKind PrincipalKind { get; }
    public DateTimeOffset ObservedAtUtc { get; }
    public DateTimeOffset? AuthenticatedAtUtc { get; }
    public IReadOnlySet<AuthenticationMethodId> VerifiedMethods { get; }

    private static FrozenSet<AuthenticationMethodId> Snapshot(IEnumerable<AuthenticationMethodId> verifiedMethods)
    {
        var snapshot = new HashSet<AuthenticationMethodId>();
        foreach (var method in verifiedMethods)
        {
            if (snapshot.Count == MaxVerifiedMethodCount)
                throw new ArgumentException("Too many verified method entries.", nameof(verifiedMethods));
            if (method is null)
                throw new ArgumentException("Verified method entries must not be null.", nameof(verifiedMethods));
            if (!snapshot.Add(method))
                throw new ArgumentException("Duplicate verified method entry.", nameof(verifiedMethods));
        }
        return snapshot.ToFrozenSet();
    }
}
