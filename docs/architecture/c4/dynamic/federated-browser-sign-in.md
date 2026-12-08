# DYN-01 — Federated browser sign-in

**Status:** Target architecture — review draft; not an implementation claim.

[Diagram index](../README.md)

```mermaid
sequenceDiagram
 actor U as User
 participant H as Web host
 participant R as Provider router
 participant I as OIDC provider
 participant V as Protocol handler
 participant L as Identity resolver
 participant S as Session manager
 U->>H: Sign in
 H->>R: Resolve approved route
 R-->>H: Pinned provider instance
 H->>I: Authorization code challenge with PKCE
 I-->>V: Callback via browser
 V->>I: Redeem code and validate response
 V->>L: Validated issuer and subject
 L-->>V: Enabled internal principal
 V->>S: Establish application session
 S-->>U: Protected session cookie via host
 Note over U,S: Tenant membership and operation authorization are evaluated separately
```
