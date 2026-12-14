using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Grants;
using Dastan.Auth.Authentication.Contracts.Outcomes;
using Dastan.Auth.Authentication.Contracts.Providers;
using Dastan.Auth.Authentication.Contracts.Routing;
using Dastan.Auth.Authentication.Contracts.Sessions;
using Dastan.Auth.Identity.Contracts;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;

// Deterministic metadata only. None of these objects establishes production trust.
internal sealed record FixtureBindingOptions
{
    internal int Domain { get; init; } = 1;
    internal int Provider { get; init; } = 2;
    internal int Route { get; init; } = 3;
    internal int Invocation { get; init; } = 4;
    internal long ProviderRevision { get; init; } = 5;
    internal long RouteRevision { get; init; } = 3;
    internal string EntryPoint { get; init; } = "test.sign-in";
    internal string KitId { get; init; } = "test.oidc";
}

internal sealed class FixtureScenario
{
    internal static readonly DateTimeOffset Start = new(2026, 12, 14, 8, 0, 0, TimeSpan.Zero);
    internal static readonly DateTimeOffset Observed = Start.AddMinutes(1);
    internal static readonly IdentityDomainId Domain = new(Id(1));
    internal static readonly PrincipalReference Principal = new(Domain, new PrincipalId(Id(20)));
    internal static readonly PrincipalReference OtherPrincipal = new(Domain, new PrincipalId(Id(21)));
    internal static readonly ApplicationSessionId Session = new(Id(22));
    internal static readonly CredentialRenewalPreparationId Preparation = new(Id(23));
    internal static readonly AuthenticationFailure Rejected = new(AuthenticationFailureKind.Rejected, AuthenticationDiagnosticCodes.CredentialRejected);
    internal static readonly AuthenticationFailure Stale = new(AuthenticationFailureKind.StaleBinding, AuthenticationDiagnosticCodes.BindingStale);
    internal static readonly AuthenticationFailure Cancelled = new(AuthenticationFailureKind.CancelledBeforeEffect, AuthenticationDiagnosticCodes.CancelledBeforeEffect);
    internal static readonly AuthenticationFailure Unsupported = new(AuthenticationFailureKind.Unsupported, AuthenticationDiagnosticCodes.CapabilityUnsupported);
    internal static readonly AuthenticationFailure Unavailable = new(AuthenticationFailureKind.Unavailable, AuthenticationDiagnosticCodes.DependencyUnavailable);
    internal static readonly AuthenticationFailure Uncertain = new(AuthenticationFailureKind.OutcomeUncertain, AuthenticationDiagnosticCodes.OutcomeUncertain);

    internal FixtureScenario(AuthenticationCapabilityId capability, FixtureBindingOptions? options = null,
        AuthenticationCapabilityId[]? supported = null, AuthenticationCapabilityId[]? configured = null)
    {
        var local = capability == AuthenticationCapabilities.LocalCredentialSignIn;
        options ??= local ? new FixtureBindingOptions { Provider = 12, Route = 13, Invocation = 14, KitId = "test.local" } : new FixtureBindingOptions();
        var provider = new AuthenticationProviderDescriptor(new AuthenticationProviderInstanceId(Id(options.Provider)),
            local ? AuthenticationProviderTypes.Local : AuthenticationProviderTypes.Oidc,
            new IdentityDomainId(Id(options.Domain)), new ProviderSecurityRevision(options.ProviderRevision),
            AuthenticationProviderStatus.Enabled, "Test-only provider");
        Kit = new AuthenticationProviderKitDescriptor(new AuthenticationProviderKitId(options.KitId), provider.TypeId, supported ?? [capability]);
        Capabilities = new AuthenticationProviderCapabilitySet(provider, Kit, configured ?? [capability]);
        var route = new AuthenticationRouteDescriptor(new AuthenticationRouteReference(new AuthenticationRouteId(Id(options.Route)), new AuthenticationRouteRevision(options.RouteRevision)),
            new AuthenticationEntryPointId(options.EntryPoint), provider.IdentityDomainId, provider.InstanceId, capability, true);
        Invocation = new AuthenticationInvocationContext(new AuthenticationInvocationId(Id(options.Invocation)),
            new AuthenticationInvocationBinding(route, provider, Kit, Capabilities), Start);
    }

    internal AuthenticationProviderKitDescriptor Kit { get; }
    internal AuthenticationProviderCapabilitySet Capabilities { get; }
    internal AuthenticationInvocationContext Invocation { get; }

    internal static Guid Id(int number) => new(number, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1);

    internal static bool Matches(AuthenticationInvocationContext expected, AuthenticationInvocationContext actual) =>
        expected.InvocationId == actual.InvocationId && expected.StartedAtUtc == actual.StartedAtUtc
        && expected.Binding.RouteReference == actual.Binding.RouteReference
        && expected.Binding.EntryPointId == actual.Binding.EntryPointId
        && expected.Binding.IdentityDomainId == actual.Binding.IdentityDomainId
        && expected.Binding.ProviderReference == actual.Binding.ProviderReference
        && expected.Binding.KitId == actual.Binding.KitId
        && expected.Binding.CapabilityId == actual.Binding.CapabilityId;
}
