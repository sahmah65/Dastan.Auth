using Dastan.Auth.Authentication.Contracts.Outcomes;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes.OutcomeTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Outcomes;

public sealed class CredentialRenewalOutcomeTests
{
    [Fact]
    public void PreparedPreservesPayloadAndCorrelation()
    {
        var outcome = new CredentialRenewalOutcome.Prepared(InvocationId, Preparation);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(Preparation, outcome.PreparationId);
    }

    [Fact]
    public void PreparedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new CredentialRenewalOutcome.Prepared(InvocationId, null!));

    [Fact]
    public void PreparedRejectsNullInvocationId() => Assert.Throws<ArgumentNullException>(() => new CredentialRenewalOutcome.Prepared(null!, Preparation));

    [Fact]
    public void FailedPreservesPayloadAndCorrelation()
    {
        var outcome = new CredentialRenewalOutcome.Failed(InvocationId, Rejected);
        Assert.Equal(InvocationId, outcome.InvocationId);
        Assert.Same(Rejected, outcome.Failure);
    }

    [Fact]
    public void FailedRejectsNullPayload() => Assert.Throws<ArgumentNullException>(() => new CredentialRenewalOutcome.Failed(InvocationId, null!));

    [Fact]
    public void FailedRejectsNullInvocationId() => Assert.Throws<ArgumentNullException>(() => new CredentialRenewalOutcome.Failed(null!, Rejected));

    [Fact]
    public void UncertaintyDoesNotProducePreparation()
    {
        var outcome = new CredentialRenewalOutcome.Failed(InvocationId, Uncertain);
        Assert.Same(Uncertain, outcome.Failure);
        Assert.Equal(AuthenticationFailureKind.OutcomeUncertain, outcome.Failure.Kind);
        Assert.Null(outcome.GetType().GetProperty(nameof(CredentialRenewalOutcome.Prepared.PreparationId)));
    }

    [Fact]
    public void OnlyDeclaredCasesArePublicAndGetOnly()
    {
        var family = typeof(CredentialRenewalOutcome);
        Assert.Empty(family.GetConstructors());
        Assert.True(Assert.Single(family.GetConstructors(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)).IsPrivate);
        Assert.All(family.GetProperties(), property => Assert.Null(property.SetMethod));
        var nested = family.GetNestedTypes();
        Assert.Equal<string>(["Failed", "Prepared"], nested.Select(type => type.Name.Split('`')[0]).Order(StringComparer.Ordinal).ToArray());
        Assert.All(nested, type =>
        {
            Assert.True(type.IsSealed);
            Assert.All(type.GetProperties(), property => Assert.Null(property.SetMethod));
        });
    }

    [Fact]
    public void CasePayloadsAreDisjoint()
    {
        Assert.Equal<string>(["InvocationId", "PreparationId"], typeof(CredentialRenewalOutcome.Prepared).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal<string>(["Failure", "InvocationId"], typeof(CredentialRenewalOutcome.Failed).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
    }
}
