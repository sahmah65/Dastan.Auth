# C4-AUTH-02 — Capability contracts

**Level:** Code (C4) · **Status:** Source implementation prepared; R01 regression validation pending.

[Diagram index](../../README.md)

```mermaid
classDiagram
 class AuthenticationProviderKitDescriptor {
   +AuthenticationProviderKitId KitId
   +AuthenticationProviderTypeId TypeId
   +IReadOnlySet~AuthenticationCapabilityId~ SupportedCapabilities
   +Supports(id) bool
 }
 class AuthenticationProviderCapabilitySet {
   +AuthenticationProviderReference ProviderReference
   +AuthenticationProviderKitId KitId
   +IReadOnlySet~AuthenticationCapabilityId~ ConfiguredCapabilities
   +IsConfigured(id) bool
 }
 AuthenticationProviderKitDescriptor --> AuthenticationProviderKitId
 AuthenticationProviderKitDescriptor --> AuthenticationProviderTypeId
 AuthenticationProviderKitDescriptor --> AuthenticationCapabilityId
 AuthenticationProviderCapabilitySet --> AuthenticationProviderReference
 AuthenticationProviderCapabilitySet --> AuthenticationProviderKitId
 AuthenticationProviderCapabilitySet --> AuthenticationCapabilityId
 AuthenticationProviderCapabilitySet ..> AuthenticationProviderDescriptor : constructor input
 AuthenticationProviderCapabilitySet ..> AuthenticationProviderKitDescriptor : constructor input
 AuthenticationProviderKitDescriptor ..> CapabilityContractValidation
 AuthenticationProviderCapabilitySet ..> CapabilityContractValidation
 AuthenticationCapabilityId ..> SemanticIdentifierValidation
 AuthenticationProviderKitId ..> SemanticIdentifierValidation
 AuthenticationCapabilities ..> AuthenticationCapabilityId
```

Selected contract relationships only. Construction establishes structural validity, not registration, trust or permission.
