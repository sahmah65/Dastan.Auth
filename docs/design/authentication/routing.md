# AUTH1-03 — Authentication routing

Status: Proposed — design review | 2026-12-08

Related: [providers](providers.md), [capabilities](capabilities.md), [configuration validation](configuration-validation.md), [ADR-0021](../../adr/ADR-0021-trusted-authentication-routing.md), [code-level diagram](../../architecture/c4/04-code/authentication/routing-contracts.md), [dynamic diagram](../../architecture/c4/dynamic/authentication-route-selection.md), [acceptance scenarios](../../security/authentication-routing-validation.md).

## Scope

Select a configured provider and capability for an approved authentication entry point; bind the selection to exact revisions. Preserve standalone local authentication with an automatically provisioned explicit default. This unit designs immutable metadata and structural binding, not an executable router, protocol handlers, identity resolution, authentication success, or authorization. Router and protocol ports are finalized with outcomes and context in AUTH1-04/05. No new projects, packages, Colloquy, database or broker required.

## Vocabulary and ownership

| Concept | Meaning |
|---|---|
| Authentication entry point | Host-registered logical authentication use case, e.g. `personnel.employee-sign-in`; not a URL, scheme or caller-controlled selector. Unique in the installation namespace (application-qualified where needed). |
| Route | One approved entry point, expected identity domain, provider instance and required capability; stable identity with its own revision. |
| Entry point selection policy | Trusted allowlist of routes for the entry point, permitted selection mode, explicit default if applicable and operation constraints. Separate from business authorization policy. |
| Hint | Untrusted user preference, e-mail domain, requested tenant, token issuer hint or similar selector. Never proof of identity, domain, membership or authority. |
| Invocation binding | Immutable structural projection pinning the chosen route and exact provider revision, kit, domain and capability. Not a trust token or permission. |
| Pending authentication transaction | Server-controlled protocol correlation and binding, expiry, single-use state and original entry point policy context; deferred to the interactive adapter/session design. |

Route and provider revisions evolve independently. Route targets a stable provider instance ID, not a particular provider revision; an invocation pins both. A route is scoped to one registered entry point and one domain, instance and capability. Multiple routes may target the same instance. Entry point scope must be determined from validated host configuration/endpoint metadata, not arbitrary forwarded headers, route parameters or query values. An optional tenant hint may narrow the allowed routes only under trusted policy; no tenant membership is established. Domain admission is governed separately. Do not use host names or email suffixes as identity proof.

## Selection and enforcement

1. Establish trusted entry point and required operation from host configuration. Load the current authoritative route policy and compatible provider/kit/capability snapshot. Missing, unknown, inconsistent or stale data cannot permit selection.
2. Restrict candidates to approved routes for this entry point, operation and applicable scope. Do not expose private/emergency routes through generic discovery.
3. An explicit hint can select only an allowed route. Reject an invalid or disallowed explicit selection; never silently substitute a default. With no hint, use the explicitly configured default or return selection-required if permitted by the entry point policy. Do not select by insertion order, availability or guessed identity. No eligible route means failure. No automatic failover, even to another OIDC provider. Separate emergency access is explicitly governed and audited.
4. Verify enabled route and provider, matching domain, exact provider reference on capability set, kit ID/type compatibility, supported and configured required capability, and the authoritative registration/implementation and prerequisites. Check health separately; an outage does not make an alternate route eligible. Construct the structural binding only from trusted snapshots at runtime.
5. Before invocation and before security-state commitment, verify current policy, route and provider revisions, enabled status, capability and kit compatibility. Compare-and-set/transactional checks at the owning state boundary as required; an earlier check alone is insufficient. An external invocation may finish after disablement; its result must not create or reactivate a session or grant under an invalid binding. Do not promise atomicity with external services. Actual revocation windows/consistency and deployment compatibility are specified in later milestones.

Explicit default local route is installed through approved setup. An installation with one provider does not need a routing UI. Additional routes are introduced only for real requirements. Administrative validation checks registered entry points, duplicate routes/defaults, default inclusion in allowlist, target domain/provider/kit/capability compatibility, capability prerequisites and safe configuration before activation. Draft settings cannot be executable. Route/entry point policy changes are versioned and activated atomically within their owning configuration boundary. A policy-generation check is required at runtime; its exact type and storage are deferred. Use a coherent snapshot or reject torn reads. An enabled descriptor is not evidence of registry approval.

## Separate execution paths

- Interactive initiation: route selection precedes credential/challenge invocation. Return only safe public choices or generic failure; avoid identity enumeration. For local credentials use approved local flow; never retry a password against other providers. For OIDC use approved handler, authorization code + PKCE, state, nonce and issuer/mix-up protections as applicable. Return URLs must be validated and not act as routing inputs.
- Federated callback: no fresh provider selection. Recover server-owned or authenticated protected transaction binding; check expected route, provider, scheme/issuer/client/callback, original entry point policy generation, deadline and single-use correlation. Reject mismatch, replay, stale revision or disabled route/provider. Do not exchange a code at an attacker-supplied endpoint. Protocol-specific checks belong to framework adapter. Use RFC 9700 section 4.4 and OIDC Core; provider revision checks supplement, never replace protocol validation.
- API access credential: use endpoint-approved inbound trust profiles. Unvalidated issuer/token properties may only choose a candidate from an allowlist; the selected handler must independently validate signature, issuer, audience, lifetime, credential type and applicable constraints. No login redirect or local/cookie fallback after invalid bearer. Ambiguity fails closed unless explicitly designed deterministic dispatch is available. ID token is not an API credential. No caller token refresh by a resource server.
- Renewal, step-up, provider sign-out: later coordinators bind operations to their existing grant/session/identity and approved configuration, not arbitrary login hints. Step-up must not silently switch principals. Local session invalidation does not depend on a route or external provider sign-out. Any external cleanup after disabling requires a separately governed operation; disabling blocks new authentication.

## Proposed contract shapes

Namespace `Dastan.Auth.Authentication.Contracts.Routing` (no new assembly). Sealed non-positional records for value objects, sealed immutable classes for descriptors. Reuse AUTH1-R01 internal semantic grammar. Strong identifiers are not interchangeable. No serialization/trust claims in public constructors.

| Type | Shape |
|---|---|
| `AuthenticationEntryPointId` | string Value; existing 1–128 lowercase ASCII segmented grammar |
| `AuthenticationRouteId` | Guid Value; non-empty |
| `AuthenticationRouteRevision` | long Value; positive, independent of provider revision |
| `AuthenticationRouteReference` | RouteId + Revision; value equality |
| `AuthenticationRouteDescriptor` | Reference, EntryPointId, IdentityDomainId, ProviderInstanceId, CapabilityId, IsEnabled (explicit constructor argument); metadata, reference equality |
| `AuthenticationInvocationBinding` | RouteReference, EntryPointId, IdentityDomainId, ProviderReference, KitId, CapabilityId; immutable metadata, reference equality |

Binding constructor takes route descriptor, provider descriptor, kit descriptor and capability set. Reject null inputs, disabled route/provider, wrong provider instance/domain/type, stale/mismatched capability-set reference, wrong kit, required capability not configured/supported, and capability set not subset of supplied kit support. Retain only immutable identity/reference values, no credentials or protocol configuration. Do not compare reference-equality descriptors to establish security identity. The constructor cannot verify registration, coherent provenance or current state. Runtime uses the trusted entry point independently, checks the route belongs to it, and rechecks all authoritative state; client-created bindings never authorize execution. Use explicit revision comparisons; no equality on display labels. Route revision advances on any security-relevant route change, including enable/disable; monotonic updates and non-reuse enforced later by authoritative persistence. New entry point policy generation is checked separately; do not confuse it with route/provider revisions.

No public routing result enum or executable port yet: AUTH1-05 defines typed outcomes (selected, selection required, no permitted route, invalid selection, unavailable, inconsistent/stale configuration, etc.) with safe external mapping. Configuration diagnostics remain stable codes with Persian and English resources later; technical IDs are not translated. No general-purpose rule/workflow engine for route selection initially. Do not introduce route flags, generic priority scoring or an arbitrary expression language.

## References (external standards and framework guidance)

- [RFC 9700 — OAuth 2.0 Security BCP, section 4.4](https://www.rfc-editor.org/rfc/rfc9700.html#section-4.4)
- [ASP.NET Core policy schemes (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/policyschemes?view=aspnetcore-10.0)
- [JWT bearer authentication (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0)

Framework schemes implement transport/protocol selection; Dastan routing governs approved selection and binding, not replacement cryptography. Full protocol conformance is outside this contract milestone.
