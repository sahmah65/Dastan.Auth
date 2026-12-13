using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes.OutcomeTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Capabilities;

public sealed class ExecutableCapabilityContractTests
{
    private sealed record RequestFixture(string Key);
    private sealed record CallbackFixture(string Key);

    [Fact]
    public void LocalSignInHasTypedTransportNeutralSignature() =>
        AssertSignature(typeof(ILocalCredentialSignIn<RequestFixture, AssertionFixture, InteractionFixture>), nameof(ILocalCredentialSignIn<RequestFixture, AssertionFixture, InteractionFixture>.SignInAsync), typeof(RequestFixture), typeof(Task<InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>>));

    [Fact]
    public void FederatedBeginHasTypedTransportNeutralSignature() =>
        AssertSignature(typeof(IFederatedInteractiveSignIn<RequestFixture, CallbackFixture, AssertionFixture, InteractionFixture>), nameof(IFederatedInteractiveSignIn<RequestFixture, CallbackFixture, AssertionFixture, InteractionFixture>.BeginAsync), typeof(RequestFixture), typeof(Task<InteractionStartOutcome<InteractionFixture>>));

    [Fact]
    public void FederatedCompleteHasTypedTransportNeutralSignature() =>
        AssertSignature(typeof(IFederatedInteractiveSignIn<RequestFixture, CallbackFixture, AssertionFixture, InteractionFixture>), nameof(IFederatedInteractiveSignIn<RequestFixture, CallbackFixture, AssertionFixture, InteractionFixture>.CompleteAsync), typeof(CallbackFixture), typeof(Task<InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>>));

    [Fact]
    public void AccessTokenHasTypedTransportNeutralSignature() =>
        AssertSignature(typeof(IAccessTokenValidator<RequestFixture, AssertionFixture>), nameof(IAccessTokenValidator<RequestFixture, AssertionFixture>.ValidateAsync), typeof(RequestFixture), typeof(Task<IdentityVerificationOutcome<AssertionFixture>>));

    [Fact]
    public void RenewalHasTypedTransportNeutralSignature() =>
        AssertSignature(typeof(ICredentialRenewal<RequestFixture>), nameof(ICredentialRenewal<RequestFixture>.RenewAsync), typeof(RequestFixture), typeof(Task<CredentialRenewalOutcome>));

    [Fact]
    public void StepUpHasTypedTransportNeutralSignature() =>
        AssertSignature(typeof(IProviderStepUp<RequestFixture, AssertionFixture, InteractionFixture>), nameof(IProviderStepUp<RequestFixture, AssertionFixture, InteractionFixture>.StepUpAsync), typeof(RequestFixture), typeof(Task<InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>>));

    [Fact]
    public void SignOutHasTypedTransportNeutralSignature() =>
        AssertSignature(typeof(IProviderSignOut<RequestFixture, InteractionFixture>), nameof(IProviderSignOut<RequestFixture, InteractionFixture>.SignOutAsync), typeof(RequestFixture), typeof(Task<ProviderSignOutOutcome<InteractionFixture>>));

    private static void AssertSignature(Type port, string methodName, Type request, Type result)
    {
        var method = Assert.Single(port.GetMethods(), candidate => candidate.Name == methodName);
        Assert.Equal(result, method.ReturnType);
        Assert.Equal<Type>([typeof(AuthenticationInvocationContext), request, typeof(CancellationToken)], method.GetParameters().Select(parameter => parameter.ParameterType).ToArray());
    }
}
