using Dastan.Auth.Authentication.Contracts.Providers;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Providers;

public sealed class AuthenticationProviderInstanceIdTests
{
    [Fact]
    public void EmptyGuidIsRejected() =>
        Assert.Throws<ArgumentException>(() => new AuthenticationProviderInstanceId(Guid.Empty));

    [Fact]
    public void EqualValuesHaveEqualIdentityAndHashCode()
    {
        var value = new Guid("12345678-1234-1234-1234-123456789abc");
        var first = new AuthenticationProviderInstanceId(value);
        var second = new AuthenticationProviderInstanceId(value);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.Equal(value, first.Value);
    }

    [Fact]
    public void DifferentValuesAreUnequal() =>
        Assert.NotEqual(new AuthenticationProviderInstanceId(new Guid("12345678-1234-1234-1234-123456789abc")),
            new AuthenticationProviderInstanceId(new Guid("12345678-1234-1234-1234-123456789abd")));
}
