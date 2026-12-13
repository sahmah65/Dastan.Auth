# DYN-05 — Authentication outcome processing

Level: Dynamic | Status: Proposed | Scope: AUTH1-05 and future runtime | Owner: Authentication

See [outcomes and ports](../../../design/authentication/outcomes-and-ports.md) and [context establishment](authenticated-context-establishment.md).

```mermaid
sequenceDiagram
    participant H as Trusted host / facade
    participant R as Router / transaction owner
    participant P as Selected capability port
    participant I as Identity Resolver and Assurance Mapper
    participant C as Trusted Context Factory / Session Manager
    H->>R: Establish approved current invocation and stage
    R-->>H: Pinned invocation
    H->>P: Typed request + invocation
    alt Interaction required
        P-->>H: Typed handoff (no actor)
        H->>H: Protect continuation, resume original binding on return
    else Verified assertion
        P-->>H: Verified provider assertion
        H->>R: Validate correlation and current binding
        H->>I: Resolve and map verified facts
        I-->>H: Resolved identity and normalized evidence
        H->>C: Current checks and required commitment
        alt All checks and commitment succeed
            C-->>H: Established actor context
        else Rejected or unavailable
            C-->>H: Typed failure, no actor establishment
        end
    else Failed
        P-->>H: Typed failure
        H->>H: Safe mapping; reconcile uncertain effects if applicable
    end
```

The sequence is an identity-establishment path; provider sign-out and renewal deliberately do not reach the actor-establishment branch. Runtime must close races between checks and commitment using the applicable authoritative revisions; the diagram is not a claim that two sequential checks alone solve concurrency. Reauthorization of protected business operations is separate.
