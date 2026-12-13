using Dastan.Auth.Identity.Contracts;
using Xunit;

namespace Dastan.Auth.Identity.Contracts.UnitTests;

public sealed class PrincipalReferenceTests
{
    private static readonly IdentityDomainId Domain = new(new Guid("12345678-1234-1234-1234-123456789abc"));
    private static readonly PrincipalId Id = new(new Guid("12345678-1234-1234-1234-123456789abd"));

    [Fact]
    public void RejectsMissingDomain() => Assert.Throws<ArgumentNullException>(() => new PrincipalReference(null!, Id));

    [Fact]
    public void RejectsMissingPrincipal() => Assert.Throws<ArgumentNullException>(() => new PrincipalReference(Domain, null!));

    [Fact]
    public void BothComponentsDetermineEquality()
    {
        var first = new PrincipalReference(Domain, Id);
        var second = new PrincipalReference(new IdentityDomainId(Domain.Value), new PrincipalId(Id.Value));
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.Equal(Domain, first.IdentityDomainId);
        Assert.Equal(Id, first.PrincipalId);
        Assert.NotEqual(first, new PrincipalReference(new IdentityDomainId(Id.Value), Id));
        Assert.NotEqual(first, new PrincipalReference(Domain, new PrincipalId(Domain.Value)));
    }

    [Fact]
    public void PropertiesAreGetOnly() => Assert.All(typeof(PrincipalReference).GetProperties(), property => Assert.Null(property.SetMethod));

    [Fact]
    public void PrincipalKindValuesAreStable()
    {
        Assert.Equal(1, (int)PrincipalKind.UserAccount);
        Assert.Equal(2, (int)PrincipalKind.Workload);
    }
}
