using Dastan.Auth.Authentication.Contracts.Routing;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Routing;

public sealed class AuthenticationRouteIdTests
{
    [Fact]
    public void PreservesNonEmptyGuidAndValueEquality()
    {
        var value = new Guid("12345678-1234-1234-1234-123456789abc");
        var first = new AuthenticationRouteId(value);
        Assert.Equal(value, first.Value);
        Assert.Equal(first, new AuthenticationRouteId(value));
        Assert.NotEqual(first, new AuthenticationRouteId(new Guid("12345678-1234-1234-1234-123456789abd")));
    }

    [Fact]
    public void RejectsEmptyGuid() =>
        Assert.Throws<ArgumentException>(() => new AuthenticationRouteId(Guid.Empty));
}
