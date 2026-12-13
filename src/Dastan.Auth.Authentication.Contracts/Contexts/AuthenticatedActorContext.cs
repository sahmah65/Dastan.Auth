using Dastan.Auth.Authentication.Contracts.Evidence;
using Dastan.Auth.Authentication.Contracts.Internal;
using Dastan.Auth.Authentication.Contracts.Sessions;
using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.Contexts;

/// <summary>Request/use-case scoped authenticated actor metadata; not an authorization grant.</summary>
/// <remarks>Only authoritative runtime validation can establish trust. SessionId denotes the
/// application session validated as the basis of this context, not an upstream or provider session.</remarks>
public sealed class AuthenticatedActorContext
{
    public AuthenticatedActorContext(
        AuthenticationEvidence evidence,
        AuthenticationContextOrigin origin,
        ApplicationSessionId? sessionId,
        DateTimeOffset validatedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        if (!Enum.IsDefined(origin))
            throw new ArgumentOutOfRangeException(nameof(origin), origin, "Unknown context origin.");
        if (origin == AuthenticationContextOrigin.ApplicationSession)
            ArgumentNullException.ThrowIfNull(sessionId);
        if (origin == AuthenticationContextOrigin.DirectCredential && sessionId is not null)
            throw new ArgumentException("A direct credential context must not contain an application session identifier.", nameof(sessionId));
        CanonicalSecurityTime.Validate(validatedAtUtc, nameof(validatedAtUtc));
        if (validatedAtUtc < evidence.ObservedAtUtc)
            throw new ArgumentException("Validation must not precede evidence observation.", nameof(validatedAtUtc));

        Evidence = evidence;
        Origin = origin;
        SessionId = sessionId;
        ValidatedAtUtc = validatedAtUtc;
    }

    public AuthenticationEvidence Evidence { get; }
    public AuthenticationContextOrigin Origin { get; }
    public ApplicationSessionId? SessionId { get; }
    public DateTimeOffset ValidatedAtUtc { get; }
    public PrincipalReference Principal => Evidence.Principal;
    public PrincipalKind PrincipalKind => Evidence.PrincipalKind;
}
