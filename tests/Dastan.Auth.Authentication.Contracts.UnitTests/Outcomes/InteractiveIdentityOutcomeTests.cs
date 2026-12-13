using Dastan.Auth.Authentication.Contracts.Outcomes;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes.OutcomeTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes;

public sealed class InteractiveIdentityOutcomeTests
{
    [Fact]
    public void VerifiedPreservesPayloadAndCorrelation()
    {
        var assertion = CreateAssertion();
        var outcome = new InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.Verified(assertion);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(assertion, outcome.Assertion);
    }

    [Fact]
    public void VerifiedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.Verified(null!));

    [Fact]
    public void InteractionRequiredPreservesPayloadAndCorrelation()
    {
        var outcome = new InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.InteractionRequired(InvocationId, Interaction);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(Interaction, outcome.Interaction);
    }

    [Fact]
    public void InteractionRequiredRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.InteractionRequired(InvocationId, null!));

    [Fact]
    public void InteractionRequiredRejectsNullInvocationId() => Assert.Throws<ArgumentNullException>(() => new InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.InteractionRequired(null!, Interaction));

    [Fact]
    public void FailedPreservesPayloadAndCorrelation()
    {
        var outcome = new InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.Failed(InvocationId, Rejected);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(Rejected, outcome.Failure);
    }

    [Fact]
    public void FailedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.Failed(InvocationId, null!));

    [Fact]
    public void FailedRejectsNullInvocationId() => Assert.Throws<ArgumentNullException>(() => new InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.Failed(null!, Rejected));

    [Fact]
    public void OnlyDeclaredCasesArePublicAndGetOnly()
    {
        var family = typeof(InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>);
        Assert.Empty(family.GetConstructors());
        Assert.True(Assert.Single(family.GetConstructors(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)).IsPrivate);
        Assert.All(family.GetProperties(), property => Assert.Null(property.SetMethod));
        var nested = family.GetNestedTypes();
        Assert.Equal<string>(["Failed", "InteractionRequired", "Verified"], nested.Select(type => type.Name.Split('`')[0]).Order(StringComparer.Ordinal).ToArray());
        Assert.All(nested, type =>
        {
            Assert.True(type.IsSealed);
            Assert.All(type.GetProperties(), property => Assert.Null(property.SetMethod));
        });
    }

    [Fact]
    public void CasePayloadsAreDisjoint()
    {
        Assert.Equal<string>(["Assertion", "InvocationId"], typeof(InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.Verified).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal<string>(["Interaction", "InvocationId"], typeof(InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.InteractionRequired).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal<string>(["Failure", "InvocationId"], typeof(InteractiveIdentityOutcome<AssertionFixture, InteractionFixture>.Failed).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
    }
}
