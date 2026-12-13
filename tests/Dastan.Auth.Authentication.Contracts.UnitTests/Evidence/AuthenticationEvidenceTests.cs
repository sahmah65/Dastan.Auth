using System.Collections.Frozen;
using Dastan.Auth.Authentication.Contracts.Evidence;
using Dastan.Auth.Identity.Contracts;
using static Dastan.Auth.Authentication.Contracts.UnitTests.Contexts.ContextTestData;
using Xunit;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Evidence;

public sealed class AuthenticationEvidenceTests
{
    private static AuthenticationEvidence Create(DateTimeOffset? authenticatedAtUtc = null, IEnumerable<AuthenticationMethodId>? methods = null) =>
        new(CreateInvocation(), Principal, PrincipalKind.UserAccount, Observed, authenticatedAtUtc, methods ?? []);

    [Fact]
    public void RejectsMissingOrigin() => Assert.Throws<ArgumentNullException>(() => new AuthenticationEvidence(null!, Principal, PrincipalKind.UserAccount, Observed, null, []));

    [Fact]
    public void RejectsMissingPrincipal() => Assert.Throws<ArgumentNullException>(() => new AuthenticationEvidence(CreateInvocation(), null!, PrincipalKind.UserAccount, Observed, null, []));

    [Fact]
    public void RejectsMissingMethods() => Assert.Throws<ArgumentNullException>(() => new AuthenticationEvidence(CreateInvocation(), Principal, PrincipalKind.UserAccount, Observed, null, null!));

    [Fact]
    public void RejectsDifferentIdentityDomain()
    {
        var other = new PrincipalReference(new IdentityDomainId(Id.Value), Id);
        Assert.Throws<ArgumentException>(() => new AuthenticationEvidence(CreateInvocation(), other, PrincipalKind.UserAccount, Observed, null, []));
    }

    [Theory]
    [InlineData(PrincipalKind.UserAccount)]
    [InlineData(PrincipalKind.Workload)]
    public void PreservesKnownKind(PrincipalKind kind) => Assert.Equal(kind, CreateEvidence(kind).PrincipalKind);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(3)]
    public void RejectsUnknownKind(int kind) => Assert.Throws<ArgumentOutOfRangeException>(() => new AuthenticationEvidence(CreateInvocation(), Principal, (PrincipalKind)kind, Observed, null, []));

    [Fact]
    public void RejectsDefaultObservation() => Assert.Throws<ArgumentException>(() => new AuthenticationEvidence(CreateInvocation(), Principal, PrincipalKind.UserAccount, default, null, []));

    [Fact]
    public void RejectsNonUtcObservation() => Assert.Throws<ArgumentException>(() => new AuthenticationEvidence(CreateInvocation(), Principal, PrincipalKind.UserAccount, Observed.ToOffset(TimeSpan.FromMinutes(210)), null, []));

    [Fact]
    public void RejectsObservationBeforeInvocation() => Assert.Throws<ArgumentException>(() => new AuthenticationEvidence(CreateInvocation(), Principal, PrincipalKind.UserAccount, Start.AddTicks(-1), null, []));

    [Fact]
    public void AllowsObservationAtInvocationStart() => Assert.Equal(Start, new AuthenticationEvidence(CreateInvocation(), Principal, PrincipalKind.UserAccount, Start, null, []).ObservedAtUtc);

    [Fact]
    public void PreservesUnknownAuthenticationTime() => Assert.Null(Create().AuthenticatedAtUtc);

    [Fact]
    public void AcceptsSsoAuthenticationBeforeInvocation() => Assert.Equal(Start.AddHours(-2), Create(Start.AddHours(-2)).AuthenticatedAtUtc);

    [Fact]
    public void AcceptsAuthenticationAtObservation() => Assert.Equal(Observed, Create(Observed).AuthenticatedAtUtc);

    [Fact]
    public void RejectsAuthenticationAfterObservation() => Assert.Throws<ArgumentException>(() => Create(Observed.AddTicks(1)));

    [Fact]
    public void RejectsDefaultKnownAuthenticationTime() => Assert.Throws<ArgumentException>(() => Create(default(DateTimeOffset)));

    [Fact]
    public void RejectsNonUtcAuthenticationTime() => Assert.Throws<ArgumentException>(() => Create(Start.ToOffset(TimeSpan.FromHours(-1))));

    [Fact]
    public void AllowsEmptyMethodEvidence() => Assert.Empty(Create().VerifiedMethods);

    [Fact]
    public void RejectsNullMethod() => Assert.Throws<ArgumentException>(() => Create(methods: [null!]));

    [Fact]
    public void RejectsDuplicateMethodsByValue() => Assert.Throws<ArgumentException>(() => Create(methods: [Method, new AuthenticationMethodId(Method.Value)]));

    [Fact]
    public void AcceptsMaximumMethodCount()
    {
        Assert.Equal(32, AuthenticationEvidence.MaxVerifiedMethodCount);
        var methods = Enumerable.Range(0, 32).Select(index => new AuthenticationMethodId(FormattableString.Invariant($"test.method-{index}")));
        Assert.Equal(32, Create(methods: methods).VerifiedMethods.Count);
    }

    [Fact]
    public void RejectsThirtyThirdEntryWithoutFurtherEnumeration()
    {
        var enumerated = 0;
        IEnumerable<AuthenticationMethodId> Methods()
        {
            for (var index = 0; index < 34; index++)
            {
                enumerated++;
                yield return new AuthenticationMethodId(FormattableString.Invariant($"test.method-{index}"));
            }
        }
        Assert.Throws<ArgumentException>(() => Create(methods: Methods()));
        Assert.Equal(33, enumerated);
    }

    [Fact]
    public void SourceMutationCannotChangeSnapshot()
    {
        var methods = new List<AuthenticationMethodId> { Method };
        var evidence = Create(methods: methods);
        methods.Clear();
        Assert.Equal(Method, Assert.Single(evidence.VerifiedMethods));
        Assert.IsAssignableFrom<FrozenSet<AuthenticationMethodId>>(evidence.VerifiedMethods);
        if (evidence.VerifiedMethods is ISet<AuthenticationMethodId> mutableView)
            Assert.Throws<NotSupportedException>(() => mutableView.Add(new AuthenticationMethodId("test.other")));
        Assert.Equal(Method, Assert.Single(evidence.VerifiedMethods));
    }

    [Fact]
    public void PreservesExactMetadata()
    {
        var invocation = CreateInvocation();
        var evidence = new AuthenticationEvidence(invocation, Principal, PrincipalKind.UserAccount, Observed, Start, [Method]);
        Assert.Same(invocation, evidence.OriginInvocation);
        Assert.Same(Principal, evidence.Principal);
        Assert.Equal(Observed, evidence.ObservedAtUtc);
        Assert.Equal(Start, evidence.AuthenticatedAtUtc);
        Assert.Equal(Method, Assert.Single(evidence.VerifiedMethods));
    }

    [Fact]
    public void PropertiesAreGetOnly() => Assert.All(typeof(AuthenticationEvidence).GetProperties(), property => Assert.Null(property.SetMethod));
}
