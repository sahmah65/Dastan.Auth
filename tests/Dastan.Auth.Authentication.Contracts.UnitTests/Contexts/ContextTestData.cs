using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Evidence;
using Dastan.Auth.Authentication.Contracts.Providers;
using Dastan.Auth.Authentication.Contracts.Routing;
using Dastan.Auth.Authentication.Contracts.Sessions;
using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Contexts;

internal static class ContextTestData
{
    internal static readonly DateTimeOffset Start = new(2026, 12, 10, 8, 0, 0, TimeSpan.Zero);
    internal static readonly DateTimeOffset Observed = Start.AddMinutes(1);
    internal static readonly DateTimeOffset Validated = Observed.AddMinutes(10);
    internal static readonly IdentityDomainId Domain = new(new Guid("12345678-1234-1234-1234-123456789abc"));
    internal static readonly PrincipalId Id = new(new Guid("12345678-1234-1234-1234-123456789abd"));
    internal static readonly PrincipalReference Principal = new(Domain, Id);
    internal static readonly AuthenticationInvocationId InvocationId = new(new Guid("12345678-1234-1234-1234-123456789abe"));
    internal static readonly ApplicationSessionId SessionId = new(new Guid("12345678-1234-1234-1234-123456789abf"));
    internal static readonly AuthenticationMethodId Method = new("test.password");

    internal static AuthenticationInvocationBinding CreateBinding()
    {
        var provider = new AuthenticationProviderDescriptor(new AuthenticationProviderInstanceId(new Guid("12345678-1234-1234-1234-123456789ac0")), AuthenticationProviderTypes.Oidc, Domain, new ProviderSecurityRevision(5), AuthenticationProviderStatus.Enabled, "ورود سازمانی");
        var capability = AuthenticationCapabilities.FederatedInteractiveSignIn;
        var kit = new AuthenticationProviderKitDescriptor(new AuthenticationProviderKitId("test.oidc"), provider.TypeId, [capability]);
        var route = new AuthenticationRouteDescriptor(new AuthenticationRouteReference(new AuthenticationRouteId(new Guid("12345678-1234-1234-1234-123456789ac1")), new AuthenticationRouteRevision(3)), new AuthenticationEntryPointId("test.sign-in"), Domain, provider.InstanceId, capability, true);
        return new AuthenticationInvocationBinding(route, provider, kit, new AuthenticationProviderCapabilitySet(provider, kit, [capability]));
    }

    internal static AuthenticationInvocationContext CreateInvocation() => new(InvocationId, CreateBinding(), Start);

    internal static AuthenticationEvidence CreateEvidence(PrincipalKind kind = PrincipalKind.UserAccount) => new(CreateInvocation(), Principal, kind, Observed, Start.AddHours(-2), [Method]);
}
