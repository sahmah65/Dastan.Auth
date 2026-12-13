# ADR-0026 — Purposeful extension metadata and explicit registration

Status: Proposed | 2026-12-13

Related: [ADR-0001](ADR-0001-simplicity-and-progressive-capabilities.md), [ADR-0008](ADR-0008-modular-vertical-slices.md), [ADR-0019](ADR-0019-semantic-identifiers-and-constant-governance.md), [ADR-0022](ADR-0022-transport-independent-services.md), [ADR-0025](ADR-0025-typed-authentication-outcomes-and-ports.md).

## Context

The developer suggested minimal interfaces or custom attributes on foundational types to facilitate special handling and runtime discovery. The goal is legitimate extensibility, but indiscriminate markers can create permanent public API commitments, dependency cycles or ambiguous discovery rules. A type's metadata cannot establish security authority or immutability.

## Decision proposed

1. Introduce a behavioral interface when a consumer needs a stable shared operation or property. Example candidate: an authentication-specific `IAuthenticationInvocationOutcome` exposing only `AuthenticationInvocationId InvocationId`, if AUTH1-06 demonstrates shared correlation/telemetry handling across result families. Do not interpret that interface as a generic successful result or trust assertion. Avoid one interface per concrete value object merely to mark it foundational. Avoid a generic ID base contract until a genuine consumer exists; identity ownership remains in each module.
2. Introduce an attribute when a concrete, documented discovery or tooling consumer needs declarative metadata. Example: kit discovery or eligible rule facts; metadata must have explicit semantics and versioning, applicable targets, multiplicity and inheritance rules. A marker alone has no authority. Do not use reflection-discovered CLR names as persisted security identities; keep explicit stable semantic IDs. Attributes cannot accept arbitrary value objects as constructor arguments, so prefer typed registration and avoid duplicating identity strings just for annotations.
3. Prefer explicit typed registration at the composition root. Bind approved kit ID, mechanism, capability ID and exact closed port/profile to an implementation and reviewed mappings. Registration and activation validation must reject missing, ambiguous or incompatible entries, unauthorized modules and stale configuration. No assembly scanning from arbitrary tenant settings, no loading a type named by an untrusted request, no last-registration-wins resolution. Discovery, if needed, is a candidate-generation step, not approval.
4. Discover only approved assemblies; verify deployment provenance and compatibility before running code. A CLR load context is not a security sandbox. Untrusted extension code needs an actual isolated execution boundary with restricted permissions and authenticated, authorized communication. Do not promise safe arbitrary runtime code loading. Cache validated immutable registration snapshots; no reflection scanning on the authentication or authorization hot path. Plan trimming/AOT compatibility explicitly; prefer explicit or generated registration when needed.
5. Keep extension metadata within the owning module unless an actual cross-module contract justifies a new dependency. No global marker assembly, universal `IDastanEntity`, common reflection dispatcher, framework-specific annotations on security contracts, or blanket retrofit in AUTH1-05. Domain contracts remain transport-independent. Attributes and interfaces do not replace invariant checks, authoritative configuration validation or trusted runtime provenance.

## Alternatives and consequences

Blanket empty interfaces or broad marker attributes are easy to add but force future consumers to guess their semantic meaning. A single behavioral interface with a clear consumer is better when shared behavior is real. Declarative metadata is useful for tooling and discovery, but introduces reflection/versioning concerns and cannot enforce runtime trust. Explicit typed registration is the safest default and works for standalone and embedded deployments; controlled discovery is an optional future adapter.

## Validation / decision gate

During AUTH1-06, exercise local and OIDC-shaped kit composition, missing/duplicate registration, wrong closed generic profile, invocation mismatch and no fallback. Determine whether common correlation handling actually merits a small interface. If adding a discovery attribute later, test duplicate and malformed metadata, unknown type/profile, allowlisted vs unapproved assembly, explicit activation and no untrusted type activation; test trimming/publish compatibility for the selected deployment. These are future requirements, not executed tests. No production attributes, generic marker interfaces or dynamic loading framework added by this ADR.
