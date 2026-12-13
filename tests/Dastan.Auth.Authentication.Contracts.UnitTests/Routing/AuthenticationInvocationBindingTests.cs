using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Providers;
using Dastan.Auth.Identity.Contracts;
using Dastan.Auth.Authentication.Contracts.Routing;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Routing;

public sealed class AuthenticationInvocationBindingTests
{
    private static readonly AuthenticationRouteId RouteId = new(new Guid("12345678-1234-1234-1234-123456789abc"));
    private static readonly AuthenticationEntryPointId EntryPoint = new("personnel.employee-sign-in");
    private static readonly IdentityDomainId Domain = new(new Guid("12345678-1234-1234-1234-123456789abd"));
    private static readonly AuthenticationProviderInstanceId Instance = new(new Guid("12345678-1234-1234-1234-123456789abe"));
    private static readonly AuthenticationProviderInstanceId OtherInstance = new(new Guid("12345678-1234-1234-1234-123456789abf"));
    private static readonly IdentityDomainId OtherDomain = new(new Guid("12345678-1234-1234-1234-123456789ac0"));
    private static readonly AuthenticationProviderKitId KitId = new("test.oidc");
    private static readonly AuthenticationCapabilityId SignIn = AuthenticationCapabilities.FederatedInteractiveSignIn;
    private static readonly AuthenticationCapabilityId Renewal = AuthenticationCapabilities.CredentialRenewal;
    private static readonly AuthenticationCapabilityId SignOut = AuthenticationCapabilities.ProviderSignOut;

    private static AuthenticationRouteDescriptor Route(bool enabled = true, long revision = 3, AuthenticationProviderInstanceId? instance = null, IdentityDomainId? domain = null, AuthenticationCapabilityId? capability = null) =>
        new(new AuthenticationRouteReference(RouteId, new AuthenticationRouteRevision(revision)), EntryPoint, domain ?? Domain, instance ?? Instance, capability ?? SignIn, enabled);

    private static AuthenticationProviderDescriptor Provider(AuthenticationProviderStatus status = AuthenticationProviderStatus.Enabled, long revision = 5, AuthenticationProviderInstanceId? instance = null) =>
        new(instance ?? Instance, AuthenticationProviderTypes.Oidc, Domain, new ProviderSecurityRevision(revision), status, "ورود سازمانی");

    private static AuthenticationProviderKitDescriptor Kit() => new(KitId, AuthenticationProviderTypes.Oidc, [SignIn, Renewal]);

    private static AuthenticationProviderCapabilitySet Configured(AuthenticationProviderDescriptor provider, AuthenticationProviderKitDescriptor kit) => new(provider, kit, [SignIn]);

    [Fact]
    public void PreservesExactSelection()
    {
        var route = Route();
        var provider = Provider();
        var kit = Kit();
        var binding = new AuthenticationInvocationBinding(route, provider, kit, Configured(provider, kit));
        Assert.Equal(route.Reference, binding.RouteReference);
        Assert.Equal(route.EntryPointId, binding.EntryPointId);
        Assert.Equal(Domain, binding.IdentityDomainId);
        Assert.Equal(provider.Reference, binding.ProviderReference);
        Assert.Equal(KitId, binding.KitId);
        Assert.Equal(SignIn, binding.CapabilityId);
    }

    [Fact]
    public void RejectsNullArguments()
    {
        var route = Route();
        var provider = Provider();
        var kit = Kit();
        var set = Configured(provider, kit);
        Assert.Throws<ArgumentNullException>(() => new AuthenticationInvocationBinding(null!, provider, kit, set));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationInvocationBinding(route, null!, kit, set));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationInvocationBinding(route, provider, null!, set));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationInvocationBinding(route, provider, kit, null!));
    }

    [Fact]
    public void RejectsDisabledRoute()
    {
        var provider = Provider();
        var kit = Kit();
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(enabled: false), provider, kit, Configured(provider, kit)));
    }

    [Theory]
    [InlineData(AuthenticationProviderStatus.Draft)]
    [InlineData(AuthenticationProviderStatus.Disabled)]
    [InlineData(AuthenticationProviderStatus.Retired)]
    public void RejectsNonEnabledProvider(AuthenticationProviderStatus status)
    {
        var provider = Provider(status);
        var kit = Kit();
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(), provider, kit, Configured(provider, kit)));
    }

    [Fact]
    public void RejectsDifferentRouteProviderInstance()
    {
        var provider = Provider();
        var kit = Kit();
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(instance: OtherInstance), provider, kit, Configured(provider, kit)));
    }

    [Fact]
    public void RejectsDifferentIdentityDomain()
    {
        var provider = Provider();
        var kit = Kit();
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(domain: OtherDomain), provider, kit, Configured(provider, kit)));
    }

    [Fact]
    public void RejectsSetFromAnotherInstanceEvenWithSameRevision()
    {
        var provider = Provider();
        var kit = Kit();
        var set = Configured(Provider(instance: OtherInstance), kit);
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(), provider, kit, set));
    }

    [Theory]
    [InlineData(4L)]
    [InlineData(6L)]
    public void RejectsSetFromDifferentRevision(long revision)
    {
        var provider = Provider();
        var kit = Kit();
        var set = Configured(Provider(revision: revision), kit);
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(), provider, kit, set));
    }

    [Fact]
    public void RejectsSubstitutedKitWithSameTypeAndCapabilities()
    {
        var provider = Provider();
        var kit = Kit();
        var otherKit = new AuthenticationProviderKitDescriptor(new AuthenticationProviderKitId("test.other-oidc"), kit.TypeId, kit.SupportedCapabilities);
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(), provider, otherKit, Configured(provider, kit)));
    }

    [Fact]
    public void RejectsKitTypeMismatchEvenWithSameKitId()
    {
        var provider = Provider();
        var kit = Kit();
        var otherKit = new AuthenticationProviderKitDescriptor(KitId, AuthenticationProviderTypes.Local, kit.SupportedCapabilities);
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(), provider, otherKit, Configured(provider, kit)));
    }

    [Fact]
    public void RejectsSupportedButUnconfiguredCapability()
    {
        var provider = Provider();
        var kit = Kit();
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(capability: Renewal), provider, kit, Configured(provider, kit)));
    }

    [Fact]
    public void RejectsUnsupportedRequiredCapabilityEvenWhenPreviouslyConfigured()
    {
        var provider = Provider();
        var kit = Kit();
        var changedKit = new AuthenticationProviderKitDescriptor(KitId, kit.TypeId, [Renewal]);
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(), provider, changedKit, Configured(provider, kit)));
    }

    [Fact]
    public void RejectsEntireIncompatibleSetEvenWhenRequiredCapabilityMatches()
    {
        var provider = Provider();
        var kit = Kit();
        var set = new AuthenticationProviderCapabilitySet(provider, kit, [SignIn, Renewal]);
        var changedKit = new AuthenticationProviderKitDescriptor(KitId, kit.TypeId, [SignIn, SignOut]);
        Assert.Throws<ArgumentException>(() => new AuthenticationInvocationBinding(Route(), provider, changedKit, set));
    }

    [Fact]
    public void RouteRevisionIsIndependentOfProviderRevision()
    {
        var provider = Provider();
        var kit = Kit();
        var set = Configured(provider, kit);
        var first = new AuthenticationInvocationBinding(Route(), provider, kit, set);
        var second = new AuthenticationInvocationBinding(Route(revision: 4), provider, kit, set);
        Assert.Equal(first.ProviderReference, second.ProviderReference);
        Assert.NotEqual(first.RouteReference, second.RouteReference);
    }

    [Fact]
    public void AcceptsStructurallyCompatibleCustomCapabilityWithoutProvingRegistration()
    {
        var provider = Provider();
        var custom = new AuthenticationCapabilityId("company.custom-sign-in");
        var kit = new AuthenticationProviderKitDescriptor(new AuthenticationProviderKitId("company.custom-oidc"), provider.TypeId, [custom]);
        var binding = new AuthenticationInvocationBinding(Route(capability: custom), provider, kit, new AuthenticationProviderCapabilitySet(provider, kit, [custom]));
        Assert.Equal(custom, binding.CapabilityId);
    }

    [Theory]
    [InlineData(typeof(AuthenticationEntryPointId))]
    [InlineData(typeof(AuthenticationRouteId))]
    [InlineData(typeof(AuthenticationRouteRevision))]
    [InlineData(typeof(AuthenticationRouteReference))]
    [InlineData(typeof(AuthenticationRouteDescriptor))]
    [InlineData(typeof(AuthenticationInvocationBinding))]
    public void PublicPropertiesAreGetOnly(Type type) =>
        Assert.All(type.GetProperties(), property => Assert.Null(property.SetMethod));

    [Fact]
    public void BindingExposesOnlyDesignedMetadata()
    {
        string[] expected = [nameof(AuthenticationInvocationBinding.RouteReference), nameof(AuthenticationInvocationBinding.EntryPointId), nameof(AuthenticationInvocationBinding.IdentityDomainId), nameof(AuthenticationInvocationBinding.ProviderReference), nameof(AuthenticationInvocationBinding.KitId), nameof(AuthenticationInvocationBinding.CapabilityId)];
        var actual = typeof(AuthenticationInvocationBinding).GetProperties().Select(property => property.Name);
        Assert.Equal(expected.Order(StringComparer.Ordinal), actual.Order(StringComparer.Ordinal));
    }
}
