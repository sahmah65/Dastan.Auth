# ADR-0025 — Typed authentication outcomes and capability ports

Status: Proposed | 2026-12-13

## Context

AUTH1-01–04 introduced provider, capability, routing, principal and evidence contracts. The latest local test and commit gate is confirmed by the developer. The system needs executable ports without collapsing verified protocol identity, internal actor establishment, renewal, provider logout and authorization into one success flag. Embedded-first, distribution-ready services must preserve uncertainty across network or persistence failure.

## Decision

Use distinct closed result families with mandatory invocation correlation and validated payloads. Separate a typed provider assertion from normalized internal authentication evidence and the final actor establishment result. Distinguish missing credentials, rejection, ineligibility, unsupported/misconfigured operations, stale binding, unavailability, proven cancellation before effect and uncertain effects. Stable diagnostic codes are culture-independent, with independently sanitized Persian/English presentation. No secrets or raw exception payload in common outcomes.

Use six operation-specific, transport-neutral typed capability ports, with kit-owned concrete inputs, assertion and interaction types. Register and validate their exact closed signatures against approved capability, kit/profile and provider revision; do not introduce a universal object dispatcher. Preserve framework/protocol adapters and grant custody. Renewal Prepared is not a committed grant or fresh authentication; provider Acknowledged is not global logout. Session invalidation is independent. A stateful operation's ambiguous completion is reconciled by its coordinator; no blind retry or weaker fallback. Session/grant state machines remain separate and will be finalized in their owning phases.

## Alternatives

A common Boolean result with nullable payloads permits contradictory states. An exception-only design obscures normal security rejections and ambiguous effects. A universal provider or workflow interface forces unsupported methods and weakens operation-specific semantics. Fully concrete provider inputs in core couple it to protocol/framework details; arbitrary object dictionaries erase the typed boundary. Generic *operation-specific* ports are proposed as the middle ground and must be justified by representative local/OIDC composition in AUTH1-06.

## Consequences

More explicit types, outcome handling and mapper review; no new project, framework, wire or workflow dependency. Closed cases reduce invalid result combinations but cannot make arbitrary inputs trustworthy. Generic payload constraints do not guarantee immutability or secrecy. Real runtime verification, protected continuation, grant state, exact concrete protocol DTOs and distributed recovery remain deferred. Do not equate metadata/unit test conformance with runtime security. Authorization and object-level enforcement remain mandatory.

See [outcomes and ports](../design/authentication/outcomes-and-ports.md), [validation](../security/authentication-outcome-validation.md), [ADR-0023](ADR-0023-authentication-evidence-and-trusted-context.md), [ADR-0022](ADR-0022-transport-independent-services.md), [ADR-0024](ADR-0024-resource-level-access-enforcement.md).
