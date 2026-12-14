# AUTH1-06 — Contract conformance implementation

Status: Source prepared; Release build and test execution pending local verification | 2026-12-14

Related: [reviewed design](contract-conformance.md), [acceptance matrix](../../security/authentication-conformance-validation.md), [phase completion record](../../development/auth1-06-phase-gate.md), [ADR-0025](../../adr/ADR-0025-typed-authentication-outcomes-and-ports.md), [ADR-0026](../../adr/ADR-0026-purposeful-extension-metadata-and-explicit-registration.md).

## Scope and evidence

Developer-reported baseline: 440 tests passed, AUTH1-05 committed and pushed. This increment introduces 53 declared xUnit cases in five test classes and eight fixture source files, all inside the existing Authentication.Contracts.UnitTests project. Expected cumulative count: 493, assuming no additional local tests or discovery differences. These are counts of source declarations (Fact and InlineData), not executed tests. No production API, project, package, lockfile, existing C4 diagram or existing documentation file is changed. No SDK is available in the preparation environment; compilation, analyzers and execution are not verified. Live repository and CI not inspected.

## Composition experiment

- LocalRequest is a fixture-only initial/continuation request family. The local adapter implements only its closed local port. An additional interaction has no assertion; the consumer cannot establish an actor until it sees the fixture-issued verification result.
- The federated adapter implements the closed federated port; Begin and Complete are distinct. It uses no real protocol, token or credential. It simulates a two-stage interaction and maps an exact issuer/subject pair within the expected Identity Domain. The local store/account mapping is separately explicit; both map to the same PrincipalReference, with different origin bindings, method observations and original authentication times.
- FixtureRegistration is a single-approved-kit candidate. The logical (kit, capability) key is represented by its fixed kit scope plus a capability dictionary. Each entry retains mechanism, exact closed port type and implementation. A trusted composition-site profile map compares the entire closed type, not just assignability. All configured capabilities must have entries before activation. Successful activation seals the candidate against edits and returns the selected typed reference. It is not a production registry, DI container, synchronization scheme or authority store.
- FixtureTransaction compares invocation ID, start instant and all six binding fields by value. Stage and current revision simulation are separate from fixture provenance. Continuation and issued-assertion references are checked against fixture-owned objects; the exact issued actor outcome can be identified in a fixture-only ingress check. Reference identity is **not a security mechanism** and must not be copied to production or remote adapters. These fixtures are sequential and do not test concurrent replay or atomic commit.
- FixtureActorConsumer uses typed resolution delegates after successful simulated verification. Missing or disabled identity and mismatched step-up Principal block establishment. No tenant membership or resource authority is inferred. Step-up positive path produces only a synthetic candidate context, not a real assurance evaluation or session update.
- Direct access-token validation exercises the typed validator and produces no application session. The renewal consumer records preparation, never commits a grant; uncertain result blocks another dispatch of the same fixture grant. Sign-out separately changes simulated local session state and records provider acknowledgement. Neither operation creates a new actor or refreshes original authentication time.

## Public API and extension metadata review

All six approved executable port signatures are consumed without changing production contracts. Exact closed profiles require more generic detail at the composition site, but ordinary consumption can use a typed reference or a kit-owned alias. A generic Execute(object) dispatcher would discard those useful checks. Real profile registration, lifetime and host API ergonomics still need Phase 02 review. Local and step-up continuation payloads belong to the owning kits; step-up continuation itself is not exercised by this smoke test.

The correlation experiment uses ActorEstablishmentOutcome and CredentialRenewalOutcome through a simple `Observe(outcome.InvocationId)` call. The recorder needs only the typed ID; neither outcome shape nor a shared success flag. A prospective IAuthenticationInvocationOutcome would replace explicit ID projection but would not eliminate a requirement of this consumer. **Recommendation: retain the current contracts and defer the shared interface.** No marker interfaces or discovery attributes are introduced. Revisit when a concrete heterogeneous outcome consumer needs more than an ID or a defined discovery/tooling use case appears. This is a source-level ergonomics observation, not a measured runtime benchmark or final published API stability claim.

## Traceability (tests written; all pending execution)

| ID | Representative tests (class / method) |
|---|---|
| CONF-01 | LocalSignIn / LocalOnlyAdapterComposesWithTypedConsumer |
| CONF-02 | LocalSignIn / AdditionalInteractionMustCompleteBeforeActorAndCannotBeReused; ContinuationBeforeInitialInteractionIsRejected |
| CONF-03 | FederatedSignIn / BeginThenCompleteMapsOnlyAfterVerification |
| CONF-04 | AuthenticationOutcomeConsumption / ExplicitLocalAndFederatedMappingsResolveSamePrincipalButKeepEvidenceDistinct |
| CONF-05 | CapabilityRegistration / MissingExecutableRegistrationBlocksActivation; AllConfiguredCapabilitiesMustBeRegisteredBeforeActivation |
| CONF-06 | CapabilityRegistration / DifferentClosedGenericProfileIsRejected |
| CONF-07 | FederatedSignIn / CallbackWithSubstitutedBindingIsRejected; CallbackBeforeBeginOrRepeatedCallbackCannotEstablishActor |
| CONF-08 | LocalSignIn / FailureDoesNotEstablishActorOrFallBack (typed selection has no fallback path; not a production router test) |
| CONF-09 | AuthenticationOutcomeConsumption / RenewalPreparationOrUncertaintyDoesNotReplaceActor; LocalSessionInvalidationIsIndependentOfProviderSignOut |
| CONF-10 | AuthenticationOutcomeConsumption / FabricatedAssertionWithMatchingMetadataIsNotFixtureIssued |
| CONF-11 | CapabilityRegistration / DuplicateRegistrationDoesNotReplaceApprovedImplementation; ActivatedFixtureRegistrationCannotBeEdited |
| CONF-12 | CapabilityRegistration / WrongMechanismOrKitCannotRegister; WrongPortFamilyIsRejectedEvenWhenImplementationMatchesThatFamily; UndeclaredCapabilityCannotRegisterEvenWithCorrectPort; SupportedButUnconfiguredCapabilityCannotReplaceApprovedSelection |
| CONF-13 | FederatedSignIn / CallbackWithSubstitutedBindingIsRejected; EquivalentBindingValuesDoNotRequireSameDescriptorReference |
| CONF-14 | LocalSignIn / AdditionalInteractionMustCompleteBeforeActorAndCannotBeReused; FederatedSignIn / CallbackBeforeBeginOrRepeatedCallbackCannotEstablishActor; ContinuationFromAnotherFixtureTransactionIsRejected |
| CONF-15 | FederatedSignIn / CurrentRevisionChangeBlocksCallbackOrFinalization |
| CONF-16 | AuthenticationOutcomeConsumption / MissingOrDisabledPrincipalCannotEstablishActor; SameSubjectFromDifferentIssuerDoesNotResolve |
| CONF-17 | AuthenticationOutcomeConsumption / UnknownOrHistoricalAuthenticationTimeIsNotReplacedByObservation |
| CONF-18 | AuthenticationOutcomeConsumption / RenewalPreparationOrUncertaintyDoesNotReplaceActor |
| CONF-19 | AuthenticationOutcomeConsumption / AccessTokenPortDoesNotInventApplicationSession; existing executable port signature tests |
| CONF-20 | AuthenticationOutcomeConsumption / StepUpRequiresSamePrincipalBeforeCandidateContext |
| CONF-21 | LocalSignIn / PreCancellationPropagatesWithoutDispatch |
| CONF-22 | AuthenticationOutcomeConsumption / NullAdapterOutcomeFailsSafely |
| CONF-23 | AuthenticationOutcomeConsumption / HeterogeneousOutcomesCanBeCorrelatedByExplicitIdentifier |
| CONF-24 | ContractBoundary / IdentityContractsReferenceOnlyPlatformAssemblies; AuthenticationContractsReferenceOnlyPlatformAndIdentityContracts; AllSixPortsRemainInterfacesWithCancellationAndTransportNeutralInputs; source project inspection |

Class abbreviations are the corresponding `*ConformanceTests` names (ContractBoundaryTests for the last row). The direct assembly reference test is an approximate guard: it permits BCL-style System.* names, not an exhaustive dependency/security audit. A future packaging gate should inspect the resolved dependency graph and deployment manifest too.

## Remaining gates and limitations

Do not infer real credential validation, cryptographic proof, provider availability, replay protection under concurrency, authoritative registration, identity lifecycle consistency, actual revocation, actual grant persistence, assurance, remote trust, or object-level authorization from a fixture. The existing OUT-R, routing, context and BAC scenarios remain pending their owning phases. No Colloquy, Redis, broker, gRPC or actual OIDC dependency is introduced. There are no performance claims based on the test-only registry. Retain the protected payslip scenario for future resource enforcement.

After the developer runs locked restore, Release build and all tests, record SDK, commit, counts and any fixes in the existing phase completion record. Review documentation/ADR indexes, public API and deferred requirements before marking Phase 01 complete. This file does not override the open phase gate.
