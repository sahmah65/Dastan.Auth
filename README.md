# Dastan Auth

**Architecture baseline v0.2 — working review draft | 2026-11-30**

Dastan Auth is a provider-independent, composable enterprise identity, authentication, authority and authorization infrastructure for .NET-oriented applications. It supports local and federated identities, simple access control, dynamic contextual policies, organizational responsibilities, delegation and resource/data-scope enforcement.

> Simple things should be simple. Complex things should be possible. Security should never depend on the user's ability to understand the system's internal complexity.

## Core principles

- Secure defaults and progressive disclosure: the same core supports simple and advanced deployments. Optional infrastructure is selected by required capabilities and guarantees, not by product-wide complexity.
- Separate identity, authentication, authority, authorization and enforcement. Authentication is not tenant membership or business authority.
- Stable operation identifiers and semantic fact identifiers; administrators may evolve active policies without rebuilding applications when the required inputs and enforcement capabilities already exist.
- Typed facts, explicit source authority, bounded composition, immutable decision snapshots and independent authority paths. Missing or unresolved required evidence does not establish permission.
- Mandatory security boundaries cannot be removed by tenant-level policy configuration. Explicit grants, deny by default, versioned configuration and auditable change.
- Reuse framework security implementations and existing Rule Builder assets where suitable; do not couple authorization semantics to a provider or expression engine.
- Modular embedded-first architecture; distribution is a deployment decision. UX, accessibility, localization, performance and security are acceptance criteria.

## Subsystems

| Area | Responsibilities |
|---|---|
| Identity & Organization | Identity domains, persons, principals, identity links, memberships, organizations, positions |
| Authentication | Routing, provider capabilities, validated identity, assurance, credential and session lifecycles |
| Authority | Permission and role catalog, duties, assignments, delegation, path resolution |
| Context | Fact definitions, observations, authority registry, contributors, derivation, planning, snapshots |
| Policy & Rules | Operation binding, policy lifecycle, canonical typed rule AST, validation, simulation, rendering, evaluator adapters |
| Authorization & Enforcement | Request factory, orchestrator, PDP, combination, obligations, PEP, query scope, execution revalidation |
| Security & Operations | Audit, revisions, revocation, caches, monitoring, configuration, extension governance |
| Administrative experience | Guided setup, user/access/responsibility management, policy builder, access explanation |

## Start here

- [Documentation index](docs/README.md)
- [C4 architecture views](docs/architecture/c4-model.md)
- [Authentication component specification](docs/design/authentication.md)
- [Operation and policy semantics](docs/design/operation-policy.md)
- [Authentication threat and acceptance scenarios](docs/security/authentication-validation.md)
- [Architecture decision register](docs/adr/README.md)

## Status and boundaries

This package is documentation only, not a working solution. It consolidates the original v0.1 proposal and subsequent design discussions. The quoted design principle and documentation direction are agreed; detailed authentication contracts, provider matrix and new policy semantics are proposed for review. No existing Rule Builder code has been changed or tested. PostgreSQL remains the reference persistence direction; exact .NET target, packages, operational SLAs and production deployment remain open. Diagrams are editable Mermaid source, not verified rendered assets.

## Repository bootstrap — 2026-12-02

The inherited v0.2 architecture baseline above is preserved. This repository now contains a **design-first Phase 1 solution scaffold**, not implemented authentication. Open `Dastan.Auth.slnx` in Visual Studio 2026 or use a stable .NET 10 SDK and CLI. No production C# source or unit test cases exist yet.

- [Solution and dependency boundaries](docs/architecture/solution-structure.md)
- [Authentication Phase 1 scope and acceptance gate](docs/design/authentication-phase-01.md)
- [Engineering workflow, build and Git](docs/development/workflow.md)
- [Optional Docker development dependencies](infra/docker/README.md)

Next: review provider instances, capabilities and routing contracts before implementation. Existing Rule Builder source is not copied or altered. Local build, NuGet audit, Mermaid rendering and Docker startup remain unverified.
