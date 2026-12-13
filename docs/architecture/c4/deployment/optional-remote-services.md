# DEP-01 — Embedded and optional remote security services

**Level:** Supporting deployment view  
**Status:** Proposed — illustrative deployment alternatives, not implemented  
**Scope:** Dastan Auth service hosting

Related: [ADR-0022](../../../adr/ADR-0022-transport-independent-services.md), [service specification](../../../design/transport-independent-services.md).

```mermaid
flowchart TB
    subgraph Local[Embedded default deployment]
        direction TB
        LA[Business application] -->|Direct service port| LC[Dastan Auth core]
        LC --> LS[(Security state store)]
    end
    subgraph Remote[Optional remote deployment]
        direction TB
        RA[Business application and local enforcement point] --> RC[Remote client adapter]
        RC -->|Authenticated encrypted RPC| RI[Remote inbound adapter]
        RI --> RS[Dastan Auth service core]
        RS --> RD[(Authoritative security state store)]
    end
```

The two profiles are alternatives, not mandatory simultaneous deployments. The remote client and inbound adapter are separate execution/trust boundaries. The local enforcement point validates and enforces applicable obligations and consistency guarantees. In either profile, the security domain and application services retain ownership of their decisions and state. This is not a claim that the remote topology preserves identical latency, consistency or operational behavior.
