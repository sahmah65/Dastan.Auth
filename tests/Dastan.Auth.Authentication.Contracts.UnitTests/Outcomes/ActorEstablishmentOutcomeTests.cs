using Dastan.Auth.Authentication.Contracts.Outcomes;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes.OutcomeTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes;

public sealed class ActorEstablishmentOutcomeTests
{
    [Fact]
    public void EstablishedPreservesPayloadAndCorrelation()
    {
        var context = CreateActorContext();
        var outcome = new ActorEstablishmentOutcome.Established(context);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(context, outcome.Context);
    }

    [Fact]
    public void EstablishedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new ActorEstablishmentOutcome.Established(null!));

    [Fact]
    public void FailedPreservesPayloadAndCorrelation()
    {
        var outcome = new ActorEstablishmentOutcome.Failed(InvocationId, Rejected);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(Rejected, outcome.Failure);
    }

    [Fact]
    public void FailedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new ActorEstablishmentOutcome.Failed(InvocationId, null!));

    [Fact]
    public void FailedRejectsNullInvocationId() => Assert.Throws<ArgumentNullException>(() => new ActorEstablishmentOutcome.Failed(null!, Rejected));

    [Fact]
    public void OnlyDeclaredCasesArePublicAndGetOnly()
    {
        var family = typeof(ActorEstablishmentOutcome);
        Assert.Empty(family.GetConstructors());
        Assert.True(Assert.Single(family.GetConstructors(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)).IsPrivate);
        Assert.All(family.GetProperties(), property => Assert.Null(property.SetMethod));
        var nested = family.GetNestedTypes();
        Assert.Equal<string>(["Established", "Failed"], nested.Select(type => type.Name.Split('`')[0]).Order(StringComparer.Ordinal).ToArray());
        Assert.All(nested, type =>
        {
            Assert.True(type.IsSealed);
            Assert.All(type.GetProperties(), property => Assert.Null(property.SetMethod));
        });
    }

    [Fact]
    public void CasePayloadsAreDisjoint()
    {
        Assert.Equal<string>(["Context", "InvocationId"], typeof(ActorEstablishmentOutcome.Established).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal<string>(["Failure", "InvocationId"], typeof(ActorEstablishmentOutcome.Failed).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
    }
}
