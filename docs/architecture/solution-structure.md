# Solution structure — Phase 1 review baseline

Status: proposed | 2026-12-02

Dastan Auth is reusable infrastructure. The eventual reference host is an embedded modular monolith; the reusable libraries do not require that hosting model. DDD defines ownership and invariants; vertical slices group use cases inside runtime modules; Clean Architecture defines inward source dependencies. Do not create layer projects mechanically or expose implementation types as public contracts.

## Current physical boundary

```mermaid
flowchart LR
    T[Authentication.Contracts.UnitTests] -->|ProjectReference| C[Authentication.Contracts]
    C -->|BCL only| B[.NET 10]
```

Contracts owns only stable, host-neutral authentication-facing vocabulary and extension contracts that are actually required. No ASP.NET, EF Core, Redis, broker, UI, persistence, token parsing or policy evaluator dependencies. Identity owns canonical principal/account identity; authentication consumes references and an identity-resolution boundary, not a duplicate identity domain. A minimal identity-reference contract can be introduced after deciding its ownership; do not preemptively define a SharedKernel.

## Future direction (not projects created now)

```mermaid
flowchart TD
    H[Reference host / composition root] --> I[ASP.NET Core integration]
    H --> L[Local provider adapter]
    H --> O[OIDC adapter]
    H --> P[Persistence adapter]
    I --> A[Authentication runtime]
    L --> A
    O --> A
    P --> A
    A --> C[Authentication contracts]
    A --> ID[Identity resolution port]
```

Provider adapters implement runtime-owned ports; the composition root wires them. Arrows are proposed source dependencies, not execution order. Provider adapters may depend on contracts directly where sufficient. Future module names and packaging are not frozen. Separate identity, context, authority, policy, rule authoring and enforcement boundaries remain as in the [C4 model](c4-model.md). A future business reference host supplies real application operations; no fake application or public endpoint is created in Phase 1.

## Boundary rules

- No circular references, no direct cross-module access to private persistence or internal types. Use explicit contracts and application use cases.
- Keep core contracts independent of host framework and provider-specific claims/token formats. Raw credentials are not authorization facts.
- Prefer internal implementation types, explicit public API review and simple local calls over unnecessary mediation or a broker.
- Introduce database schema ownership and migrations when persistence is designed. A shared database is not shared ownership.
- Add architecture dependency checks when there are multiple runtime projects; review public API/compatibility on each contract change.
