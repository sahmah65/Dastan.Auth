using Dastan.Auth.Authentication.Contracts.Sessions;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Sessions;

public sealed class ApplicationSessionIdTests
{
    [Fact]
    public void RejectsEmpty() => Assert.Throws<ArgumentException>(() => new ApplicationSessionId(Guid.Empty));

    [Fact]
    public void PreservesValueAndEquality()
    {
        var value = new Guid("12345678-1234-1234-1234-123456789abc");
        var first = new ApplicationSessionId(value);
        var second = new ApplicationSessionId(value);
        Assert.Equal(value, first.Value);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, new ApplicationSessionId(new Guid("12345678-1234-1234-1234-123456789abd")));
    }
}
