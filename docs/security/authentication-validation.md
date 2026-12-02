# Authentication threat and acceptance scenarios (initial)

This is a review checklist, not a completed threat model or passing test report. Assets: credentials, signing and protection keys, session IDs, provider configuration, identity links, trusted evidence and security revisions. Trust boundaries: browser/API caller, app host, external provider, persistent stores, control plane and optional nodes. Test in supported deployment profiles before production.

| ID | Abuse or failure | Expected invariant |
|---|---|---|
| AT-01 | Caller chooses arbitrary issuer or redirect | Only approved routes; exact callback configuration |
| AT-02 | Cross-provider callback, state/nonce mismatch or code replay | Reject transaction; no identity confusion |
| AT-03 | Invalid signature, issuer, audience, expiration or wrong token kind | Reject; no handler downgrade |
| AT-04 | Same email from two issuers | No automatic linking |
| AT-05 | Local brute force or account enumeration | Rate limiting, configured lockout and generic errors |
| AT-06 | CSRF or session fixation | Anti-CSRF controls; rotate session on establishment/privilege change |
| AT-07 | Two nodes refresh same rotating grant | Single coordinated renewal; no stale overwrite |
| AT-08 | Remote refresh succeeds, local persistence fails | Uncertain result; safe recovery or reauthenticate |
| AT-09 | Revocation during refresh | Late result cannot reactivate revoked grant |
| AT-10 | Old authentication time or unrecognized assurance claim | Step-up or reject, not fabricated MFA |
| AT-11 | Tenant membership suspended | Affected protected tenant operations rejected within required guarantees |
| AT-12 | Provider unavailable | No silent local fallback; explicit existing session policy |
| AT-13 | Long-lived Blazor circuit after revocation | Backend enforcement and risk-appropriate revalidation |
| AT-14 | Token or secret in logs/browser storage | Redaction and protected storage; no refresh token exposure |
| AT-15 | Provider settings changed during sign-in | Pinned transaction and current revocation/config checks |
| AT-16 | Break-glass route exercised | Explicit limited authority, high-signal audit and review |
| AT-17 | Local sign-out with upstream outage | Local session invalid; upstream outcome reported separately |
| AT-18 | Basic install without Redis or RabbitMQ | Works with local capabilities and declared guarantees |
| AT-19 | Distributed partition or missing revision source | Critical operations fail safely when required freshness cannot be established |
| AT-20 | Malicious provider config edit | Scope, approval and audit; secrets protected |

Measure auth latency, session revalidation cost, grant renewal contention, revocation exposure windows and guided configuration task completion. Numeric targets remain open until workload and risk requirements are agreed.
