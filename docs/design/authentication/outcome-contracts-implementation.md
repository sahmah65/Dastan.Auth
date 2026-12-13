# AUTH1-05 — Outcome and executable port implementation

Status: Source and tests prepared; local compilation and validation pending | 2026-12-13

Related: [design](outcomes-and-ports.md), [ADR-0025](../../adr/ADR-0025-typed-authentication-outcomes-and-ports.md), [C4-AUTH-05](../../architecture/c4/04-code/authentication/outcome-contracts.md), [DYN-05](../../architecture/c4/dynamic/authentication-outcome-processing.md), [acceptance matrix](../../security/authentication-outcome-validation.md), [extension metadata proposal](../../adr/ADR-0026-purposeful-extension-metadata-and-explicit-registration.md).

## Implementation

18 top-level public types: six supporting types (diagnostic ID, failure kind, failure, catalog, assertion envelope, preparation ID), six outcome families (14 nested sealed cases), six ports. All under the existing Authentication.Contracts assembly. No new project references or NuGet dependencies. No changes to the previously validated types, diagrams or build configuration.

- Diagnostic codes use the shared semantic identifier grammar and preserve the ten approved literal values. The named catalog owns a private frozen code-to-kind map; built-ins reject every incompatible defined kind, while custom codes are structurally valid but not registered or safe to expose. Failure kind values 1–9 are pinned. No raw messages, exceptions, arbitrary diagnostic bags or retry flag.
- `VerifiedProviderAssertion<TAssertion>` validates its invocation, non-null payload and canonical UTC observation at/after invocation start. It uses the existing internal `CanonicalSecurityTime`. It does not own internal identity resolution. The get-only envelope does not guarantee the generic payload is immutable, bounded, safe to serialize or genuinely verified.
- All six families have a private base constructor, inherited get-only `InvocationId`, and public sealed nested cases with validated non-null payloads. Verified and Established derive their IDs from the payload rather than accepting a contradictory ID. Explicit cases require non-null ID. No cross-family base/interface is introduced speculatively; see ADR-0026. Nested cases intentionally express a closed set; no analyzer suppression was added. C# does not enforce exhaustive matching for these hierarchies, so consumer code must fail closed for unexpected or null results.
- `CredentialRenewalOutcome.Prepared.PreparationId` is an opaque reference only. `Acknowledged` is not a local logout or revocation statement. `Established` is not authorization. Context finalization requires authoritative checks and applicable commitments in later phases.
- All six generic ports match the reviewed signatures, with `Task`, typed request/response and `CancellationToken`. No implementations, universal dispatcher, HTTP/gRPC types or Colloquy dependency. Generic constraints provide reference-type shape only. AUTH1-06 must test real typed composition before API stabilization.

## Traceability (source-level, not executed)

| Acceptance IDs | Test class(es) |
|---|---|
| OUT-C01–C03 | AuthenticationDiagnosticCodeTests |
| OUT-C04–C10 | AuthenticationFailureTests |
| OUT-C11–C14 | VerifiedProviderAssertionTests |
| OUT-C15–C16 | IdentityVerificationOutcomeTests |
| OUT-C17–C18 | InteractionStartOutcomeTests |
| OUT-C19–C21 | InteractiveIdentityOutcomeTests and all six outcome family tests |
| OUT-C22 | CredentialRenewalPreparationIdTests |
| OUT-C23–C24 | CredentialRenewalOutcomeTests |
| OUT-C25–C26 | ProviderSignOutOutcomeTests |
| OUT-C27–C28 | ActorEstablishmentOutcomeTests |
| OUT-C29 | All six outcome family tests, assertion and failure property shape tests |
| OUT-C30 | ExecutableCapabilityContractTests (seven signatures, six interfaces); source/project dependency review |

Tests use existing deterministic ContextTestData and new test-only payload types. Literal catalog assertions intentionally pin semantic values. No runtime registry, protocol handlers, session/grant persistence, credential validation, authorization or dynamic loader implemented. OUT-F01–F10 and OUT-R01–R26 remain pending at their owning milestones; resource enforcement BAC tests remain pending.

Declared cases: 112 new; expected 440 cumulative given the 328 source baseline. Actual discovery, compilation, analyzer results and execution require local .NET SDK validation. Static package checks do not constitute a security audit or production readiness sign-off.
