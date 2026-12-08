# Authentication configuration validation

Status: Proposed refinement | 2026-12-07

## Purpose and ownership

A configuration validation application service coordinates checks before save/activation; individual domain objects and adapter validators own their invariants. UI guidance is not an enforcement boundary. Keep structural checks in contracts; comprehensive validation belongs to the administrative application layer. No dependency on a validation framework, Colloquy or a generic dependency graph is required now.

## Validation stages

1. Guided editor: filter relevant choices and explain prerequisites.
2. Structural: validate identifiers, collection bounds, duplicates, types, required shape and declared support.
3. Semantic: validate combination, provider-specific settings and actual required security properties.
4. Dependency: validate registered kit/ports, protected storage, routing, deployment guarantees; distinguish structural registration from live health.
5. Activation: authorize administrator, validate against authoritative versions, atomically publish configuration and advance security revision with concurrency protection; a validation report for a prior draft is insufficient.
6. Runtime: recheck current binding/revision, eligibility and dependency availability at appropriate security boundaries. No implicit fallback.

```mermaid
flowchart TD
  Edit[Authorized configuration editor] --> Check[Server-side validation]
  Check -->|Safe incomplete input| Draft[Isolated inactive draft]
  Check -->|Invalid structure| Reject[Reject with diagnostics]
  Check -->|Valid candidate| Activate[Activation use case]
  Activate --> Verify[Authoritative checks and revision validation]
  Verify -->|Pass| Publish[Atomic publication]
  Verify -->|Fail| Keep[Preserve still-valid approved state or deny]
  Publish --> Runtime[Runtime eligibility checks]
```

Safe incomplete input may be stored as explicitly inactive, access-controlled draft input, not as executable domain state. Do not retain unsafe payloads or raw secrets in draft records or diagnostics. Drafts must not accidentally become active. Validate when saving an active configuration and again at activation; compare expected revisions so concurrent edits cannot bypass validation. Availability probing has side effects and security implications (e.g. approved endpoints, bounded timeouts); it is distinct from shape validation. A valid configuration may experience an outage later. Do not auto-reenable revoked state or retain previously active state if its independent security requirements no longer hold.

## Diagnostics and UX

Return stable diagnostic codes, severity, safe field paths, localized message keys and sanitized parameters, and suggested remediation. Example proposed keys: `auth.config.unsupported-capability`, `auth.config.grant-store-required`, `auth.config.coordination-required`. Aggregate independent problems where feasible, rather than forcing one correction per attempt; suppress dependent errors when prerequisites fail. Technical diagnostics remain separate from safe admin-facing messages; never expose tokens or client secrets. Persian and English labels, RTL/LTR presentation and locale switching must not affect validation. Severity is policy-controlled, not user-selectable. Do not parse exception messages as codes. Future service validates input DTOs and constructs contracts only when valid; constructors remain defense in depth.

## Acceptance scenarios (future runtime)

| ID | Scenario | Expected |
|---|---|---|
| CFG-01 | UI restricts supported capabilities but direct API requests unsupported one | Server rejects |
| CFG-02 | Missing credential configuration | Inactive safe draft only; no activation |
| CFG-03 | Multiple independent missing prerequisites | Safe actionable report in both languages |
| CFG-04 | Missing registered implementation or wrong kit | Activation blocked |
| CFG-05 | Rotating grants without required coordination | Activation blocked |
| CFG-06 | Concurrent changes between validation and activation | Revision mismatch; revalidate, no stale publication |
| CFG-07 | Activation fails | Existing independently valid active config unchanged; otherwise deny |
| CFG-08 | Disabled provider or unavailable dependencies after activation | Appropriate runtime failure, no downgrade |
| CFG-09 | Unauthorized draft save or activation | Denied |
| CFG-10 | Diagnostic contains secrets or unsafe external payload | Redacted/rejected |
| CFG-11 | Switching fa-IR/en-US | Same blocking diagnostics and semantics |
| CFG-12 | Local-only deployment | Valid without cache, broker or external identity provider |

AUTH1-02 implements structural checks only; executable registry, validation diagnostics, persistence, approval, activation and runtime checks are deferred to owning use cases.
