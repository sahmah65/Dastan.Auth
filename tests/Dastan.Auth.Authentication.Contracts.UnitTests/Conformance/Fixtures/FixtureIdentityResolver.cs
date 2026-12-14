using Dastan.Auth.Authentication.Contracts.Evidence;
using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;

internal sealed record FixtureResolvedIdentity(PrincipalReference Principal, bool Enabled, DateTimeOffset? AuthenticatedAtUtc, AuthenticationMethodId Method);

// Explicit synthetic mappings, not account correlation based on email or display name.
internal sealed class FixtureIdentityResolver(bool enabled = true, bool includeBinding = true)
{
    internal static readonly AuthenticationMethodId LocalMethod = new("test.local-method");
    internal static readonly AuthenticationMethodId FederatedMethod = new("test.federated-method");
    internal static readonly LocalAssertion LocalAccount = new("test-store", "local-account", FixtureScenario.Start);
    internal static readonly FederatedAssertion FederatedAccount = new("https://issuer.example.invalid", "federated-subject", FixtureScenario.Start.AddHours(-2));
    internal static readonly FederatedAssertion OtherAccount = new(FederatedAccount.Issuer, "other-subject", FixtureScenario.Start);

    internal FixtureResolvedIdentity? ResolveLocal(IdentityDomainId domain, LocalAssertion assertion) =>
        includeBinding && domain == FixtureScenario.Domain && assertion.Store == LocalAccount.Store && assertion.AccountKey == LocalAccount.AccountKey
            ? new FixtureResolvedIdentity(FixtureScenario.Principal, enabled, assertion.AuthenticatedAtUtc, LocalMethod) : null;

    internal FixtureResolvedIdentity? ResolveFederated(IdentityDomainId domain, FederatedAssertion assertion)
    {
        if (!includeBinding || domain != FixtureScenario.Domain || assertion.Issuer != FederatedAccount.Issuer)
            return null;
        var principal = assertion.Subject == FederatedAccount.Subject ? FixtureScenario.Principal
            : assertion.Subject == OtherAccount.Subject ? FixtureScenario.OtherPrincipal : null;
        return principal is null ? null : new FixtureResolvedIdentity(principal, enabled, assertion.AuthenticatedAtUtc, FederatedMethod);
    }
}
