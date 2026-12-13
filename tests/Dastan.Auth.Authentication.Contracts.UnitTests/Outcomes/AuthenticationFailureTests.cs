using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes;

public sealed class AuthenticationFailureTests
{
    [Fact]
    public void BuiltInCodesAreStableAndDistinct()
    {
        Assert.Equal(new AuthenticationDiagnosticCode("auth.credential.missing"), AuthenticationDiagnosticCodes.CredentialMissing);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.credential.rejected"), AuthenticationDiagnosticCodes.CredentialRejected);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.identity.rejected"), AuthenticationDiagnosticCodes.IdentityRejected);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.invocation.not-eligible"), AuthenticationDiagnosticCodes.InvocationNotEligible);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.capability.unsupported"), AuthenticationDiagnosticCodes.CapabilityUnsupported);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.configuration.invalid"), AuthenticationDiagnosticCodes.ConfigurationInvalid);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.binding.stale"), AuthenticationDiagnosticCodes.BindingStale);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.dependency.unavailable"), AuthenticationDiagnosticCodes.DependencyUnavailable);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.operation.cancelled-before-effect"), AuthenticationDiagnosticCodes.CancelledBeforeEffect);
        Assert.Equal(new AuthenticationDiagnosticCode("auth.operation.outcome-uncertain"), AuthenticationDiagnosticCodes.OutcomeUncertain);
    }

    [Theory]
    [InlineData("auth.credential.missing", AuthenticationFailureKind.NoCredential)]
    [InlineData("auth.credential.rejected", AuthenticationFailureKind.Rejected)]
    [InlineData("auth.identity.rejected", AuthenticationFailureKind.Rejected)]
    [InlineData("auth.invocation.not-eligible", AuthenticationFailureKind.NotEligible)]
    [InlineData("auth.capability.unsupported", AuthenticationFailureKind.Unsupported)]
    [InlineData("auth.configuration.invalid", AuthenticationFailureKind.Misconfigured)]
    [InlineData("auth.binding.stale", AuthenticationFailureKind.StaleBinding)]
    [InlineData("auth.dependency.unavailable", AuthenticationFailureKind.Unavailable)]
    [InlineData("auth.operation.cancelled-before-effect", AuthenticationFailureKind.CancelledBeforeEffect)]
    [InlineData("auth.operation.outcome-uncertain", AuthenticationFailureKind.OutcomeUncertain)]
    public void EnforcesBuiltInMapping(string value, AuthenticationFailureKind expectedKind)
    {
        var code = new AuthenticationDiagnosticCode(value);
        var failure = new AuthenticationFailure(expectedKind, code);
        Assert.Equal(expectedKind, failure.Kind);
        Assert.Same(code, failure.Code);
        foreach (var other in Enum.GetValues<AuthenticationFailureKind>())
        {
            if (other != expectedKind)
                Assert.Throws<ArgumentException>(() => new AuthenticationFailure(other, code));
        }
    }

    [Theory]
    [InlineData(AuthenticationFailureKind.NoCredential, 1)]
    [InlineData(AuthenticationFailureKind.Rejected, 2)]
    [InlineData(AuthenticationFailureKind.NotEligible, 3)]
    [InlineData(AuthenticationFailureKind.Unsupported, 4)]
    [InlineData(AuthenticationFailureKind.Misconfigured, 5)]
    [InlineData(AuthenticationFailureKind.StaleBinding, 6)]
    [InlineData(AuthenticationFailureKind.Unavailable, 7)]
    [InlineData(AuthenticationFailureKind.CancelledBeforeEffect, 8)]
    [InlineData(AuthenticationFailureKind.OutcomeUncertain, 9)]
    public void CustomCodesAreRepresentableAndKindsAreStable(AuthenticationFailureKind kind, int expectedValue)
    {
        var custom = new AuthenticationDiagnosticCode("company.custom-failure");
        var failure = new AuthenticationFailure(kind, custom);
        Assert.Equal(kind, failure.Kind);
        Assert.Equal(expectedValue, (int)kind);
        Assert.Same(custom, failure.Code);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10)]
    public void RejectsUnknownKind(int kind) => Assert.Throws<ArgumentOutOfRangeException>(() => new AuthenticationFailure((AuthenticationFailureKind)kind, AuthenticationDiagnosticCodes.CredentialRejected));

    [Fact]
    public void RejectsNullCode() => Assert.Throws<ArgumentNullException>(() => new AuthenticationFailure(AuthenticationFailureKind.Rejected, null!));

    [Fact]
    public void FailurePropertiesAreGetOnly() => Assert.All(typeof(AuthenticationFailure).GetProperties(), property => Assert.Null(property.SetMethod));
}
