using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Providers;
using Dastan.Auth.Identity.Contracts;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Capabilities;

public sealed class AuthenticationProviderCapabilitySetTests
{
    private static readonly AuthenticationProviderInstanceId Instance = new(new Guid("12345678-1234-1234-1234-123456789abc"));
    private static readonly IdentityDomainId Domain = new(new Guid("12345678-1234-1234-1234-123456789abd"));
    private static readonly AuthenticationProviderTypeId Oidc = new("oidc");
    private static readonly AuthenticationProviderKitId KitId = new("dastan.aspnetcore.oidc");
    private static readonly AuthenticationCapabilityId SignIn = new("federated-interactive-sign-in");
    private static readonly AuthenticationCapabilityId Renewal = new("credential-renewal");
    private static readonly AuthenticationCapabilityId Logout = new("provider-sign-out");

    private static AuthenticationProviderDescriptor Provider(AuthenticationProviderStatus status = AuthenticationProviderStatus.Enabled, long revision = 1, AuthenticationProviderInstanceId? instance = null) =>
        new(instance ?? Instance, Oidc, Domain, new ProviderSecurityRevision(revision), status, "ورود سازمانی");

    private static AuthenticationProviderKitDescriptor Kit() => new(KitId, Oidc, [SignIn, Renewal]);

    [Fact]
    public void BindsExactProviderRevisionAndSelectedKit()
    {
        var provider = Provider(revision: 5);
        var kit = Kit();
        var set = new AuthenticationProviderCapabilitySet(provider, kit, [SignIn]);
        Assert.Equal(provider.Reference, set.ProviderReference);
        Assert.NotEqual(Provider(revision: 6).Reference, set.ProviderReference);
        Assert.Equal(KitId, set.KitId);
        Assert.True(set.IsConfigured(new AuthenticationCapabilityId(SignIn.Value)));
        Assert.True(kit.Supports(Renewal));
        Assert.False(set.IsConfigured(Renewal));
    }

    [Fact]
    public void RejectsNullInputsAndQuery()
    {
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderCapabilitySet(null!, Kit(), [SignIn]));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderCapabilitySet(Provider(), null!, [SignIn]));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderCapabilitySet(Provider(), Kit(), null!));
        var set = new AuthenticationProviderCapabilitySet(Provider(), Kit(), [SignIn]);
        Assert.Throws<ArgumentNullException>(() => set.IsConfigured(null!));
    }

    [Fact]
    public void RejectsIncompatibleKitTypeEvenWhenCapabilityMatches()
    {
        var kit = new AuthenticationProviderKitDescriptor(new AuthenticationProviderKitId("local.kit"), new AuthenticationProviderTypeId("local"), [SignIn]);
        Assert.Throws<ArgumentException>("kit", () => new AuthenticationProviderCapabilitySet(Provider(), kit, [SignIn]));
    }

    [Fact]
    public void RejectsUnsupportedConfigurationRatherThanDroppingEntries()
    {
        Assert.Throws<ArgumentException>("configuredCapabilities", () => new AuthenticationProviderCapabilitySet(Provider(), Kit(), [SignIn, Logout]));
    }

    [Fact]
    public void RejectsDuplicateAndNullEntries()
    {
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderCapabilitySet(Provider(), Kit(), [SignIn, new AuthenticationCapabilityId(SignIn.Value)]));
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderCapabilitySet(Provider(), Kit(), [SignIn, null!]));
    }

    [Fact]
    public void EnabledProviderCannotHaveEmptySet() =>
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderCapabilitySet(Provider(), Kit(), []));

    [Theory]
    [InlineData(AuthenticationProviderStatus.Draft)]
    [InlineData(AuthenticationProviderStatus.Disabled)]
    [InlineData(AuthenticationProviderStatus.Retired)]
    public void NonEnabledProviderMayHaveEmptyMetadata(AuthenticationProviderStatus status) =>
        Assert.Empty(new AuthenticationProviderCapabilitySet(Provider(status), Kit(), []).ConfiguredCapabilities);

    [Theory]
    [InlineData(AuthenticationProviderStatus.Disabled)]
    [InlineData(AuthenticationProviderStatus.Retired)]
    public void MembershipOfHistoricalMetadataDoesNotDependOnStatus(AuthenticationProviderStatus status)
    {
        var set = new AuthenticationProviderCapabilitySet(Provider(status), Kit(), [SignIn]);
        Assert.True(set.IsConfigured(SignIn));
    }

    [Fact]
    public void IndependentInstancesCanSelectDifferentSubsets()
    {
        var kit = Kit();
        var first = new AuthenticationProviderCapabilitySet(Provider(), kit, [SignIn]);
        var other = new AuthenticationProviderInstanceId(new Guid("12345678-1234-1234-1234-123456789abe"));
        var second = new AuthenticationProviderCapabilitySet(Provider(instance: other), kit, [SignIn, Renewal]);
        Assert.NotEqual(first.ProviderReference, second.ProviderReference);
        Assert.False(first.IsConfigured(Renewal));
        Assert.True(second.IsConfigured(Renewal));
    }

    [Fact]
    public void SourceMutationCannotChangeSnapshot()
    {
        var source = new List<AuthenticationCapabilityId> { SignIn };
        var set = new AuthenticationProviderCapabilitySet(Provider(), Kit(), source);
        source.Add(Renewal);
        source.Remove(SignIn);
        Assert.True(set.IsConfigured(SignIn));
        Assert.False(set.IsConfigured(Renewal));
        if (set.ConfiguredCapabilities is ISet<AuthenticationCapabilityId> mutableView)
            Assert.Throws<NotSupportedException>(() => mutableView.Add(Renewal));
        Assert.False(set.IsConfigured(Renewal));
    }

    [Fact]
    public void EnforcesCollectionLimit()
    {
        var ids = Enumerable.Range(0, 129).Select(i => new AuthenticationCapabilityId(FormattableString.Invariant($"cap{i}"))).ToArray();
        var kit = new AuthenticationProviderKitDescriptor(KitId, Oidc, ids.Take(128));
        var set = new AuthenticationProviderCapabilitySet(Provider(), kit, ids.Take(128));
        Assert.Equal(128, set.ConfiguredCapabilities.Count);
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderCapabilitySet(Provider(), kit, ids));
    }

    [Fact]
    public void CustomDeclarationDoesNotImplyRegistration()
    {
        var custom = new AuthenticationCapabilityId("company.unregistered");
        var kit = new AuthenticationProviderKitDescriptor(KitId, Oidc, [custom]);
        Assert.True(new AuthenticationProviderCapabilitySet(Provider(), kit, [custom]).IsConfigured(custom));
    }

    [Fact]
    public void MembershipIsOrderIndependent()
    {
        var first = new AuthenticationProviderCapabilitySet(Provider(), Kit(), [SignIn, Renewal]);
        var second = new AuthenticationProviderCapabilitySet(Provider(), Kit(), [Renewal, SignIn]);
        Assert.True(first.ConfiguredCapabilities.SetEquals(second.ConfiguredCapabilities));
    }
}
