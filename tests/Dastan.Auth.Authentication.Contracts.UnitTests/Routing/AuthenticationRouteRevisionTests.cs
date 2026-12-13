using Dastan.Auth.Authentication.Contracts.Routing;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Routing;

public sealed class AuthenticationRouteRevisionTests
{
    [Theory]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(long.MaxValue)]
    public void PreservesPositiveRevision(long value)
    {
        var revision = new AuthenticationRouteRevision(value);
        Assert.Equal(value, revision.Value);
        Assert.Equal(revision, new AuthenticationRouteRevision(value));
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void RejectsNonPositiveRevision(long value) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new AuthenticationRouteRevision(value));
}
