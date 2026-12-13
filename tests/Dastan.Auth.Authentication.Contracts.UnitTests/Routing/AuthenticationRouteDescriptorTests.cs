using Dastan.Auth.Authentication.Contracts.Capabilities;
using Dastan.Auth.Authentication.Contracts.Constants;
using Dastan.Auth.Authentication.Contracts.Providers;
using Dastan.Auth.Identity.Contracts;
using Dastan.Auth.Authentication.Contracts.Routing;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Routing;

public sealed class AuthenticationRouteDescriptorTests
{
    private static readonly AuthenticationRouteReference Reference = new(new AuthenticationRouteId(new Guid("12345678-1234-1234-1234-123456789abc")), new AuthenticationRouteRevision(1));
    private static readonly AuthenticationEntryPointId EntryPoint = new("personnel.employee-sign-in");
    private static readonly IdentityDomainId Domain = new(new Guid("12345678-1234-1234-1234-123456789abd"));
    private static readonly AuthenticationProviderInstanceId Instance = new(new Guid("12345678-1234-1234-1234-123456789abe"));
    private static readonly AuthenticationCapabilityId Capability = AuthenticationCapabilities.FederatedInteractiveSignIn;

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PreservesMetadataIncludingDisabledState(bool isEnabled)
    {
        var route = new AuthenticationRouteDescriptor(Reference, EntryPoint, Domain, Instance, Capability, isEnabled);
        Assert.Equal(Reference, route.Reference);
        Assert.Equal(EntryPoint, route.EntryPointId);
        Assert.Equal(Domain, route.IdentityDomainId);
        Assert.Equal(Instance, route.ProviderInstanceId);
        Assert.Equal(Capability, route.CapabilityId);
        Assert.Equal(isEnabled, route.IsEnabled);
    }

    [Fact]
    public void RejectsNullMembers()
    {
        Assert.Throws<ArgumentNullException>(() => new AuthenticationRouteDescriptor(null!, EntryPoint, Domain, Instance, Capability, true));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationRouteDescriptor(Reference, null!, Domain, Instance, Capability, true));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationRouteDescriptor(Reference, EntryPoint, null!, Instance, Capability, true));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationRouteDescriptor(Reference, EntryPoint, Domain, null!, Capability, true));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationRouteDescriptor(Reference, EntryPoint, Domain, Instance, null!, true));
    }

    [Fact]
    public void DescriptorIdentityUsesExplicitReference()
    {
        var first = new AuthenticationRouteDescriptor(Reference, EntryPoint, Domain, Instance, Capability, true);
        var second = new AuthenticationRouteDescriptor(Reference, EntryPoint, Domain, Instance, Capability, true);
        Assert.NotSame(first, second);
        Assert.Equal(first.Reference, second.Reference);
    }
}
