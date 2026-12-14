using Dastan.Auth.Authentication.Contracts.Contexts;
using Dastan.Auth.Authentication.Contracts.Evidence;

namespace Dastan.Auth.Authentication.Contracts.UnitTests.Conformance.Fixtures;

// Single-threaded synthetic transaction. Object identity is ONLY fixture provenance;
// it is not a security mechanism, distributed replay protection, or a proposed production store.
internal sealed class FixtureTransaction<TAssertion>(AuthenticationInvocationContext expected) where TAssertion : class
{
    private enum Stage { Initial, Pending, Issued, Consumed, Rejected }
    private Stage _stage;
    private VerifiedProviderAssertion<TAssertion>? _issued;
    private FixtureInteraction? _interaction;

    internal AuthenticationInvocationContext Expected { get; } = expected;
    internal AuthenticationInvocationContext Current { get; set; } = expected;
    internal int CompletionCount { get; private set; }

    internal bool IsCurrent(AuthenticationInvocationContext invocation) =>
        FixtureScenario.Matches(Expected, invocation) && FixtureScenario.Matches(Expected, Current);

    internal FixtureInteraction? Begin(AuthenticationInvocationContext invocation)
    {
        if (_stage != Stage.Initial || !IsCurrent(invocation))
            return null;
        _stage = Stage.Pending;
        _interaction = new FixtureInteraction("test-continuation");
        return _interaction;
    }

    internal void Reject(AuthenticationInvocationContext invocation)
    {
        if (IsCurrent(invocation) && _stage == Stage.Initial)
            _stage = Stage.Rejected;
    }

    internal VerifiedProviderAssertion<TAssertion>? Issue(AuthenticationInvocationContext invocation, TAssertion assertion, FixtureInteraction? continuation = null)
    {
        if (!IsCurrent(invocation))
            return null;
        if (continuation is null ? _stage != Stage.Initial : _stage != Stage.Pending || !ReferenceEquals(continuation, _interaction))
            return null;
        _stage = Stage.Issued;
        _issued = new VerifiedProviderAssertion<TAssertion>(invocation, FixtureScenario.Observed, assertion);
        return _issued;
    }

    internal bool Consume(VerifiedProviderAssertion<TAssertion> assertion)
    {
        if (_stage != Stage.Issued || !IsCurrent(assertion.Invocation) || !ReferenceEquals(_issued, assertion))
            return false;
        _stage = Stage.Consumed;
        CompletionCount++;
        return true;
    }
}

internal sealed record FixtureInteraction(string Step);
internal enum FixtureInput { Rejected, Accepted, AdditionalInteraction, Unsupported, Unavailable }
