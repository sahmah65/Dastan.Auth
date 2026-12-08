# C4-AUTH-01 — Provider contracts

**Level:** Code (C4) · **Status:** Source implementation prepared; R01 regression validation pending.

[Diagram index](../../README.md)

```mermaid
classDiagram
 class AuthenticationProviderDescriptor {
   +AuthenticationProviderInstanceId InstanceId
   +AuthenticationProviderTypeId TypeId
   +IdentityDomainId IdentityDomainId
   +ProviderSecurityRevision SecurityRevision
   +AuthenticationProviderStatus Status
   +string DisplayName
   +AuthenticationProviderReference Reference
 }
 class AuthenticationProviderReference {
   +AuthenticationProviderInstanceId InstanceId
   +ProviderSecurityRevision SecurityRevision
 }
 AuthenticationProviderDescriptor --> AuthenticationProviderReference
 AuthenticationProviderDescriptor --> AuthenticationProviderTypeId
 AuthenticationProviderDescriptor --> IdentityDomainId
 AuthenticationProviderDescriptor --> AuthenticationProviderStatus
 AuthenticationProviderReference --> AuthenticationProviderInstanceId
 AuthenticationProviderReference --> ProviderSecurityRevision
 AuthenticationProviderTypes ..> AuthenticationProviderTypeId
 AuthenticationProviderTypeId ..> SemanticIdentifierValidation
```

Selected contract relationships only. Construction establishes structural validity, not registration, trust or permission.
