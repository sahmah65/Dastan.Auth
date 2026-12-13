# AUTH1-04 — Authentication context contract implementation

Status: Implemented in supplied source; local build and test gate pending | 2026-12-12

Related: [context design](context.md), [ADR-0023](../../adr/ADR-0023-authentication-evidence-and-trusted-context.md), [C4-AUTH-04](../../architecture/c4/04-code/authentication/context-contracts.md), [DYN-04](../../architecture/c4/dynamic/authenticated-context-establishment.md), [validation matrix](../../security/authentication-context-validation.md), [resource access enforcement](../../security/resource-access-enforcement.md).

## Implementation

Ten public contracts, one internal helper (`CanonicalSecurityTime`), eight test classes and one shared test fixture; no project or package changes. Identity owns PrincipalId, PrincipalReference and PrincipalKind. Authentication owns invocation, evidence, session reference and actor context. Existing AUTH1-01/02/03 contracts are unchanged. IDs and references are sealed records; snapshots are sealed classes with get-only properties; enum zero is deliberately undefined and rejected at consuming boundaries. Kind is identity metadata, not authority. The code follows the approved C4-AUTH-04 property shapes.

- Constructor validation rejects missing references, cross-domain evidence, undefined enum values, non-UTC/default instants and inconsistent ordering. UTC is explicitly required, not silently normalized. Unknown original authentication time remains null; the original event may precede the invocation (SSO).
- `CanonicalSecurityTime` is a private-to-assembly shared structural check; it does not read a clock. Runtime freshness/skew/expiry use authoritative time and are deferred.
- `AuthenticationMethodId` reuses the established semantic identifier validator. No new method vocabulary is asserted. `AuthenticationEvidence.MaxVerifiedMethodCount` is 32; a private bounded snapshot rejects duplicates/nulls, stops at entry 33 and returns a FrozenSet. The limit is a defensive contract choice, not a protocol restriction. Empty or incomplete evidence is allowed, but never implies additional assurance.
- Context derives actor identity and kind from its exact evidence instance; no conflicting second identity, no Person or tenant authority facts. DirectCredential requires null SessionId; ApplicationSession requires non-null (ArgumentNullException on missing session ID). `SessionId` denotes the authoritative application session used as the current acceptance mechanism, not the provider session or another application's upstream session. A direct credential may be associated with an upstream session without making this context session-origin. The runtime validates these facts; constructing metadata does not.
- The original invocation is historical. Revalidation updates only the validation instant, not the original authentication event. No synthetic sessions, secret strings, raw claims, transport types, context cache or trust flags.

## Contract scenario traceability

| Design scenario | Test class(es) |
|---|---|
| CTX-C01–04 | PrincipalIdTests, PrincipalReferenceTests, AuthenticationEvidenceTests |
| CTX-C05–08 | AuthenticationInvocationIdTests, AuthenticationInvocationContextTests, AuthenticatedActorContextTests |
| CTX-C09–11 | AuthenticationMethodIdTests |
| CTX-C12–24 | AuthenticationEvidenceTests |
| CTX-C25 | ApplicationSessionIdTests, AuthenticatedActorContextTests |
| CTX-C26–30 | AuthenticatedActorContextTests |

Declared cases (Fact + each InlineData row): PrincipalId 2; PrincipalReference 5; InvocationId 2; InvocationContext 7; MethodId 26; Evidence 27; SessionId 2; ActorContext 18. Total 89 new cases; expected cumulative 328 if the 239-test baseline is unchanged. Discovery, compilation and execution are not verified here. All 32 CTX-R scenarios remain deferred. Runtime checks cannot be replaced by metadata unit tests. Resource-level enforcement scenarios in the linked document are additional future integration requirements.

## Verification

The developer confirmed all 239 AUTH1-03 cumulative tests passed. AUTH1-R01 CA1507 fix remains local and untouched. The package is additive and uses the existing solution structure. The supplied baseline archives were used for static comparison, not the live repository. No SDK was available in the preparation environment. Run locked restore, Release build and all tests under existing analyzer settings; record actual results before updating status. Update ADR-0023 and C4-AUTH-04 status after the gate; DYN-04 remains a proposed runtime flow. ADR-0024 is a new proposed enforcement refinement, not implemented in this increment.
