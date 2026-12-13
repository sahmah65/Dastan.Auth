# AUTH1-03 — Routing acceptance scenarios

Status: Proposed | [Specification](../design/authentication/routing.md)

Contract tests are to run without infrastructure. Runtime tests are deferred until corresponding implementations exist. Tests must preserve warnings-as-errors; literal expected public identifiers/parameter names use named expectations when needed for CA1507 without coupling to test parameter names.

## Contract scenarios

| ID | Scenario | Expected |
|---|---|---|
| RT-C01 | Valid entry point semantic key | Accepted |
| RT-C02 | Invalid ASCII grammar, null, overlength, whitespace | Rejected |
| RT-C03 | Persian/English/Turkish culture | Same identity semantics |
| RT-C04 | Empty route GUID | Rejected |
| RT-C05 | Nonpositive route revision | Rejected |
| RT-C06 | Same route/revision vs changed revision | Value equality vs inequality |
| RT-C07 | Null route reference member | Rejected |
| RT-C08 | Null descriptor member | Rejected |
| RT-C09 | Disabled descriptor | Representable, not executable |
| RT-C10 | Compatible route/provider/kit/configuration | Binding preserves all references |
| RT-C11 | Null binding argument | Rejected |
| RT-C12 | Disabled route | Binding rejected |
| RT-C13 | Draft, disabled or retired provider | Binding rejected |
| RT-C14 | Provider instance mismatch | Rejected |
| RT-C15 | Identity domain mismatch | Rejected |
| RT-C16 | Capability set from other provider | Rejected |
| RT-C17 | Capability set from other revision | Rejected |
| RT-C18 | Kit ID mismatch | Rejected |
| RT-C19 | Provider/kit type mismatch | Rejected |
| RT-C20 | Required capability supported but not configured | Rejected |
| RT-C21 | Required capability not supported | Rejected |
| RT-C22 | Set contains capability outside supplied kit support | Rejected |
| RT-C23 | Get-only metadata, no mutable configuration/secret exposure | Verified |
| RT-C24 | Different route revisions with same provider revision | Distinct pinned references |

## Deferred runtime and integration scenarios

| ID | Scenario | Expected |
|---|---|---|
| RT-R01 | Standalone bootstrap | Explicit default local route, no extra infrastructure |
| RT-R02 | Unknown entry point | Fail closed |
| RT-R03 | Hint selects another entry point's route | Reject, no fallback |
| RT-R04 | Forged tenant/domain/header hint | Cannot widen eligibility or establish membership |
| RT-R05 | No hint and approved default | Select default if eligible |
| RT-R06 | No default, multiple public permitted choices | Selection required if policy permits |
| RT-R07 | Explicit unknown/disallowed hint despite valid default | Reject |
| RT-R08 | Ambiguous/default conflict or torn snapshot | Reject configuration/selection |
| RT-R09 | Provider unavailable | No automatic alternative |
| RT-R10 | Emergency route discovery/selection by ordinary entry point | Not exposed or permitted |
| RT-R11 | Unknown kit/port or prerequisites missing | Activation/eligibility blocked |
| RT-R12 | User submits fabricated binding or descriptors | Cannot establish trust |
| RT-R13 | Route changed/disabled after selection | Reject stale invocation/commit |
| RT-R14 | Provider changed/disabled during external call | Late completion cannot establish session/grant |
| RT-R15 | Entry point policy changes without route change | Current policy/generation revalidated |
| RT-R16 | Callback uses another provider/client/scheme/issuer | Reject; no fresh selection |
| RT-R17 | Callback expired/replayed/invalid state or nonce | Reject |
| RT-R18 | Unapproved redirect or discovery endpoint | Reject through protocol/adapter validation |
| RT-R19 | Forged bearer issuer hint | At most candidate selection, independent token validation fails |
| RT-R20 | Invalid bearer with valid cookie present | No fallback on bearer-only protected endpoint |
| RT-R21 | Valid token wrong audience/type/issuer | Reject |
| RT-R22 | Local logout during provider outage/disablement | Local invalidation independent |
| RT-R23 | Concurrent revocation and security state commit | Correct revision-guarded transition |
| RT-R24 | Persian and English selection labels | Same routing outcomes; safe localized diagnostics |
| RT-R25 | Provider route admitted but principal has no tenant membership | No implicit tenant authorization |
| RT-R26 | Grant renewal or step-up attempts route substitution | Reject under specialized coordinator rules |

Runtime checks require trusted configuration, protocol handlers, current registry state and appropriate consistency guarantees. These are requirements, not passing test claims.
