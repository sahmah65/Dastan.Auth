# ADR-0013 — Dastan.Colloquy Integration Boundary

**Status:** Proposed

## Context

Dastan.Colloquy provides reusable capability-oriented execution, workflow coordination, durable state, recovery, event interaction and distributed execution infrastructure.

Several of its architectural concepts are applicable to Dastan Auth, particularly capability composition, context acquisition, structured outcomes, dependency validation and long-running administrative workflows.

However, authentication and authorization require specialized security semantics, trust boundaries, consistency guarantees and predictable execution costs.

## Decision

- Dastan Auth and Dastan.Colloquy remain independently consumable infrastructures.
- Neither core infrastructure shall require the other as a mandatory dependency.
- Dastan Auth may adopt proven architectural patterns and selectively reuse suitable infrastructure components.
- Authentication and authorization hot paths shall not require durable Conversation execution.
- Optional integration adapters may expose Dastan Auth operations as Colloquy capabilities.
- Colloquy may coordinate long-running security administration workflows.
- Dastan Auth remains the authoritative owner of its security state, authorization semantics and enforcement requirements.
- Workflow decisions shall never override authorization decisions or mandatory security invariants.
- Resumed security-sensitive operations shall revalidate applicable current authority and security requirements.
- Any reused component must satisfy Dastan Auth's security, correctness, performance and compatibility requirements.

## Alternatives considered

1. Make Dastan Auth depend directly on the complete Colloquy Runtime.
2. Merge both infrastructures into a single solution and product.
3. Reimplement all potentially reusable infrastructure independently.
4. Maintain independent cores with selective reuse and optional integration.

The fourth alternative is selected as the proposed direction.

## Consequences

Dastan Auth retains a lightweight deployment model while preserving access to sophisticated workflow coordination when required.

Some integration adapters and independently validated contracts will be necessary.

The current Colloquy implementation must undergo additional validation before being used for security-critical durable execution.

## Validation criteria

- Dastan Auth operates correctly without Colloquy.
- Colloquy operates correctly without Dastan Auth.
- No circular project dependencies exist.
- Workflow recovery cannot bypass authentication or authorization.
- Security state changes remain controlled by their authoritative Dastan Auth modules.
- Optional integrations pass security, concurrency, recovery and performance tests.