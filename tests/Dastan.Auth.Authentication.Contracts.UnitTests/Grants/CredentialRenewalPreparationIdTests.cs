using Dastan.Auth.Authentication.Contracts.Grants;
using Dastan.Auth.Authentication.Contracts.Contexts;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Grants;

public sealed class CredentialRenewalPreparationIdTests
{
    [Fact]
    public void RejectsEmptyGuid() => Assert.Throws<ArgumentException>(() => new CredentialRenewalPreparationId(Guid.Empty));

    [Fact]
    public void HasValueEquality()
    {
        var value = new Guid("12345678-1234-1234-1234-123456789abc");
        var first = new CredentialRenewalPreparationId(value);
        Assert.Equal(value, first.Value);
        Assert.Equal(first, new CredentialRenewalPreparationId(value));
        Assert.NotEqual(first, new CredentialRenewalPreparationId(new Guid("12345678-1234-1234-1234-123456789abd")));
    }

    [Fact]
    public void IsNotAnInvocationIdentifier() => Assert.False(typeof(AuthenticationInvocationId).IsAssignableFrom(typeof(CredentialRenewalPreparationId)));
}
