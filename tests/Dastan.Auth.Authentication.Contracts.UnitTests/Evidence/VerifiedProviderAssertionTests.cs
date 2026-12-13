using Dastan.Auth.Authentication.Contracts.Evidence;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Evidence;

public sealed class VerifiedProviderAssertionTests
{
    private sealed record AssertionFixture(string Subject);

    private static readonly AssertionFixture Payload = new("test-subject");

    [Fact]
    public void RetainsTypedPayloadAndInvocation()
    {
        var invocation = CreateInvocation();
        var assertion = new VerifiedProviderAssertion<AssertionFixture>(invocation, Observed, Payload);
        Assert.Same(invocation, assertion.Invocation);
        Assert.Same(Payload, assertion.Assertion);
        Assert.Equal(Observed, assertion.ObservedAtUtc);
    }

    [Fact]
    public void AcceptsObservationAtStart() => Assert.Equal(Start, new VerifiedProviderAssertion<AssertionFixture>(CreateInvocation(), Start, Payload).ObservedAtUtc);

    [Fact]
    public void RejectsNullInvocation() => Assert.Throws<ArgumentNullException>(() => new VerifiedProviderAssertion<AssertionFixture>(null!, Observed, Payload));

    [Fact]
    public void RejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new VerifiedProviderAssertion<AssertionFixture>(CreateInvocation(), Observed, null!));

    [Fact]
    public void RejectsDefaultTime() => Assert.Throws<ArgumentException>(() => new VerifiedProviderAssertion<AssertionFixture>(CreateInvocation(), default, Payload));

    [Fact]
    public void RejectsNonUtcTime() => Assert.Throws<ArgumentException>(() => new VerifiedProviderAssertion<AssertionFixture>(CreateInvocation(), Observed.ToOffset(TimeSpan.FromMinutes(210)), Payload));

    [Fact]
    public void RejectsObservationBeforeStart() => Assert.Throws<ArgumentException>(() => new VerifiedProviderAssertion<AssertionFixture>(CreateInvocation(), Start.AddTicks(-1), Payload));

    [Fact]
    public void PropertiesAreGetOnly() => Assert.All(typeof(VerifiedProviderAssertion<AssertionFixture>).GetProperties(), property => Assert.Null(property.SetMethod));
}
