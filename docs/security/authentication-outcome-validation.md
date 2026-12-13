# AUTH1-05 — Outcome and port acceptance scenarios

Status: Proposed, unexecuted | 2026-12-13

See [specification](../design/authentication/outcomes-and-ports.md). Contract cases are requirements for the next implementation; counts are scenarios, not runner test counts. Use positive and negative tests with deterministic data; retain the locally passed AUTH1-04 baseline. Test literals preserve semantic values, use named expected parameter constants where testing public parameter-name compatibility (CA1507).

## Contract acceptance (30 scenarios)

| ID | Scenario | Expected |
|---|---|---|
| OUT-C01 | Valid built-in or custom diagnostic ID | Preserved with ordinal value equality |
| OUT-C02 | Null, empty, malformed, uppercase or overlength diagnostic ID | Reject |
| OUT-C03 | Persian, English, Turkish cultures | Identical validation and equality |
| OUT-C04 | Built-in diagnostic constants | Stable documented semantic values |
| OUT-C05 | Default or undefined failure kind | Reject |
| OUT-C06 | Null diagnostic code | Reject |
| OUT-C07 | Built-in code assigned wrong kind | Reject |
| OUT-C08 | Custom diagnostic code with valid kind | Structurally representable; not registration |
| OUT-C09 | Missing credential versus rejected credential | Distinct kinds |
| OUT-C10 | Unavailable, cancelled before effect, uncertain | Distinct kinds |
| OUT-C11 | Null assertion or invocation | Reject envelope |
| OUT-C12 | Non-UTC/default observation time | Reject |
| OUT-C13 | Observation before invocation start | Reject |
| OUT-C14 | Observation equal to or after start | Accept, preserve |
| OUT-C15 | Verified identity case | Mandatory assertion; invocation ID derived |
| OUT-C16 | Identity verification failure | Mandatory failure and ID; no assertion payload |
| OUT-C17 | Interaction start success | Mandatory typed interaction and ID; no actor |
| OUT-C18 | Interaction start failure | Mandatory failure and ID |
| OUT-C19 | Interactive verification cases | Verified, interaction required, failed are disjoint |
| OUT-C20 | Missing interaction or failure payload | Reject each applicable family |
| OUT-C21 | Null explicit invocation ID | Reject each applicable case |
| OUT-C22 | Empty renewal preparation GUID | Reject |
| OUT-C23 | Prepared renewal case | Mandatory preparation reference; no auth evidence |
| OUT-C24 | Renewal failure including uncertain | Mandatory failure; no preparation reference |
| OUT-C25 | Provider sign-out acknowledgement | Invocation ID, no actor or local revocation claim |
| OUT-C26 | Sign-out interaction/failure | Mandatory corresponding payload, distinct cases |
| OUT-C27 | Actor established | Mandatory context, derived origin invocation ID |
| OUT-C28 | Actor establishment failure | No context payload |
| OUT-C29 | Closed case constructors and get-only API | No ordinary public construction of contradictory case or mutation; no generic deep-immutability claim |
| OUT-C30 | Six interface signatures | Typed payloads, cancellation, correct result families; no dependency on wire/HTTP/workflow assemblies |

## AUTH1-06 representative contract conformance (10 scenarios)

These are fixture-level composition tests, not actual identity-provider or session tests.

| ID | Scenario | Expected |
|---|---|---|
| OUT-F01 | Local-only kit implements local sign-in | No forced federated or renewal methods |
| OUT-F02 | Local initial and continuation request cases | Challenge cannot establish actor; verified assertion maps via typed resolver |
| OUT-F03 | OIDC-shaped kit begin/complete | Begin cannot produce actor; callback uses same invocation |
| OUT-F04 | Local and OIDC assertion types | Distinct typed mappings produce common evidence/context shape |
| OUT-F05 | Declared capability lacks matching closed interface | Fixture composition rejects |
| OUT-F06 | Different closed request/response profile | Fixture composition rejects mismatched binding |
| OUT-F07 | Mismatched invocation, route or stage | Consumer refuses to finalize |
| OUT-F08 | Failed/unsupported/unavailable result | Consumer establishes no actor, no fallback |
| OUT-F09 | Prepared renewal or acknowledged sign-out | Cannot be interpreted as identity establishment |
| OUT-F10 | Mock fabricated assertion/context | Fixture demonstrates ingress checks; no claim of production trust enforcement |

## Deferred runtime/integration acceptance (26 scenarios)

| ID | Scenario | Expected |
|---|---|---|
| OUT-R01 | Missing bearer token vs invalid bearer on approved endpoint | Distinct handling, no weaker fallback after invalid credential |
| OUT-R02 | Unknown account vs wrong password | Non-enumerating outward result and appropriate rate limiting |
| OUT-R03 | Local MFA not finished | No session or actor yet |
| OUT-R04 | Federated handoff with unapproved redirect | Reject before redirect |
| OUT-R05 | Callback state/nonce/PKCE or issuer mismatch | Reject; no assertion/session |
| OUT-R06 | Replay or wrong continuation stage | Reject; no duplicated effect |
| OUT-R07 | Unapproved provider or capability implementation | No invocation |
| OUT-R08 | Route/provider/policy generation changes in flight | Reject stale completion |
| OUT-R09 | Valid assertion, missing/ambiguous identity link | No internal actor; controlled remediation only |
| OUT-R10 | Principal disabled before session creation | No commitment; no stale resurrection |
| OUT-R11 | Session creation fails after verification | No established session context; reconcile uncertain commitment |
| OUT-R12 | Provider token material received then identity rejected | No published grant; secure cleanup/reconciliation |
| OUT-R13 | No original auth time or method evidence | No fabricated time or MFA |
| OUT-R14 | Grant rotation succeeds remotely then response lost | OutcomeUncertain; no blind reuse |
| OUT-R15 | Valid renewal preparation with wrong grant/attempt/revision | Reject consumption |
| OUT-R16 | Crash before local replacement commitment | Recovery or reauthentication; no exactly-once claim |
| OUT-R17 | Revocation races with renewal result | No resurrection |
| OUT-R18 | Successful grant renewal | Original authentication age unchanged |
| OUT-R19 | Provider sign-out unavailable | Local session invalidation independent |
| OUT-R20 | Provider acknowledges logout | No assumption all access tokens/sessions revoked |
| OUT-R21 | Step-up resolves different actor or fails required assurance | No upgrade or protected effect |
| OUT-R22 | Successful step-up | Reevaluate authorization; no automatic permit |
| OUT-R23 | Deadline/cancellation after dispatch | No false no-effect claim; reconcile if stateful |
| OUT-R24 | Forged remote result/actor/tenant or unknown wire case | Reject trust; fail safely |
| OUT-R25 | Persian/English safe message mapping, diagnostics and traces | Equivalent decisions; no secret/identity disclosure |
| OUT-R26 | Valid actor requests another employee's payslip or stale workflow resumes | Independent resource authorization and enforcement; no disclosure |

Runtime tests are assigned to phases 02–08 and the later authorization milestones according to boundary ownership. None is satisfied merely by a result constructor or a mock adapter.
