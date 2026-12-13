using Dastan.Auth.Authentication.Contracts.Contexts;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Contexts;

public sealed class AuthenticationInvocationIdTests
{
    [Fact]
    public void RejectsEmpty() => Assert.Throws<ArgumentException>(() => new AuthenticationInvocationId(Guid.Empty));

    [Fact]
    public void PreservesValueAndEquality()
    {
        var value = new Guid("12345678-1234-1234-1234-123456789abc");
        var first = new AuthenticationInvocationId(value);
        var second = new AuthenticationInvocationId(value);
        Assert.Equal(value, first.Value);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, new AuthenticationInvocationId(new Guid("12345678-1234-1234-1234-123456789abd")));
    }
}
