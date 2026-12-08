# AUTH1-02 — Capability validation plan

Status: Proposed; no test execution in this unit yet | 2026-12-06

Related: [capability design](../design/authentication/capabilities.md). Use existing Authentication.Contracts.UnitTests and CPM. No Docker or external packages for contract tests.

## Contract tests (AUTH1-02)

| ID | Scenario | Expected |
|---|---|---|
| CAP-T01 | Valid capability and kit keys, including qualified extension keys | Accepted with distinct strong types |
| CAP-T02 | Null, empty, whitespace, uppercase, malformed segments, non-ASCII, length boundary | Invalid inputs rejected; 128 valid characters accepted |
| CAP-T03 | fa-IR, en-US, tr-TR identifier equality/validation | Culture-independent |
| CAP-T04 | Equal and unequal identifiers | Value equality and consistent hash for equal values |
| CAP-T05 | Null required descriptor or set inputs | Rejected |
| CAP-T06 | Null elements and duplicate IDs, including independently created equal IDs | Rejected |
| CAP-T07 | 128 and 129 distinct entries | Boundary accepted; excess rejected |
| CAP-T08 | Empty supported set or draft configured set | Representable |
| CAP-T09 | Enabled provider with empty configured set | Rejected by structural baseline |
| CAP-T10 | Compatible provider/kit and proper subset | Accepted, exact provider reference and kit ID retained |
| CAP-T11 | Mismatched provider/kit type | Rejected |
| CAP-T12 | Configured capability absent from supported set | Rejected; not silently removed |
| CAP-T13 | Same kit, two differently configured provider instances | Independent sets and version bindings |
| CAP-T14 | Supported but not configured | Supports true, IsConfigured false |
| CAP-T15 | Unknown syntactically valid key in declared metadata | No implicit trust established; structural membership only |
| CAP-T16 | Source collection mutated after construction | Snapshot unaffected |
| CAP-T17 | Public collection exposure | Cannot mutate internal state through returned collection |
| CAP-T18 | Disabled/retired provider retains metadata | IsConfigured reports configuration only, not eligibility |
| CAP-T19 | Equal keys and unordered sets | Membership invariant; no order dependency |
| CAP-T20 | Null query ID | Rejected rather than silently treated as unsupported |

## Deferred runtime and integration tests

| ID | Scenario | Expected |
|---|---|---|
| CAP-R01 | Declared capability lacks registered typed port | Activation rejected |
| CAP-R02 | Unknown kit or capability registration | Activation rejected; no implicit trust |
| CAP-R03 | Unsupported or unconfigured operation invoked | Rejected; no weaker fallback |
| CAP-R04 | Two kits implement same provider type | Only explicitly selected approved kit invoked |
| CAP-R05 | Missing selected kit in deployment | Validation fails; no substitution |
| CAP-R06 | Local kit without federated dependencies | Works without external provider/cache/broker |
| CAP-R07 | Renewal enabled without valid prerequisites | Activation rejected |
| CAP-R08 | Credential renewal disabled but interactive SSO enabled | Sign-in may proceed if valid; renewal prohibited |
| CAP-R09 | Provider configuration revision changes during invocation | Stale completion rejected at appropriate boundary |
| CAP-R10 | Provider disabled after route resolution | No protected completion under old reference |
| CAP-R11 | Configured provider unavailable | Typed availability failure; no fallback |
| CAP-R12 | Unapproved client-provided kit or capability hint | Cannot influence trusted selection |
| CAP-R13 | Failed activation | Previously valid config retained or safe denial |
| CAP-R14 | Actual kit behavior incompatible across deployment nodes | Unsafe drift rejected |
| CAP-R15 | Provider sign-out unavailable | Local session invalidated independently |
| CAP-R16 | API bearer validation request | Does not renew caller's token |
| CAP-R17 | Ambiguous remote renewal outcome | Specialized uncertainty handling, no blind replay |
| CAP-R18 | Same inputs with Persian/English labels | Same eligibility and decision; safe localized feedback |
| CAP-R19 | Malicious declaration or unexpected port implementation | Trusted composition rejects invalid binding; runtime integration validated |
| CAP-R20 | Colloquy not installed | Core authentication operates independently |

Runtime scenarios belong to later units and phases that introduce the necessary boundaries. Test metadata constraints now, not a simulated proof of real provider security.
