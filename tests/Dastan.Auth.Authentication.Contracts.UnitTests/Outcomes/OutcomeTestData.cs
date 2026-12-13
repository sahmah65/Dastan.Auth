using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Evidence;
using Dastan.Auth.Authentication.Contracts.Grants;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes;

internal static class OutcomeTestData
{
    internal sealed record AssertionFixture(string Subject);
    internal sealed record InteractionFixture(string Step);

    internal static readonly InteractionFixture Interaction = new("test-interaction");
    internal static readonly AuthenticationFailure Rejected = new(AuthenticationFailureKind.Rejected, AuthenticationDiagnosticCodes.CredentialRejected);
    internal static readonly AuthenticationFailure Uncertain = new(AuthenticationFailureKind.OutcomeUncertain, AuthenticationDiagnosticCodes.OutcomeUncertain);
    internal static readonly CredentialRenewalPreparationId Preparation = new(new Guid("12345678-1234-1234-1234-123456789ac2"));

    internal static VerifiedProviderAssertion<AssertionFixture> CreateAssertion() => new(CreateInvocation(), Observed, new AssertionFixture("test-subject"));

    internal static AuthenticatedActorContext CreateActorContext() => new(CreateEvidence(), AuthenticationContextOrigin.DirectCredential, null, Validated);
}
