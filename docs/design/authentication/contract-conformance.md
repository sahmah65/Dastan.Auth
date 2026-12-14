# AUTH1-06 — Authentication contract conformance

Status: Proposed — design review | 2026-12-13

Related: [Phase 01 plan](../authentication-phase-01.md), [outcomes and ports](outcomes-and-ports.md), [previous validation matrix](../../security/authentication-outcome-validation.md), [ADR-0026](../../adr/ADR-0026-purposeful-extension-metadata-and-explicit-registration.md), [transport independence](../transport-independent-services.md), [C4-AUTH-05](../../architecture/c4/04-code/authentication/outcome-contracts.md).

## 1. Objective

The developer reports all 440 tests passing and AUTH1-05 committed and pushed. This is the regression baseline, not an independently observed CI result. AUTH1-06 asks whether the contracts compose naturally for representative consumers, whether their security distinctions survive composition, and whether the dependency and public API boundaries are suitable for Phase 02.

This is a test-only vertical slice. No real credentials, authentication provider, ASP.NET Core handler, cryptography, session/grant persistence, workflow engine, network, or authorization enforcement is introduced. Fixture outcomes do not establish actual identity. Retain the current public API unless a conformance failure or concrete consumer justifies a documented change.

## 2. Proposed test structure

Use the existing `Dastan.Auth.Authentication.Contracts.UnitTests` project. No additional project or package is needed. Place test-only types under `Conformance/Fixtures/`; scenarios under `Conformance/`. Fixture types are internal where possible; xUnit test classes remain discoverable. Keep helpers small, scenario-specific, deterministic, and clearly named as test doubles. Do not copy fixture implementations into production.

| Test file (proposed) | Responsibility |
|---|---|
| `LocalSignInConformanceTests.cs` | Initial request, additional interaction, completion, failure |
| `FederatedSignInConformanceTests.cs` | Begin, complete, same invocation, stage and revision |
| `CapabilityRegistrationConformanceTests.cs` | Exact typed profile, registration uniqueness and support |
| `AuthenticationOutcomeConsumptionTests.cs` | Assertion mapping, no fallback, non-identity outcomes, correlation |
| `ContractBoundaryTests.cs` | Dependency direction, API review, payload ownership |

Use the existing xUnit and analyzer configuration. Keep all fixed IDs and UTC instants deterministic; no wall-clock sleeps. Cancellation tests use deterministic signals or pre-cancelled tokens. No production transport dependency.

## 3. Two minimal representative consumers

### Local-shaped fixture

Use `ILocalCredentialSignIn<LocalRequest, LocalAssertion, LocalInteraction>`. These are fixture types, not Phase 02 DTOs. `LocalRequest` is a closed two-case request (initial and continuation). Use synthetic test input representing acceptance/rejection rather than actual password or MFA verification. `LocalAssertion` contains a fixture account key; `LocalInteraction` identifies a fixture continuation. The fixture identity resolver maps the approved domain/account-store/account key to a known internal Principal. It does not derive identity from a request's username or arbitrary claimed PrincipalId.

1. Establish fixture-approved route, provider, kit and configured capability snapshots using existing contracts.
2. Call local port through a typed consumer.
3. A required interaction must produce no assertion, actor or session. A continuation must match the original invocation and expected stage; the fixture records consumption and refuses reuse. A verified assertion enters the resolver and evidence mapper.
4. Construct `AuthenticationEvidence` and direct-credential `AuthenticatedActorContext` only after fixture checks. An application-session outcome may be modeled separately with an explicitly successful fixture commitment; no real session creation claim. Failures must not produce an Established result or invoke another kit.

The local-only fixture implements only its local capability. It does not have dummy unsupported methods.

### OIDC-shaped fixture

Use `IFederatedInteractiveSignIn<FederatedStart, FederatedCallback, FederatedAssertion, FederatedInteraction>`. Begin emits `InteractionRequired`; it cannot produce an authenticated actor. Complete resumes the same fixture transaction and invokes the port with the original invocation. A fixture assertion contains an exact issuer and subject, with optional original authentication time. Resolve the pair within the expected Identity Domain through a preconfigured mapping. Do not use email to correlate. For a common identity demonstration, explicitly configure the local and federated fixture keys to resolve to the same Principal; this is not automatic correlation.

The fixture simulates an approved handoff and a verified callback. It does NOT implement OAuth/OIDC, state, nonce, PKCE, token parsing, cryptographic verification or secure transaction storage. Those tests remain deferred to the real adapter phase.

```mermaid
flowchart TD
    L[Local-shaped test adapter] --> LV[Typed local assertion]
    O[OIDC-shaped test adapter] --> OV[Typed federated assertion]
    LV --> LR[Local fixture identity mapping]
    OV --> OR[Federated fixture identity mapping]
    LR --> E[Canonical authentication evidence]
    OR --> E
    E --> C[Actor context after fixture checks]
    C --> A[Established outcome for original invocation]
    F[Failure or interaction] --> N[No established actor]
```

This is an explanatory test-flow sketch, not an additional authoritative C4 diagram.

## 4. Explicit typed registration experiment

Use a small test-only composition helper. The registration key is `(KitId, CapabilityId)` with one exact closed executable port per pair in this experiment. Store mechanism and exact closed interface type as metadata; the concrete implementation is passed through a typed reference. Distinguish declared support, configured capability and executable registration. Reject missing registrations for selected configured capabilities, duplicate keys (including duplicates of the same implementation), incompatible mechanism, undeclared capability, wrong closed generic profile, implementation not assignable to the exact port, and mismatch with the approved invocation's kit/capability. Validate a candidate before publishing the fixture snapshot. No last-wins behavior. No loading a type from text or untrusted configuration. Multiple profiles for a kit/capability pair are not required here; future profile identity may be justified by real adapters.

Illustrative fixture call, not a public API:

```csharp
registry.Add<ILocalCredentialSignIn<LocalRequest, LocalAssertion, LocalInteraction>>(
    kitDescriptor, AuthenticationCapabilities.LocalCredentialSignIn, localAdapter);
```

A trusted fixture capability-to-port mapping must also check that the chosen open generic interface corresponds to the semantic capability; simply testing assignability to a caller-selected `TPort` would accept the wrong operation. Test the wrong family and wrong closed generic arguments independently. Prefer typed consumption at the composition site. No universal `ExecuteAsync(object)`, generic service locator, or production registration framework. Real registry/DI lifetime and activation atomicity remain later work.

## 5. Consumer checks and correlation

Compare invocation ID and the original binding's route reference, entry point, Identity Domain, provider reference, kit ID and capability ID against the expected fixture transaction. Compare semantic fields by value, not descriptor reference equality. Check expected stage, simulated authoritative current revisions, and fixture-issued result provenance. A matching ID alone is insufficient. Supply a fabricated, structurally valid assertion with a matching ID and binding in a negative test; show it is rejected at fixture ingress. Use fixture-owned expected result/transaction state to model the trusted boundary, explicitly not a proposed production trust mechanism.

A verified result only enters identity resolution when the required stage is completed. Missing or disabled fixture identity yields no actor; unknown original auth time remains unknown. Preserve the normalized evidence and observation time. No fallback on rejection, unsupported, unavailable or uncertain outcome. Treat null/unexpected results safely. `ActorEstablishmentOutcome.InvocationId` refers to its originating identity-establishing invocation, not the current request or session revalidation. This restriction already exists in the AUTH1-05 specification; preserve it. Phase 03 will define its own session validation port rather than relabel historical evidence. A step-up result must resolve the expected Principal; final session update and policy reevaluation are later requirements.

For renewal and sign-out, exercise typed fixtures returning Prepared/Acknowledged/Failed and prove consumer logic does not establish a new actor, reset authentication age or infer local revocation. Include a lost-response/uncertain result and check no automatic retry in the fixture. Add a minimal access-token and step-up consumer smoke test to cover the remaining executable ports; no real JWT or assurance evaluation.

## 6. Extension metadata decision experiment

Exercise common invocation correlation across at least two different outcome families. Compare a typed consumer passing `outcome.InvocationId` to a small correlation helper with a prospective `IAuthenticationInvocationOutcome` that exposes that same property. Ask whether an actual shared consumer needs the outcome instance, rather than just its ID. The latter is not automatically justification for an interface. The candidate must mean originating authentication invocation consistently, not current transport request or permission. No generic IsSuccess, marker attribute, common identifier base or reflection scanner. If the interface simplifies a real consumer, propose a small separately reviewed production refinement with regression tests; otherwise retain existing contracts and record the reason. Discovery attributes stay deferred to an actual metadata consumer; registration experiments are not proof that discovery or arbitrary plugin loading is safe.

## 7. Phase gate

Run all previous tests plus conformance scenarios, in locked restore and Release build with analyzers as errors. No unexplained skips. Review public API ergonomics, references and package dependencies, ownership, failure semantics, fixture limitations and all open issues. Record actual test runner counts, commit identifier (when supplied), accepted ADR status and deferred runtime acceptance scenarios. Do not mark real provider security or resource authorization validated. If any material contract design issue is found, repair and rerun before Phase 02. See [conformance matrix](../../security/authentication-conformance-validation.md) and [phase gate record](../../development/auth1-06-phase-gate.md).
