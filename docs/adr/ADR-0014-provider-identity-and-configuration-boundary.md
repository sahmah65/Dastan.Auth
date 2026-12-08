# ADR-0014 — Provider identity and configuration boundary

Status: Proposed | 2026-12-05

## Context

Local and federated authentication must use common contracts without treating vendors as interchangeable protocols or exposing their secrets. Multiple configured instances may share a mechanism while maintaining independent trust settings. Provider references must remain stable across name changes and must bind security-relevant configuration at authentication time.

## Decision

- Use an extensible semantic mechanism key and a distinct opaque configured instance ID.
- A provider instance binds exactly one type and one Identity Domain for its lifetime. Identity-namespace changes require controlled replacement/migration.
- Keep provider-specific typed settings and protected secret references outside the common descriptor.
- Use a positive monotonic security revision per instance; advance atomically for security-relevant changes, not cosmetic labels or health.
- Distinguish Draft, Enabled, Disabled and terminal Retired lifecycle states. Enable only after approved validation.
- Pin pending authentication to approved instance/configuration revision and route; reject stale or disabled completion by default.
- Prefer minimal Identity-owned `IdentityDomainId` in `Dastan.Auth.Identity.Contracts`, subject to review before implementation. Do not create a universal SharedKernel.
- Keep Authentication.Contracts free of runtime and infrastructure dependencies. Capability and routing behavior remain separate units; no generic workflow runtime dependency.

## Alternatives considered

Closed enum of provider products; vendor-specific common DTOs; arbitrary settings dictionary; deriving instance identity from issuer or display name; shared generic identity kernel; untyped Guid identity reference until identity implementation. These are rejected or deferred as described in the provider specification.

## Consequences

Stable identifiers and immutable descriptors simplify integration and testability, but they do not confer trust. Administrative stores, protocol adapters and runtime checks remain responsible for configuration authenticity, authorization and concurrency. Identity ownership may justify a small additional contracts project and matching tests. New provider implementations do not require changes to a closed enum. Existing sessions and grants retain independent lifecycle rules.

## Validation

See [provider specification](../design/authentication/providers.md) and [test scenarios](../security/authentication-provider-validation.md). Do not mark Accepted until reviewed. Runtime security scenarios are tracked separately from contract unit tests.
