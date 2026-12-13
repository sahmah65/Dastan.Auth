using Dastan.Auth.Authentication.Contracts.Outcomes;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes.OutcomeTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes;

public sealed class InteractionStartOutcomeTests
{
    [Fact]
    public void InteractionRequiredPreservesPayloadAndCorrelation()
    {
        var outcome = new InteractionStartOutcome<InteractionFixture>.InteractionRequired(InvocationId, Interaction);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(Interaction, outcome.Interaction);
    }

    [Fact]
    public void InteractionRequiredRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new InteractionStartOutcome<InteractionFixture>.InteractionRequired(InvocationId, null!));

    [Fact]
    public void InteractionRequiredRejectsNullInvocationId() => Assert.Throws<ArgumentNullException>(() => new InteractionStartOutcome<InteractionFixture>.InteractionRequired(null!, Interaction));

    [Fact]
    public void FailedPreservesPayloadAndCorrelation()
    {
        var outcome = new InteractionStartOutcome<InteractionFixture>.Failed(InvocationId, Rejected);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(Rejected, outcome.Failure);
    }

    [Fact]
    public void FailedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new InteractionStartOutcome<InteractionFixture>.Failed(InvocationId, null!));

    [Fact]
    public void FailedRejectsNullInvocationId() => Assert.Throws<ArgumentNullException>(() => new InteractionStartOutcome<InteractionFixture>.Failed(null!, Rejected));

    [Fact]
    public void OnlyDeclaredCasesArePublicAndGetOnly()
    {
        var family = typeof(InteractionStartOutcome<InteractionFixture>);
        Assert.Empty(family.GetConstructors());
        Assert.True(Assert.Single(family.GetConstructors(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)).IsPrivate);
        Assert.All(family.GetProperties(), property => Assert.Null(property.SetMethod));
        var nested = family.GetNestedTypes();
        Assert.Equal<string>(["Failed", "InteractionRequired"], nested.Select(type => type.Name.Split('`')[0]).Order(StringComparer.Ordinal).ToArray());
        Assert.All(nested, type =>
        {
            Assert.True(type.IsSealed);
            Assert.All(type.GetProperties(), property => Assert.Null(property.SetMethod));
        });
    }

    [Fact]
    public void CasePayloadsAreDisjoint()
    {
        Assert.Equal<string>(["Interaction", "InvocationId"], typeof(InteractionStartOutcome<InteractionFixture>.InteractionRequired).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal<string>(["Failure", "InvocationId"], typeof(InteractionStartOutcome<InteractionFixture>.Failed).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
    }
}
