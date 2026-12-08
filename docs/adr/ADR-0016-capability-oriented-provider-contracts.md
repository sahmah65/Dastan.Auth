# ADR-0016 — Capability-oriented provider contracts

Status: Proposed | 2026-12-06

## Context

Providers support different mechanisms and operation subsets. The same mechanism can have multiple implementations and differently configured instances. A universal provider interface creates unsupported methods and obscures eligibility. Dastan Auth must work in local-only deployments and preserve optional Colloquy integration.

## Decision

Use stable, strongly typed capability and kit identifiers. Distinguish installed kit support, configured instance capability set, runtime eligibility and operational availability. Bind configured metadata to an exact provider reference and one selected kit; reject incompatible types, unsupported declarations and malformed sets. Validate registered typed operation bindings and prerequisites at activation and runtime. Use behavior-specific ports instead of a universal interface; defer their executable signatures until related routing/context/outcome contracts are defined. No implicit capability expansion or weaker fallback. Keep host-owned identity/session semantics outside provider ports. Keep contracts BCL-only and localized labels separate. Introduce no generic graph engine or new projects in this unit.

## Alternatives

- Universal provider interface with unsupported operations: rejected.
- Flags enum for all future capabilities: rejected; extensions would require core releases and flags invite unintended combinations.
- Generic untyped dispatcher or mandatory Colloquy runtime: rejected for core authentication.
- Infer all supported behaviors from the provider type: rejected; actual kit and instance settings matter.

## Consequences

More explicit registration and validation are required. Provider setup can remain simple using safe presets. Capability changes must participate in revision checks; declarative metadata alone cannot establish trust. Actual runtime validation and conformance are deferred to their proper units. No production implementation approved by this ADR until review.

## Validation

[Capability specification](../design/authentication/capabilities.md) and [validation scenarios](../security/authentication-capability-validation.md).
