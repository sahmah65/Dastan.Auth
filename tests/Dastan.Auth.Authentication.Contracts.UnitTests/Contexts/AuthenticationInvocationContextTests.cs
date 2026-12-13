using Dastan.Auth.Authentication.Contracts.Contexts;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Contexts;

public sealed class AuthenticationInvocationContextTests
{
    [Fact]
    public void PreservesInvocationAndBinding()
    {
        var binding = CreateBinding();
        var context = new AuthenticationInvocationContext(InvocationId, binding, Start);
        Assert.Equal(InvocationId, context.InvocationId);
        Assert.Same(binding, context.Binding);
        Assert.Equal(Start, context.StartedAtUtc);
    }

    [Fact]
    public void RejectsMissingInvocationId() => Assert.Throws<ArgumentNullException>(() => new AuthenticationInvocationContext(null!, CreateBinding(), Start));

    [Fact]
    public void RejectsMissingBinding() => Assert.Throws<ArgumentNullException>(() => new AuthenticationInvocationContext(InvocationId, null!, Start));

    [Fact]
    public void RejectsDefaultInstant() => Assert.Throws<ArgumentException>(() => new AuthenticationInvocationContext(InvocationId, CreateBinding(), default));

    [Theory]
    [InlineData(210)]
    [InlineData(-60)]
    public void RejectsNonUtcOffset(int minutes) => Assert.Throws<ArgumentException>(() => new AuthenticationInvocationContext(InvocationId, CreateBinding(), Start.ToOffset(TimeSpan.FromMinutes(minutes))));

    [Fact]
    public void PropertiesAreGetOnly() => Assert.All(typeof(AuthenticationInvocationContext).GetProperties(), property => Assert.Null(property.SetMethod));
}
