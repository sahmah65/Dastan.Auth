using Dastan.Auth.Authentication.Contracts.Providers;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Providers;

public sealed class AuthenticationProviderReferenceTests
{
    private static readonly Guid FirstId = new("12345678-1234-1234-1234-123456789abc");
    private static readonly Guid SecondId = new("12345678-1234-1234-1234-123456789abd");

    private static AuthenticationProviderReference Create(Guid id, long revision) =>
        new(new AuthenticationProviderInstanceId(id), new ProviderSecurityRevision(revision));

    [Fact]
    public void SameInstanceAndRevisionHaveValueEquality()
    {
        var first = Create(FirstId, 1);
        var second = Create(FirstId, 1);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void DifferentInstanceOrRevisionIsUnequal()
    {
        var first = Create(FirstId, 1);
        Assert.NotEqual(first, Create(FirstId, 2));
        Assert.NotEqual(first, Create(SecondId, 1));
    }

    [Fact]
    public void MissingComponentsAreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderReference(null!, new ProviderSecurityRevision(1)));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderReference(new AuthenticationProviderInstanceId(FirstId), null!));
    }
}
