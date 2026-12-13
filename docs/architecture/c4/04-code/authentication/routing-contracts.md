# C4-AUTH-03 — Authentication routing contracts

Level: Code (C4) | Status: Proposed | Owner: Authentication | Scope: AUTH1-03

[Specification](../../../../design/authentication/routing.md). This diagram shows proposed contracts, not runtime services.

```mermaid
classDiagram
    class AuthenticationEntryPointId {
        +string Value
    }
    class AuthenticationRouteId {
        +Guid Value
    }
    class AuthenticationRouteRevision {
        +long Value
    }
    class AuthenticationRouteReference {
        +AuthenticationRouteId RouteId
        +AuthenticationRouteRevision Revision
    }
    class AuthenticationRouteDescriptor {
        +AuthenticationRouteReference Reference
        +AuthenticationEntryPointId EntryPointId
        +IdentityDomainId IdentityDomainId
        +AuthenticationProviderInstanceId ProviderInstanceId
        +AuthenticationCapabilityId CapabilityId
        +bool IsEnabled
    }
    class AuthenticationInvocationBinding {
        +AuthenticationRouteReference RouteReference
        +AuthenticationEntryPointId EntryPointId
        +IdentityDomainId IdentityDomainId
        +AuthenticationProviderReference ProviderReference
        +AuthenticationProviderKitId KitId
        +AuthenticationCapabilityId CapabilityId
    }
    AuthenticationRouteReference --> AuthenticationRouteId
    AuthenticationRouteReference --> AuthenticationRouteRevision
    AuthenticationRouteDescriptor --> AuthenticationRouteReference
    AuthenticationRouteDescriptor --> AuthenticationEntryPointId
    AuthenticationRouteDescriptor --> IdentityDomainId
    AuthenticationRouteDescriptor --> AuthenticationProviderInstanceId
    AuthenticationRouteDescriptor --> AuthenticationCapabilityId
    AuthenticationInvocationBinding --> AuthenticationRouteReference
    AuthenticationInvocationBinding --> AuthenticationEntryPointId
    AuthenticationInvocationBinding --> IdentityDomainId
    AuthenticationInvocationBinding --> AuthenticationProviderReference
    AuthenticationInvocationBinding --> AuthenticationProviderKitId
    AuthenticationInvocationBinding --> AuthenticationCapabilityId
    AuthenticationInvocationBinding ..> AuthenticationRouteDescriptor : construction
    AuthenticationInvocationBinding ..> AuthenticationProviderDescriptor : construction
    AuthenticationInvocationBinding ..> AuthenticationProviderKitDescriptor : construction
    AuthenticationInvocationBinding ..> AuthenticationProviderCapabilitySet : construction
```

Binding metadata is not evidence of current eligibility. Constructor dependency arrows are not retained descriptors. The future authoritative registry and coordinator own runtime validation.
