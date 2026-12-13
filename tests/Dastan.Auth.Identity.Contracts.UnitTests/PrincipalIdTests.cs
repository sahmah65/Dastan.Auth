using Dastan.Auth.Identity.Contracts;
using Xunit;

namespace Dastan.Auth.Identity.Contracts.UnitTests;

public sealed class PrincipalIdTests
{
    [Fact]
    public void RejectsEmpty() => Assert.Throws<ArgumentException>(() => new PrincipalId(Guid.Empty));

    [Fact]
    public void PreservesValueAndEquality()
    {
        var value = new Guid("12345678-1234-1234-1234-123456789abc");
        var first = new PrincipalId(value);
        var second = new PrincipalId(value);
        Assert.Equal(value, first.Value);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, new PrincipalId(new Guid("12345678-1234-1234-1234-123456789abd")));
    }
}
