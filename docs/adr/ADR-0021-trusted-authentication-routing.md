# ADR-0021 — Trusted authentication routing and invocation binding

Status: Proposed | 2026-12-08

## Context

Multiple providers may use the same mechanism, share an issuer or serve different identity domains. Caller preferences are not trustworthy routing authority. Configuration changes may occur while authentication is in flight. Standalone deployments need a secure automatic default without a routing administration UI.

## Decision

- Use host-registered entry points and explicitly approved routes, each targeting one provider instance, expected domain and capability.
- Keep route revision independent of provider security revision; bind invocation to both and the selected kit. Recheck current entry point selection policy independently.
- Treat hints only as candidate selectors within the approved set. Reject invalid explicit selection; no implicit fallback or priority based on health. Setup creates the default local route explicitly.
- Separate interactive initiation, bound callbacks and inbound access-token dispatch. Later grant/session operations remain anchored to existing trusted state.
- A binding is structural metadata, not authentication evidence or a security token. Runtime registry and protocol validation, plus checks at security-state commitment, establish actual eligibility.
- Use explicit validation rules rather than a generic policy engine or Colloquy for ordinary routing. Keep provider-specific settings and framework schemes in adapters.
- Retain existing projects and typed identifier conventions; finalize executable router outcomes in AUTH1-05.

## Alternatives

Select providers by raw user hint; use framework scheme name as domain identifier; use a global default on failure; pin provider only; make routing a configurable workflow. These either obscure the trust boundary or introduce unnecessary complexity.

## Consequences

Additional route metadata and revision checks are needed. Simple setup hides them. Administrators receive actionable diagnostics; disabled/stale/inconsistent routes cannot be activated or used. External provider calls cannot be made atomic with local state; late results are guarded at the owning security-state boundary. Distributed consistency semantics and transaction protection remain later milestones.

## Validation

See [routing design](../design/authentication/routing.md) and [acceptance scenarios](../security/authentication-routing-validation.md).
