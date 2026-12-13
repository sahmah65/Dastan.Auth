# ADR-0022 — Transport-independent services

**Status:** Proposed  
**Date:** 2026-12-09

## Context

Dastan Auth is reusable embedded-first security infrastructure. Some installations need only in-process calls; others may require independently deployed services. Remote transport performance and failure semantics vary. The core must remain independent of these choices without assuming local and remote execution are equivalent.

## Decision

- Define application-facing service ports with explicit typed requests, outcomes and cancellation. Keep ASP.NET Core, gRPC, Protobuf, HTTP, messaging and Colloquy types outside foundational contracts and domain semantics.
- Default to direct in-process composition. Introduce a remote boundary only for demonstrated isolation, scaling, ownership or deployment needs. Prefer evaluating gRPC for internal synchronous remote calls, REST for public/interoperable APIs, and messaging for asynchronous events. Do not require any of them in standalone installations.
- Select approved adapters in the composition root. Do not allow untrusted callers to select an adapter or silently fall back to another trust boundary after failure.
- Keep transport wire schemas separate from internal domain contracts. Version them independently; validate and map incoming data through canonical constructors. Do not accept a serialized invocation binding as proof of trust.
- Authenticate and authorize remote callers at the receiving boundary. Distinguish workload identity from the human actor/initiator and delegated authority; validate tenant, operation, audience and applicable evidence. Revalidate current security state at the owning service. Apply the same domain invariants and operation-level authorization to local calls; trust of an in-process caller is not established by the mere presence of an ID.
- Use explicit bounded deadlines and cancellation, safe outcome mapping, operation-specific retry/idempotency rules, and revision-guarded state changes. A lost response or expired deadline does not establish that a remote effect did not occur. No blind retries or hedged calls for credential rotation or other non-idempotent security mutations.
- Preserve protocol-specific authentication boundaries: browser OIDC redirects/callbacks, cookie issuance and inbound bearer handling remain in their appropriate host/protocol adapters. Not every internal service or provider capability is a remote API.
- No mandatory remote PDP, distributed transaction, generic transport abstraction or new package is introduced by AUTH1-03.
- Compare local and remote options using representative end-to-end benchmarks and failure tests before adopting them for a production hot path.

## Alternatives

1. Transport-specific services: simple initially but couples domain/application behavior to hosts and protocols.
2. Mandatory gRPC across modules: unnecessary serialization/network overhead and deployment complexity for embedded use.
3. Universal RPC/message dispatcher: risks hiding critical differences in delivery and trust guarantees.
4. Transport-neutral ports with explicit adapters (selected proposal).

## Consequences

Adapters need mapping, independent wire-schema evolution, transport-level tests and security controls. Local and remote implementations may differ in latency, cancellation, consistency and failure behavior, but must preserve security invariants and documented outcome semantics. A process boundary is an explicit architectural decision, not a transparent transport switch.

## Validation

See [service boundary specification](../design/transport-independent-services.md) and [deployment diagram](../architecture/c4/deployment/optional-remote-services.md). Related: ADR-0002 (embedded-first), ADR-0013 (Colloquy boundary), ADR-0021 (trusted authentication routing).
