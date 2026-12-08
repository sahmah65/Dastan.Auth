using Dastan.Auth.Authentication.Contracts.Providers;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Providers;

public sealed class ProviderSecurityRevisionTests
{
    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void RejectsNonPositiveValues(long value) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProviderSecurityRevision(value));

    [Theory]
    [InlineData(1L)]
    [InlineData(long.MaxValue)]
    public void AcceptsPositiveValues(long value)
    {
        var revision = new ProviderSecurityRevision(value);
        Assert.Equal(value, revision.Value);
        Assert.Equal(revision, new ProviderSecurityRevision(value));
    }

    [Fact]
    public void DifferentRevisionsAreUnequal() =>
        Assert.NotEqual(new ProviderSecurityRevision(1), new ProviderSecurityRevision(2));
}
