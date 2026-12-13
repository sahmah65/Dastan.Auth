# DYN-04 — Authenticated context establishment

Level: Dynamic | Status: Proposed future runtime | Scope: AUTH1-04 and later | Owner: Authentication

Related: [context specification](../../../design/authentication/context.md), [routing dynamic view](authentication-route-selection.md).

```mermaid
flowchart TD
    H[Trusted host ingress] --> R{Acceptance path}
    R -->|Direct credential or interactive initiation| B[Approved invocation binding]
    B --> P[Protocol-specific credential validation]
    P --> I[Authoritative principal resolution]
    I --> E[Normalized evidence with historical origin]
    E --> G[Current routing and principal guards]
    G -->|Browser session required| S[Atomic session establishment]
    G -->|Approved direct use| F[Trusted Context Factory]
    S --> F
    R -->|Existing application session| V[Validate session protection and lifecycle]
    V --> L[Resolve stored actor and historical evidence]
    L --> F
    F --> C[Request-scoped authenticated actor context]
    C --> A[Authorization Context Composer]
    A --> D[Policy decision and enforcement]
    P -. failed .-> X[Reject or explicit remediation]
    I -. failed .-> X
    G -. stale or disabled .-> X
    V -. expired or revoked .-> X
    F -. invalid or unavailable .-> X
```

For a federated callback the binding is recovered from the protected original transaction, not selected again; current policy generation, route/provider revisions and protocol protections are checked. Existing application sessions use their own authoritative validation policies; no fresh login route selection. Session creation guards are enforced at the state boundary; external validation is not a distributed transaction. For remote entry, authenticate the caller workload and establish any represented actor independently before the relevant use case. No caller-constructed context establishes trust. The flow is conceptual; actual implementations and failure outcome ports are deferred.
