using Dastan.Auth.Identity.Contracts;
using Xunit;

namespace Dastan.Auth.Identity.Contracts.UnitTests;

public sealed class IdentityDomainIdTests
{
    [Fact]
    public void EmptyGuidIsRejected() =>
        Assert.Throws<ArgumentException>(() => new IdentityDomainId(Guid.Empty));

    [Fact]
    public void EqualValuesHaveEqualIdentityAndHashCode()
    {
        var value = new Guid("12345678-1234-1234-1234-123456789abc");
        var first = new IdentityDomainId(value);
        var second = new IdentityDomainId(value);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.Equal(value, first.Value);
    }

    [Fact]
    public void DifferentValuesAreUnequal() =>
        Assert.NotEqual(new IdentityDomainId(new Guid("12345678-1234-1234-1234-123456789abc")),
            new IdentityDomainId(new Guid("12345678-1234-1234-1234-123456789abd")));
}
