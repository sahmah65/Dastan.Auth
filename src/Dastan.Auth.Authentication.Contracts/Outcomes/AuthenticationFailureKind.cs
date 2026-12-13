namespace Dastan.Auth.Authentication.Contracts.Outcomes;

/// <summary>Failure semantics, not an instruction to retry or a public error message.</summary>
public enum AuthenticationFailureKind
{
    NoCredential = 1,
    Rejected = 2,
    NotEligible = 3,
    Unsupported = 4,
    Misconfigured = 5,
    StaleBinding = 6,
    Unavailable = 7,
    CancelledBeforeEffect = 8,
    OutcomeUncertain = 9
}
