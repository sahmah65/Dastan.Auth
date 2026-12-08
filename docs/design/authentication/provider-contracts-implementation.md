# AUTH1-01 — Contract implementation notes

Status: Implemented in additive source package; build and tests pending local verification | 2026-12-05

Related: [provider design](providers.md), [validation matrix](../../security/authentication-provider-validation.md), [ADR-0014](../../adr/ADR-0014-provider-identity-and-configuration-boundary.md), [localization](../localization.md).

## Contract decisions

The seven agreed types are implemented. Five value objects use sealed non-positional records with get-only properties (compiler-generated value equality); the status is a closed enum and the immutable descriptor is a sealed class with reference equality. Reference-type value objects avoid invalid default struct instances; null at public boundaries is rejected. Record equality for the string key is ordinal and case-sensitive. Hash codes are process-local, not stable persisted identifiers. No implicit conversions, setters or public parameterless constructors. The descriptor includes a get-only `Reference` property for explicit version identity comparison. Display names accept Unicode and preserve the supplied string, with nonblank and UTF-16 length validation; no normalization. No wire serialization contract is promised yet.

Provider status is descriptive. Neither a descriptor nor a reference proves provider registration, approval, currentness, identity resolution or authorization. The future administrative runtime owns transition legality, monotonic revision advancement, overflow rejection and atomic change persistence. The `long.MaxValue` revision is a valid representable revision; no increment API is introduced. Do not construct trust from caller-supplied metadata. Raw credentials are absent from the common descriptor.

`IdentityDomainId` belongs to Identity.Contracts. Person/Principal and membership types are deferred. Identity domain admission and human correlation remain distinct from tenant membership and authority. A tenant may eventually admit more than one identity domain through governed configuration; no automatic cross-domain correlation.

## Dependencies

```mermaid
flowchart TD
    AT[Authentication.Contracts.UnitTests] --> A[Authentication.Contracts]
    IT[Identity.Contracts.UnitTests] --> I[Identity.Contracts]
    A --> I
    A --> B[.NET BCL]
    I --> B
```

Existing central package management is retained. Production projects have no external package references. Identity test project uses the same centrally managed xUnit and test SDK references as the scaffold. No Docker dependency.

## Acceptance traceability

| Scenario IDs | Tests |
|---|---|
| P-U01–05, P-U20 | AuthenticationProviderTypeIdTests |
| P-U06–08 | AuthenticationProviderInstanceIdTests, IdentityDomainIdTests |
| P-U09–10 | ProviderSecurityRevisionTests |
| P-U11–12 | AuthenticationProviderReferenceTests |
| P-U13–19 | AuthenticationProviderDescriptorTests |
| LOC-11–12 | AuthenticationProviderTypeIdTests, AuthenticationProviderDescriptorTests |

Runtime scenarios P-R01–20 remain deferred, including revision increment, stale callback, lifecycle transition and trust enforcement. Tests in this package have not been executed. Run the local gate before marking complete. No benchmark or production readiness claim is made.
