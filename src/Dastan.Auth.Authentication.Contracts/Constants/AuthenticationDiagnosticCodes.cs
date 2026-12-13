using System.Collections.Frozen;
using Dastan.Auth.Authentication.Contracts.Outcomes;

namespace Dastan.Auth.Authentication.Contracts.Constants;

/// <summary>Built-in diagnostic identities. Extension codes require approved runtime registration.</summary>
public static class AuthenticationDiagnosticCodes
{
    public static readonly AuthenticationDiagnosticCode CredentialMissing =
        new("auth.credential.missing");

    public static readonly AuthenticationDiagnosticCode CredentialRejected =
        new("auth.credential.rejected");

    public static readonly AuthenticationDiagnosticCode IdentityRejected =
        new("auth.identity.rejected");

    public static readonly AuthenticationDiagnosticCode InvocationNotEligible =
        new("auth.invocation.not-eligible");

    public static readonly AuthenticationDiagnosticCode CapabilityUnsupported =
        new("auth.capability.unsupported");

    public static readonly AuthenticationDiagnosticCode ConfigurationInvalid =
        new("auth.configuration.invalid");

    public static readonly AuthenticationDiagnosticCode BindingStale =
        new("auth.binding.stale");

    public static readonly AuthenticationDiagnosticCode DependencyUnavailable =
        new("auth.dependency.unavailable");

    public static readonly AuthenticationDiagnosticCode CancelledBeforeEffect =
        new("auth.operation.cancelled-before-effect");

    public static readonly AuthenticationDiagnosticCode OutcomeUncertain =
        new("auth.operation.outcome-uncertain");

    private static readonly FrozenDictionary<AuthenticationDiagnosticCode, AuthenticationFailureKind> ExpectedKinds =
        new Dictionary<AuthenticationDiagnosticCode, AuthenticationFailureKind>
        {
            [CredentialMissing] = AuthenticationFailureKind.NoCredential,
            [CredentialRejected] = AuthenticationFailureKind.Rejected,
            [IdentityRejected] = AuthenticationFailureKind.Rejected,
            [InvocationNotEligible] = AuthenticationFailureKind.NotEligible,
            [CapabilityUnsupported] = AuthenticationFailureKind.Unsupported,
            [ConfigurationInvalid] = AuthenticationFailureKind.Misconfigured,
            [BindingStale] = AuthenticationFailureKind.StaleBinding,
            [DependencyUnavailable] = AuthenticationFailureKind.Unavailable,
            [CancelledBeforeEffect] = AuthenticationFailureKind.CancelledBeforeEffect,
            [OutcomeUncertain] = AuthenticationFailureKind.OutcomeUncertain,
        }.ToFrozenDictionary();

    internal static bool TryGetExpectedKind(AuthenticationDiagnosticCode code, out AuthenticationFailureKind kind) =>
        ExpectedKinds.TryGetValue(code, out kind);
}
