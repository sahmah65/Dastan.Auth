using Dastan.Auth.Authentication.Contracts.Providers;
using Dastan.Auth.Identity.Contracts;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Providers;

public sealed class AuthenticationProviderDescriptorTests
{
    private static readonly AuthenticationProviderInstanceId Instance = new(new Guid("12345678-1234-1234-1234-123456789abc"));
    private static readonly AuthenticationProviderTypeId Type = new("oidc");
    private static readonly IdentityDomainId Domain = new(new Guid("12345678-1234-1234-1234-123456789abd"));
    private static readonly ProviderSecurityRevision Revision = new(1);

    private static AuthenticationProviderDescriptor Create(string displayName = "Corporate SSO", AuthenticationProviderStatus status = AuthenticationProviderStatus.Draft) =>
        new(Instance, Type, Domain, Revision, status, displayName);

    [Theory]
    [InlineData("local", "Local accounts")]
    [InlineData("oidc", "Corporate SSO")]
    [InlineData("oidc", "ورود یکپارچه سازمانی")]
    [InlineData("company.custom-auth", "Custom")]
    public void PreservesValidMetadata(string type, string label)
    {
        var descriptor = new AuthenticationProviderDescriptor(Instance, new AuthenticationProviderTypeId(type), Domain, Revision, AuthenticationProviderStatus.Draft, label);
        Assert.Equal(label, descriptor.DisplayName);
        Assert.Equal(type, descriptor.TypeId.Value);
        Assert.Equal(Domain, descriptor.IdentityDomainId);
        Assert.Equal(new AuthenticationProviderReference(Instance, Revision), descriptor.Reference);
        Assert.Equal(Instance, descriptor.InstanceId);
        Assert.Equal(Revision, descriptor.SecurityRevision);
    }

    [Theory]
    [InlineData(AuthenticationProviderStatus.Draft)]
    [InlineData(AuthenticationProviderStatus.Enabled)]
    [InlineData(AuthenticationProviderStatus.Disabled)]
    [InlineData(AuthenticationProviderStatus.Retired)]
    public void RepresentsDefinedStatus(AuthenticationProviderStatus status) => Assert.Equal(status, Create(status: status).Status);

    [Fact]
    public void DefaultStatusIsDraft() => Assert.Equal(AuthenticationProviderStatus.Draft, default(AuthenticationProviderStatus));

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(int.MaxValue)]
    public void RejectsUnknownStatus(int status) => Assert.Throws<ArgumentOutOfRangeException>(() => Create(status: (AuthenticationProviderStatus)status));

    [Fact]
    public void RejectsMissingRequiredComponents()
    {
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderDescriptor(null!, Type, Domain, Revision, AuthenticationProviderStatus.Draft, "SSO"));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderDescriptor(Instance, null!, Domain, Revision, AuthenticationProviderStatus.Draft, "SSO"));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderDescriptor(Instance, Type, null!, Revision, AuthenticationProviderStatus.Draft, "SSO"));
        Assert.Throws<ArgumentNullException>(() => new AuthenticationProviderDescriptor(Instance, Type, Domain, null!, AuthenticationProviderStatus.Draft, "SSO"));
        Assert.Throws<ArgumentNullException>(() => Create(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\u2000")]
    public void RejectsBlankLabels(string label) => Assert.Throws<ArgumentException>(() => Create(label));

    [Fact]
    public void EnforcesLabelLength()
    {
        var label = new string('ش', 200);
        Assert.Equal(label, Create(label).DisplayName);
        Assert.Throws<ArgumentException>(() => Create(label + "ش"));
    }

    [Fact]
    public void ChangingLabelDoesNotChangeReference()
    {
        var first = Create("Corporate SSO");
        var second = Create("ورود سازمانی");
        Assert.NotEqual(first.DisplayName, second.DisplayName);
        Assert.Equal(first.Reference, second.Reference);
        Assert.NotSame(first, second);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void IdenticalLabelsDoNotIdentifySameProvider()
    {
        var other = new AuthenticationProviderDescriptor(new AuthenticationProviderInstanceId(new Guid("12345678-1234-1234-1234-123456789abe")), Type, Domain, Revision, AuthenticationProviderStatus.Draft, "Corporate SSO");
        Assert.NotEqual(Create().Reference, other.Reference);
    }

    [Theory]
    [InlineData(typeof(AuthenticationProviderDescriptor))]
    [InlineData(typeof(AuthenticationProviderReference))]
    [InlineData(typeof(AuthenticationProviderInstanceId))]
    [InlineData(typeof(AuthenticationProviderTypeId))]
    [InlineData(typeof(ProviderSecurityRevision))]
    [InlineData(typeof(IdentityDomainId))]
    public void PublicPropertiesCannotBeAssigned(System.Type type) =>
        Assert.All(type.GetProperties(), property => Assert.Null(property.SetMethod));
}
