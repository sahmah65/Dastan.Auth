namespace Dastan.Auth.Authentication.Contracts.Routing;

/// <summary>Identifies one route revision, not its current eligibility.</summary>
public sealed record AuthenticationRouteReference
{
    public AuthenticationRouteReference(AuthenticationRouteId routeId, AuthenticationRouteRevision revision)
    {
        ArgumentNullException.ThrowIfNull(routeId);
        ArgumentNullException.ThrowIfNull(revision);
        RouteId = routeId;
        Revision = revision;
    }

    public AuthenticationRouteId RouteId { get; }
    public AuthenticationRouteRevision Revision { get; }
}
