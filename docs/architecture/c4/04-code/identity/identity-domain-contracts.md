# C4-ID-01 — Identity domain reference

**Level:** Code (C4) · **Status:** Source implementation prepared; R01 regression validation pending.

[Diagram index](../../README.md)

```mermaid
classDiagram
 class IdentityDomainId {
   +Guid Value
 }
 AuthenticationProviderDescriptor --> IdentityDomainId : references
```

Selected contract relationships only. Construction establishes structural validity, not registration, trust or permission.
