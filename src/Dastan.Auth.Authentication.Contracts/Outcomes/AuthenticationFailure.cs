using Dastan.Auth.Authentication.Contracts.Constants;

namespace Dastan.Auth.Authentication.Contracts.Outcomes;

/// <summary>Structured internal diagnostic without credentials or public error text.</summary>
public sealed class AuthenticationFailure
{
    public AuthenticationFailure(AuthenticationFailureKind kind, AuthenticationDiagnosticCode code)
    {
        ArgumentNullException.ThrowIfNull(code);
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown authentication failure kind.");
        if (AuthenticationDiagnosticCodes.TryGetExpectedKind(code, out var expectedKind) && kind != expectedKind)
            throw new ArgumentException("The built-in diagnostic code is incompatible with the failure kind.", nameof(code));

        Kind = kind;
        Code = code;
    }

    public AuthenticationFailureKind Kind { get; }

    public AuthenticationDiagnosticCode Code { get; }
}
