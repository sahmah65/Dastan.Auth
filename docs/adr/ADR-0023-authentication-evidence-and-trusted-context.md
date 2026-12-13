# ADR-0023 — Authentication evidence and trusted context

Status: Proposed | 2026-12-10

## Context

AUTH1-03 established immutable structural invocation bindings, not credentials. Authentication must support local users, federated users, API credentials and workload actors, embedded or remote, without inventing identity or assurance. The application also supports Persian/English and independent business calendars.

## Decision

Separate invocation context, validated provider assertions, internal principal resolution, normalized evidence and request-scoped authenticated actor context. Identity owns PrincipalId/Reference/Kind. Historical origin is retained, but current eligibility is validated independently. Use explicit direct-credential/session origin, separate UTC authentication, observation and context validation times, and nullable unknown auth time. Positive mapped method evidence is bounded and immutable; it does not imply MFA. No raw secrets, claims bags, transport types, tenant/authority facts or public trust flag. Public metadata constructors enforce structural invariants only; trusted runtime factory and ingress establish actual trust. No new projects, dependencies or workflow infrastructure. Typed adapter results/ports and lifecycle/assurance enforcement are deferred to their respective milestones.

## Alternatives

A universal SecurityContext, ClaimsPrincipal throughout the core, a raw string dictionary, or a serialized trusted-context envelope were rejected: they conflate lifecycles, lack authoritative provenance, couple to framework/wire formats or enable forged-context use. Making all evidence mandatory would misrepresent legitimate authentication where optional method/time evidence is absent. Counting method identifiers to infer assurance is unsafe.

## Consequences

More explicit types and mappings, but no change to AUTH1-01/02/03 contracts. Consumers must not treat a valid constructor as trust; authoritative checks and conformance tests are essential. Sessionless APIs need no fabricated session. Freshness policies cannot use renewal or validation timestamps as authentication time. A separate remote actor/delegation protocol and versioned assurance mapping will be required before those features are enabled.

See [context design](../design/authentication/context.md), [contract validation](../security/authentication-context-validation.md), [ADR-0021](ADR-0021-trusted-authentication-routing.md) and [ADR-0022](ADR-0022-transport-independent-services.md).
