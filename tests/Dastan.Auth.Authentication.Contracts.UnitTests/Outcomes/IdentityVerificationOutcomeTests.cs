using Dastan.Auth.Authentication.Contracts.Outcomes;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes.OutcomeTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes;

public sealed class IdentityVerificationOutcomeTests
{
    [Fact]
    public void VerifiedPreservesPayloadAndCorrelation()
    {
        var assertion = CreateAssertion();
        var outcome = new IdentityVerificationOutcome<AssertionFixture>.Verified(assertion);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(assertion, outcome.Assertion);
    }

    [Fact]
    public void VerifiedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new IdentityVerificationOutcome<AssertionFixture>.Verified(null!));

    [Fact]
    public void FailedPreservesPayloadAndCorrelation()
    {
        var outcome = new IdentityVerificationOutcome<AssertionFixture>.Failed(InvocationId, Rejected);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(Rejected, outcome.Failure);
    }

    [Fact]
    public void FailedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new IdentityVerificationOutcome<AssertionFixture>.Failed(InvocationId, null!));

    [Fact]
    public void FailedRejectsNullInvocationId() => Assert.Throws<ArgumentNullException>(() => new IdentityVerificationOutcome<AssertionFixture>.Failed(null!, Rejected));

    [Fact]
    public void OnlyDeclaredCasesArePublicAndGetOnly()
    {
        var family = typeof(IdentityVerificationOutcome<AssertionFixture>);
        Assert.Empty(family.GetConstructors());
        Assert.True(Assert.Single(family.GetConstructors(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)).IsPrivate);
        Assert.All(family.GetProperties(), property => Assert.Null(property.SetMethod));
        var nested = family.GetNestedTypes();
        Assert.Equal<string>(["Failed", "Verified"], nested.Select(type => type.Name.Split('`')[0]).Order(StringComparer.Ordinal).ToArray());
        Assert.All(nested, type =>
        {
            Assert.True(type.IsSealed);
            Assert.All(type.GetProperties(), property => Assert.Null(property.SetMethod));
        });
    }

    [Fact]
    public void CasePayloadsAreDisjoint()
    {
        Assert.Equal<string>(["Assertion", "InvocationId"], typeof(IdentityVerificationOutcome<AssertionFixture>.Verified).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal<string>(["Failure", "InvocationId"], typeof(IdentityVerificationOutcome<AssertionFixture>.Failed).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
    }
}
