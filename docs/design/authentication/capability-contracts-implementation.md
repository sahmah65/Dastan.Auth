# AUTH1-02 — Capability contract implementation

Status: source prepared; local build/test pending | 2026-12-07

Baseline: [capability design](capabilities.md), [provider contracts](provider-contracts-implementation.md), [validation plan](../../security/authentication-capability-validation.md), ADR-0016. AUTH1-01 passed local tests per developer; the reported CS0436 conflict must remain resolved, with Identity.Contracts as sole owner. This package never adds another IdentityDomainId.

## Implementation

Four public types in `Dastan.Auth.Authentication.Contracts.Capabilities` and one internal helper. No project, package or changes to existing AUTH1-01 files. The semantic ID grammar is the same as AUTH1-01 (1–128 ASCII characters, lowercase letter at segment start, lowercase letters/digits/hyphens within a segment, no trailing hyphen; dot separators). IDs are distinct sealed records with get-only validated values. The shared internal helper serves the two new IDs; the existing provider type parser remains unchanged to keep this patch additive. Revisit shared parser extraction if grammar evolves; tests exercise the same cases across all three IDs.

Kit descriptors and configured sets use reference equality. Compare explicit semantic keys and provider references, or set equality for membership. Sets are defensively enumerated once into a HashSet, then frozen. Reject null/duplicate entries and the 129th entry; do not silently deduplicate or discard unsupported capabilities. `FrozenSet<T>` is BCL-provided and immutable, exposed as `IReadOnlySet<T>`. The 128-entry limit is a defensive per-set bound, not a catalog limit or a time bound for arbitrary caller-supplied iterators. Inputs must be finite trusted materialized sequences at external boundaries; do not enumerate arbitrary plugin code from untrusted input. No performance benchmark has been performed.

```mermaid
flowchart LR
    A[Provider descriptor] --> C[Capability set constructor]
    B[Kit descriptor] --> C
    D[Requested capability IDs] --> C
    C --> E{Shape and compatibility valid?}
    E -->|No| F[Reject]
    E -->|Yes| G[Immutable revision-bound metadata]
    G --> H[Future authoritative activation validator]
```

A kit type must equal the provider type. The configured set is a subset of declared support. Enabled providers cannot configure zero capabilities; non-enabled descriptors may represent empty metadata. Disabled/retired metadata may still report membership. `Supports` and `IsConfigured` do not mean eligible, registered, authorized or healthy. A constructed descriptor or set is not proof of approved registration. The authoritative registry must check kit selection, implementation binding, provider reference, current revision and trust. This unit provides structural rejection, not the administrative configuration validator or runtime enforcement.

## Test traceability

| Design scenario | Test coverage |
|---|---|
| CAP-T01–04 | Both identifier test classes: accepted/rejected syntax, length, cultures, equality/hash |
| CAP-T05–08 | Both collection test classes: missing inputs, duplicate/null elements, bound, empty metadata |
| CAP-T09–15 | Capability set tests: enabled empty rejection, binding, mismatch, subset, independent instances, custom IDs |
| CAP-T16–17 | Both collection test classes: mutation of source and attempted mutation through ISet |
| CAP-T18–20 | Status-independent metadata, set equality, null query rejection |

Additional test covers bounded enumeration of oversized supported sets. All CAP-R01–20 remain deferred to real runtime boundaries. See [configuration validation](configuration-validation.md) for additional future activation tests.

## Local verification gate

Run locked restore, Release build and all tests; capture results and review any warnings-as-errors. No external service needed. Compilation, analyzer and runtime results have not been independently obtained in the artifact creation environment. Add docs to ADR index / solution items if desired; commit and push source, tests and docs together after successful verification.
