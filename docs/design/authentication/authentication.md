# AUTH — Authentication subsystem specification (proposed)

## Purpose and boundary

Establish a validated internal actor and trustworthy authentication evidence. Authentication does not decide tenant membership, business authority, or resource access. Reuse ASP.NET Core Identity for local account credential workflows and named authentication handlers for cookie/OIDC/bearer integration; do not implement OIDC or token cryptography ourselves. Exact version and integration signatures remain open.

## Capability profiles

| Profile | Required capabilities | Infrastructure implications |
|---|---|---|
| Standalone local | Local sign-in, protected credentials, session revocation, recovery | Local persistent store and protected keys; no broker |
| Federated web | OIDC challenge/callback, identity linking, app session, optional downstream token renewal | Trusted provider and protected server token storage when used |
| API bearer | Per-request access token validation, identity mapping, accepted issuer/audience | May be sessionless; no automatic refresh by resource server |
| Multi-node | Same security semantics, shared session/grant state, cross-node renewal coordination and key protection | Shared store; events/cache as required by guarantees |
| Workload | Non-human identity, validated machine credential, least privilege | Separate identity lifecycle; no human session assumed |

First vertical slice: local and one OIDC provider (Keycloak reference), browser cookie session, resource API bearer validation only if needed by the reference topology. Workload, direct Kerberos and additional provider-specific features remain design extension points.

## Components

| ID | Component | Owns / output | Must not own |
|---|---|---|---|
| AUTH-01 | Authentication facade | Flow coordination; typed result | Protocol crypto, policy evaluation |
| AUTH-02 | Provider instance registry | Approved issuer, scheme, client, credential references, capabilities, domain and config revision | Self-asserted provider trust |
| AUTH-03 | Provider router | Approved route and transaction binding | Arbitrary user-provided issuer or fallback |
| AUTH-04 | Protocol capability adapters | Sign-in, validation, renewal, sign-out or step-up where supported | Internal account provisioning policy |
| AUTH-05 | Identity resolver | Validated external key to internal principal | Email-based matching or implicit tenant membership |
| AUTH-06 | Session manager | Local session creation, revalidation, expiry, revocation | Provider token issuance |
| AUTH-07 | Credential renewal coordinator | Issuer-specific renewal and concurrency outcomes | Resource-server refresh of caller tokens |
| AUTH-08 | Assurance mapper | Trusted normalized evidence, auth time, method and assurance | Granting access or inventing assurance |
| AUTH-09 | Trusted context factory | Runtime actor, evidence, session/grant references when applicable | Resource facts and business authority |
| AUTH-10 | Security administration | Provider activation, local account governance, recovery | Bypassing mandatory controls |

Dependencies on identity management, protected stores, clock and security revisions are explicit. The host owns composition. Provider capabilities are per configured instance, and required capabilities must be validated before activation. Route configuration is pinned during a sign-in transaction; revoked or disabled routes cannot complete it.

## Runtime flows and credential separation

- Local browser: rate-limited credential verification, configured MFA/recovery, enabled principal resolution, session establishment; generic failure messages and anti-CSRF protections. Local credentials remain managed by framework security services.
- Federated browser: approved route, OIDC authorization code with PKCE, state/nonce and callback validation, exact trusted issuer/subject, controlled linking, independent app session. Never use an ID token as API access token. Use a protected session cookie; keep refresh tokens server-side if downstream access is required.
- API: accept only configured access-token schemes, validate issuer, audience, signature, expiry and token type/profile as appropriate. An unvalidated token hint may select a candidate validator but grants no trust. Validate scheme-specific requirements; never silently fall back from invalid bearer to cookies. A resource server does not refresh caller tokens.
- Workload: independent principal and credentials; original human initiator is attribution, not inherited authority.
- Local exceptional and break-glass routes are explicit and separately governed; external outage is not a fallback trigger.

## Independent lifecycles

Session: `Active -> Expired | Revoked`; renewal is a bounded transition of an active session, never a resurrection. Maintain idle/absolute limits and security revision checks. No session required for stateless bearer validation.

Credential grant: `Active -> Renewing -> Active | ReauthenticationRequired | OutcomeUncertain | Revoked | Expired`. Serialize refresh per grant, use versioned/atomic local writes and cross-node coordination where applicable. A remote successful rotation followed by a local crash is not solved by local CAS; uncertain outcome requires provider-supported safe recovery or reauthentication. Reject stale write-back and late completions after revocation.

Authentication evidence is distinct from renewal. Preserve authentication time; do not treat a refreshed token as new MFA. Map issuer-specific assurance and reject unknown evidence for required assurance. Step-up is remediation followed by a fresh authorization evaluation.

Identity and membership status have independent lifecycles. Disabling one membership does not necessarily end unrelated sessions; principal suspension is enforced according to declared revocation guarantees. Logout ends the local session even if provider logout fails; distinguish local logout, provider logout and token revocation. Self-contained bearer tokens may remain usable until expiry unless additional revalidation or sender/issuer mechanisms provide stronger guarantees.

## Failure semantics

| Condition | Internal result | Enforcement |
|---|---|---|
| No credentials | Unauthenticated | Challenge when appropriate |
| Invalid/expired credential | Invalid or expired | Reject; no downgrade |
| Unknown or ambiguous external link | Identity resolution failure | Reject or controlled onboarding |
| Disabled principal | Principal disabled | Reject |
| Provider unavailable | Dependency unavailable | No new federated sign-in; existing sessions only under explicit rules |
| Insufficient assurance | Step-up required (when supported) | No operation until reevaluation succeeds |
| Revoked session/grant | Revoked | Reject relevant use |
| Refresh result uncertain | Outcome uncertain | Safe recovery or reauthentication |

Client-facing errors are non-enumerating and sanitized. API HTTP mapping is chosen by integration: challenge/401 for authentication failure, 403 for denied authorized context, appropriate operational failure for unavailable services without leaking details.

## UX and performance

Guided setup should offer local or federated templates, safe defaults, configuration verification and diagnostics. Ordinary users should see only allowed sign-in paths, clear reauthentication guidance and no token details. Administrators can inspect provider health, active sessions and revocation. No network token renewal or full user reload on every request by default; bound freshness by risk. Blazor circuits are long-lived: revalidate and enforce sensitive operations at the backend rather than trusting stale UI state.

## Open design decisions

Exact local credential/MFA/recovery standards, provisioning and account-linking workflows, scheme isolation and BFF/API topology, session/refresh time budgets, provider capabilities and key management, revision propagation targets, workload identity and external logout are pending. Threat model and tests: [AUTH validation](../security/authentication-validation.md).

## References

- [OAuth security BCP RFC 9700](https://www.rfc-editor.org/rfc/rfc9700.html)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
- [ASP.NET Core authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [ASP.NET Core OIDC web authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-oidc-web-authentication)
