# C4-AUTH-04 — Authentication context contracts

Level: Code (C4) | Status: Proposed | Scope: AUTH1-04 | Owner: Authentication, with Identity-owned reference types

Related: [context design](../../../../design/authentication/context.md), [ADR-0023](../../../../adr/ADR-0023-authentication-evidence-and-trusted-context.md), [routing contracts](routing-contracts.md).

```mermaid
classDiagram
    class PrincipalId {
        +Guid Value
    }
    class PrincipalReference {
        +IdentityDomainId IdentityDomainId
        +PrincipalId PrincipalId
    }
    class PrincipalKind {
        <<enumeration>>
        UserAccount
        Workload
    }
    class AuthenticationInvocationId {
        +Guid Value
    }
    class AuthenticationInvocationContext {
        +AuthenticationInvocationId InvocationId
        +AuthenticationInvocationBinding Binding
        +DateTimeOffset StartedAtUtc
    }
    class AuthenticationMethodId {
        +string Value
    }
    class AuthenticationEvidence {
        +AuthenticationInvocationContext OriginInvocation
        +PrincipalReference Principal
        +PrincipalKind PrincipalKind
        +DateTimeOffset ObservedAtUtc
        +DateTimeOffset AuthenticatedAtUtc_Optional
        +IReadOnlySet VerifiedMethods
    }
    class ApplicationSessionId {
        +Guid Value
    }
    class AuthenticationContextOrigin {
        <<enumeration>>
        DirectCredential
        ApplicationSession
    }
    class AuthenticatedActorContext {
        +AuthenticationEvidence Evidence
        +AuthenticationContextOrigin Origin
        +ApplicationSessionId SessionId_Optional
        +DateTimeOffset ValidatedAtUtc
        +PrincipalReference Principal_Derived
        +PrincipalKind PrincipalKind_Derived
    }
    PrincipalReference --> PrincipalId
    PrincipalReference --> IdentityDomainId
    AuthenticationInvocationContext --> AuthenticationInvocationId
    AuthenticationInvocationContext --> AuthenticationInvocationBinding
    AuthenticationEvidence --> AuthenticationInvocationContext
    AuthenticationEvidence --> PrincipalReference
    AuthenticationEvidence --> PrincipalKind
    AuthenticationEvidence --> AuthenticationMethodId : zero or more
    AuthenticatedActorContext --> AuthenticationEvidence
    AuthenticatedActorContext --> AuthenticationContextOrigin
    AuthenticatedActorContext --> ApplicationSessionId : optional
```

`_Optional` and `_Derived` are diagram notation, not C# member names. Identity.Contracts owns PrincipalId, PrincipalReference, PrincipalKind and existing IdentityDomainId. The existing Authentication.Contracts project references Identity.Contracts, never the reverse. All classes are structural snapshots, not credentials or proof of current trust. See canonical property names in design specification.
