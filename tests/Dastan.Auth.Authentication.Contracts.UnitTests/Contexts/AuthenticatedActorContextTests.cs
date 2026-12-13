using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Sessions;
using Dastan.Auth.Identity.Contracts;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Contexts;

public sealed class AuthenticatedActorContextTests
{
    [Fact]
    public void RejectsMissingEvidence() => Assert.Throws<ArgumentNullException>(() => new AuthenticatedActorContext(null!, AuthenticationContextOrigin.DirectCredential, null, Validated));

    [Fact]
    public void DirectCredentialDoesNotRequireSession()
    {
        var context = new AuthenticatedActorContext(CreateEvidence(), AuthenticationContextOrigin.DirectCredential, null, Validated);
        Assert.Null(context.SessionId);
        Assert.Equal(AuthenticationContextOrigin.DirectCredential, context.Origin);
    }

    [Fact]
    public void ApplicationSessionRetainsSessionId()
    {
        var context = new AuthenticatedActorContext(CreateEvidence(), AuthenticationContextOrigin.ApplicationSession, SessionId, Validated);
        Assert.Equal(SessionId, context.SessionId);
        Assert.Equal(AuthenticationContextOrigin.ApplicationSession, context.Origin);
    }

    [Fact]
    public void RejectsApplicationSessionWithoutId() => Assert.Throws<ArgumentNullException>(() => new AuthenticatedActorContext(CreateEvidence(), AuthenticationContextOrigin.ApplicationSession, null, Validated));

    [Fact]
    public void RejectsDirectCredentialWithSessionId() => Assert.Throws<ArgumentException>(() => new AuthenticatedActorContext(CreateEvidence(), AuthenticationContextOrigin.DirectCredential, SessionId, Validated));

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(-1)]
    public void RejectsUndefinedOrigin(int origin) => Assert.Throws<ArgumentOutOfRangeException>(() => new AuthenticatedActorContext(CreateEvidence(), (AuthenticationContextOrigin)origin, null, Validated));

    [Fact]
    public void RejectsDefaultValidationTime() => Assert.Throws<ArgumentException>(() => new AuthenticatedActorContext(CreateEvidence(), AuthenticationContextOrigin.DirectCredential, null, default));

    [Fact]
    public void RejectsNonUtcValidationTime() => Assert.Throws<ArgumentException>(() => new AuthenticatedActorContext(CreateEvidence(), AuthenticationContextOrigin.DirectCredential, null, Validated.ToOffset(TimeSpan.FromHours(1))));

    [Fact]
    public void RejectsValidationBeforeObservation() => Assert.Throws<ArgumentException>(() => new AuthenticatedActorContext(CreateEvidence(), AuthenticationContextOrigin.DirectCredential, null, Observed.AddTicks(-1)));

    [Fact]
    public void AcceptsValidationAtObservation() => Assert.Equal(Observed, new AuthenticatedActorContext(CreateEvidence(), AuthenticationContextOrigin.DirectCredential, null, Observed).ValidatedAtUtc);

    [Theory]
    [InlineData(PrincipalKind.UserAccount)]
    [InlineData(PrincipalKind.Workload)]
    public void ActorDerivedOnlyFromEvidence(PrincipalKind kind)
    {
        var evidence = CreateEvidence(kind);
        var context = new AuthenticatedActorContext(evidence, AuthenticationContextOrigin.DirectCredential, null, Validated);
        Assert.Same(evidence, context.Evidence);
        Assert.Same(evidence.Principal, context.Principal);
        Assert.Equal(kind, context.PrincipalKind);
    }

    [Fact]
    public void LaterValidationRetainsOriginalEvidenceAndAuthenticationTime()
    {
        var evidence = CreateEvidence();
        var first = new AuthenticatedActorContext(evidence, AuthenticationContextOrigin.ApplicationSession, SessionId, Observed);
        var later = new AuthenticatedActorContext(evidence, AuthenticationContextOrigin.ApplicationSession, SessionId, Validated);
        Assert.Same(first.Evidence, later.Evidence);
        Assert.Equal(first.Evidence.AuthenticatedAtUtc, later.Evidence.AuthenticatedAtUtc);
        Assert.Equal(Validated, later.ValidatedAtUtc);
        Assert.NotEqual(first.ValidatedAtUtc, later.ValidatedAtUtc);
    }

    [Fact]
    public void PropertiesAreGetOnly() => Assert.All(typeof(AuthenticatedActorContext).GetProperties(), property => Assert.Null(property.SetMethod));

    [Fact]
    public void SessionAndPrincipalIdentifiersAreDistinctTypes()
    {
        Assert.False(typeof(PrincipalId).IsAssignableFrom(typeof(ApplicationSessionId)));
        Assert.False(typeof(PrincipalId).IsAssignableFrom(typeof(AuthenticationInvocationId)));
        Assert.False(typeof(ApplicationSessionId).IsAssignableFrom(typeof(AuthenticationInvocationId)));
    }

    [Fact]
    public void OriginValuesAreStable()
    {
        Assert.Equal(1, (int)AuthenticationContextOrigin.DirectCredential);
        Assert.Equal(2, (int)AuthenticationContextOrigin.ApplicationSession);
    }
}
