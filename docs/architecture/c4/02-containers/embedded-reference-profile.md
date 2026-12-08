# C2-01 — Embedded reference profile

**Status:** Target architecture — review draft; not an implementation claim.

[Diagram index](../README.md)

```mermaid
flowchart LR
 U[Browser or API client] -->|HTTPS| APP
 subgraph SYS[Dastan-enabled installation]
 APP[ASP.NET Core host: business app, admin UI, embedded Dastan modules]
 DB[(PostgreSQL: separate logical security and business ownership)]
 APP -->|EF Core or SQL| DB
 end
 APP -->|OIDC over TLS| IDP[Optional identity provider]
 APP -->|Scoped adapters| HR[Optional fact sources]
 APP -->|Telemetry| SIEM[Optional monitoring]
```

Shared control plane with local evaluators and remote PDP with local enforcement are future alternatives. Multi-node deployments require compatible shared state, key protection and coordination; a broker is optional only where other mechanisms meet guarantees.
