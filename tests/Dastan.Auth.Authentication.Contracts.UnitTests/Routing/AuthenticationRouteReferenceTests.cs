using Dastan.Auth.Authentication.Contracts.Routing;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Routing;

public sealed class AuthenticationRouteReferenceTests
{
    private static readonly AuthenticationRouteId RouteId = new(new Guid("12345678-1234-1234-1234-123456789abc"));
    private static readonly AuthenticationRouteRevision Revision = new(3);

    [Fact]
    public void EqualityIncludesRouteAndRevision()
    {
        var first = new AuthenticationRouteReference(RouteId, Revision);
        var equivalent = new AuthenticationRouteReference(new AuthenticationRouteId(RouteId.Value), new AuthenticationRouteRevision(3));
        Assert.Equal(first, equivalent);
        Assert.Equal(first.GetHashCode(), equivalent.GetHashCode());
        Assert.NotEqual(first, new AuthenticationRouteReference(RouteId, new AuthenticationRouteRevision(4)));
        Assert.NotEqual(first, new AuthenticationRouteReference(new AuthenticationRouteId(new Guid("12345678-1234-1234-1234-123456789abd")), Revision));
    }

    [Fact]
    public void RejectsNullMembers()
    {
        Assert.Throws<ArgumentNullException>(() => new AuthenticationRouteReference(null!, Revision));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationRouteReference(RouteId, null!));
    }
}
