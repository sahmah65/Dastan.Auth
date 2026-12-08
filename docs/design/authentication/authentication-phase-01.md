# Phase 1 — Authentication contracts

Status: design review pending; no C# contracts implemented | 2026-12-02

## Goal and non-goals

Define the minimal stable vocabulary and contracts needed by the local and OIDC authentication scenarios, preserving provider portability and security. Phase 1 does not perform sign-in, issue tokens, persist credentials, implement sessions, or establish authorization decisions. No external infrastructure is required for contract tests.

## Work sequence (review design first for each unit)

| Unit | Design subject | Initial acceptance criteria |
|---|---|---|
| AUTH1-01 | Provider type, configured provider instance and identity references | Stable opaque IDs; no secret values or arbitrary client-selected issuer; explicit ownership and equality |
| AUTH1-02 | Capability declarations and capability-specific ports | Unsupported capabilities explicit; instance-specific configuration; invalid combinations rejected |
| AUTH1-03 | Authentication route and route selection | Approved routes only; distinguish candidate selection from validation; pin route/config revision and reject stale/disabled route according to security rules |
| AUTH1-04 | Authentication context and evidence | Only validated identity evidence; no raw tokens; human and workload actors; independent authentication time and token renewal |
| AUTH1-05 | Typed outcomes and lifecycle vocabulary | No credential vs invalid vs dependency failure vs uncertain; never equate failure with success; separate session/grant/evidence lifetimes |
| AUTH1-06 | Contract conformance | Minimal consumer fixture, local and OIDC shape validation, dependency review, no infrastructure dependencies |

The first three units form a single conceptual review topic. Exact types, nullable semantics, cardinalities, validation, public construction mechanisms, serialization needs and secret references must be settled in individual specifications before writing them. Do not create a universal provider interface or speculative abstractions. Resolve identity references with the identity owner before publishing contracts. Use framework-provided TimeProvider where needed; do not introduce a custom clock without a demonstrated requirement.

## Trust boundary sketch

```mermaid
flowchart LR
    U[Untrusted sign-in input] --> R[Approved route selection]
    R --> V[Protocol-specific validation]
    V --> I[Internal identity resolution]
    I --> E[Trusted authentication evidence]
    E --> A[Authorization request factory]
```

Route selection and validated identity are separate. Authentication context is not a membership or authority grant. An immutable record or public constructor alone does not make inputs trusted; the host must construct trusted context only through approved validation and identity resolution boundaries.

## Phase gate

- Reviewed design and ADRs; clear ownership and non-responsibilities.
- Build and restore with no unresolved warnings; lockfiles generated and committed; validate in locked mode.
- All implemented invariants have positive/negative unit tests, deterministic inputs and meaningful assertions.
- Nonempty test suite with all expected tests executed, no unexplained skips.
- Consumer/adapter contract conformance proves that the proposed API can express both local and OIDC flows without fake universal methods. This is not an end-to-end provider integration test.
- No external services required. Actual DB, web, provider and multi-node tests begin in milestones that introduce those boundaries.
- Public API review, security review, documentation update, commit and review before proceeding to Phase 2.

See [authentication](authentication.md), [security scenarios](../security/authentication-validation.md) and [engineering workflow](../development/workflow.md).
