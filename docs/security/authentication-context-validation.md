# AUTH1-04 — Authentication context validation

Status: Proposed | 2026-12-10

Related: [context specification](../design/authentication/context.md), [routing validation](authentication-routing-validation.md), [ADR-0023](../adr/ADR-0023-authentication-evidence-and-trusted-context.md).

The following are acceptance scenarios, not executed test counts. Contract scenarios are for the next unit implementation. Runtime scenarios are deferred to the owner of each guarantee; no passing metadata test proves runtime trust. Keep the 239 previously passed tests as the regression baseline. Use named expected parameter-name constants where testing API compatibility (CA1507); use nameof in production validation. Tests use explicit clocks/instants, no system-time dependency, no Docker for contracts. Verify build/analyzers, locked restore and complete unit suite locally.

## Contract scenarios (30)

| ID | Scenario | Expected |
|---|---|---|
| CTX-C01 | Non-empty PrincipalId | Accept non-empty GUID; reject empty; equality by value. |
| CTX-C02 | PrincipalReference null components | Reject null domain or principal ID. |
| CTX-C03 | PrincipalReference equality | Both domain and principal ID determine value equality; no cross-domain equality. |
| CTX-C04 | PrincipalKind values | Accept defined kinds; reject zero and undefined values at evidence boundary. |
| CTX-C05 | Invocation identifier | Reject empty GUID; value equality; distinct type from PrincipalId/session ID. |
| CTX-C06 | Invocation missing components | Reject null invocation ID or binding. |
| CTX-C07 | Invocation UTC start | Reject default/nonzero offset; preserve canonical instant. |
| CTX-C08 | Invocation immutable | No public mutation; retains exact binding. |
| CTX-C09 | Method identifier valid | Same grammar, length and custom extensibility as existing IDs. |
| CTX-C10 | Method identifier invalid | Reject null/uppercase/invalid segments/Unicode controls/overlength. |
| CTX-C11 | Method culture independence | Same result under Persian, English and Turkish. |
| CTX-C12 | Evidence missing components | Reject null origin, principal or method collection. |
| CTX-C13 | Evidence domain mismatch | Reject principal outside expected binding domain. |
| CTX-C14 | Evidence principal kind | Retain authoritative metadata value; reject undefined kind. |
| CTX-C15 | Evidence UTC observation | Reject default/nonzero offset and observation preceding invocation start. |
| CTX-C16 | Unknown auth time | Accept null; do not replace with observed or invocation time. |
| CTX-C17 | SSO authentication predates invocation | Accept known auth time earlier than invocation if <= observation. |
| CTX-C18 | Authentication time inconsistent | Reject default/nonzero offset or auth time after observation. |
| CTX-C19 | Method collection empty | Accept no positive method evidence; no implied assurance. |
| CTX-C20 | Method collection null item | Reject. |
| CTX-C21 | Duplicate methods | Reject duplicates by value. |
| CTX-C22 | Method collection bound | Accept up to 32; reject 33rd entry and stop enumeration. |
| CTX-C23 | Method snapshot immutability | Source mutation does not affect snapshot; no mutable collection escape. |
| CTX-C24 | Evidence immutable origin | Retain exact origin, principal and timestamps; no mutation. |
| CTX-C25 | Session ID | Reject empty GUID; value equality; not interchangeable with other IDs. |
| CTX-C26 | Context missing evidence | Reject null evidence. |
| CTX-C27 | Context origin shape | DirectCredential requires no session ID; ApplicationSession requires one; reject zero/undefined origin. |
| CTX-C28 | Context validation UTC | Reject default/nonzero offset and validation earlier than observation. |
| CTX-C29 | Derived actor identity | Context principal/kind come only from evidence; no alternate identity parameter. |
| CTX-C30 | Context immutability | No public mutation; preserve original evidence and separate validation instant. |

## Deferred runtime and integration scenarios (32)

| ID | Scenario | Expected |
|---|---|---|
| CTX-R01 | Caller constructs valid-shaped metadata | No trust or protected operation merely from object creation. |
| CTX-R02 | Local credential invalid | No internal actor context. |
| CTX-R03 | OIDC response unvalidated or wrong issuer | Reject; no raw claim consumption. |
| CTX-R04 | ID token used as access credential | Reject inappropriate credential profile. |
| CTX-R05 | Valid token but unknown external binding | Reject or controlled onboarding; no automatic linking. |
| CTX-R06 | Email/username collision | No automatic account correlation. |
| CTX-R07 | Pairwise subjects | Explicit governed mapping; no guessed correlation. |
| CTX-R08 | Same subject in different issuer/domain | Resolve independently; no substitution. |
| CTX-R09 | Disabled or missing principal | No new context; apply current lifecycle rules. |
| CTX-R10 | Workload token representing human incorrectly | Reject relabeling; validate profile and authoritative kind. |
| CTX-R11 | Unapproved actor delegation | Reject; keep workload and human attribution separate. |
| CTX-R12 | Unknown method or untrusted acr | No invented assurance. |
| CTX-R13 | Missing auth_time | Basic valid context possible; recent-auth requirement not met without evidence. |
| CTX-R14 | Two method labels | No automatic MFA/factor independence. |
| CTX-R15 | Evidence from unrelated attempts | No cross-attempt or cross-principal aggregation. |
| CTX-R16 | Refresh token success | Do not reset auth time or strengthen evidence. |
| CTX-R17 | Provider sign-out or renewal result | Cannot mint authentication success merely from operation success. |
| CTX-R18 | Step-up for different principal | Reject substitution; reevaluate original operation after valid step-up. |
| CTX-R19 | Clock skew/future/expired credential | Enforce trusted clock and configured profile; no invented timestamp. |
| CTX-R20 | Route/provider changed mid-flight | Reject stale commitment; validate policy generation at state boundary. |
| CTX-R21 | Established session with historical route | Apply explicit lifecycle/revocation policy, not historical binding alone. |
| CTX-R22 | Forged/expired/revoked session | No context; session ID alone insufficient. |
| CTX-R23 | Session validation without original fresh MFA | Validation timestamp does not refresh auth event. |
| CTX-R24 | API sessionless authentication | No synthetic session and no resource-server refresh. |
| CTX-R25 | Remote forged context DTO or header | Reject; reconstruct from verified workload/actor evidence. |
| CTX-R26 | Remote stale/invalid delegation or replay | Reject under approved trust profile. |
| CTX-R27 | Colloquy resumes after authority changes | Re-establish current context and authority before effect. |
| CTX-R28 | Missing membership after authentication | No implicit tenant access. |
| CTX-R29 | Persian vs English / mixed business calendar | Same context and freshness semantics. |
| CTX-R30 | Diagnostic or audit data | No secrets/raw claims; safe stable codes and bounded access. |
| CTX-R31 | Dependency unavailable / cancellation / late result | No implicit trust or stale session commitment. |
| CTX-R32 | Equivalent local and remote operation | Same security result given equivalent authoritative state/evidence; remote trust checks additionally required. |

## Acceptance gate

- Review accepted ADR and canonical property shapes; validate no dependency direction changes.
- Implement contract scenarios and record actual discovered test count, no assumed count.
- Run all existing tests plus new tests with warnings-as-errors. Do not mark deferred scenarios passed.
- Later runtime gates must establish actual trust, lifecycle, assurance, privacy, failure and transport conformance before enabling the corresponding feature.
