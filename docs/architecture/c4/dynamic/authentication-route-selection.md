# DYN-03 — Authentication route selection and revalidation

Type: Dynamic | Status: Proposed | Owner: Authentication | Scope: AUTH1-03

[Specification](../../../design/authentication/routing.md)

```mermaid
sequenceDiagram
    participant H as Trusted host entry point
    participant R as Authentication Router
    participant G as Authoritative registry
    participant A as Protocol adapter
    participant S as Security state owner
    H->>R: Entry point and untrusted selection hint
    R->>G: Load current approved policy and configuration
    G-->>R: Coherent revisioned snapshot
    R->>R: Restrict candidates and validate binding
    alt No eligible route or invalid selection
        R-->>H: Safe failure or allowed selection required
    else Eligible selection
        R-->>H: Revision-bound invocation metadata
        H->>A: Invoke approved capability after current check
        A-->>H: Validated protocol result or failure
        H->>S: Attempt security state transition with binding
        S->>G: Check authoritative eligibility and revisions
        alt Binding stale or invalid
            S-->>H: Reject security state transition
        else Eligible and evidence valid
            S-->>H: Apply permitted state transition
        end
    end
```

The last check must be coupled to the security-state write according to the required consistency guarantee; the diagram does not imply a distributed transaction. For interactive federation the adapter retains a protected, expiring single-use transaction; callbacks resume the pinned route, not a new selection. Protocol checks are separate. This diagram is not a replacement for DYN-01 federated browser sign-in.
