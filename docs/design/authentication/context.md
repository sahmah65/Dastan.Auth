# AUTH1-04 — Authentication context

Status: Proposed — design review | 2026-12-10

Related: [authentication subsystem](../authentication.md), [routing](routing.md), [transport independence](../transport-independent-services.md), [ADR-0023](../../adr/ADR-0023-authentication-evidence-and-trusted-context.md), [code view](../../architecture/c4/04-code/authentication/context-contracts.md), [dynamic view](../../architecture/c4/dynamic/authenticated-context-establishment.md), [validation scenarios](../../security/authentication-context-validation.md).

## 1. Scope and responsibility boundaries

AUTH1-04 establishes canonical metadata for an invocation, an internal actor and normalized authentication evidence. It does not verify credentials, resolve accounts, create a session, evaluate authorization, or implement trust establishment. Finalize typed adapter assertion/outcome contracts and executable ports in AUTH1-05; test representative composition in AUTH1-06. No new projects or packages.

| Concept | Owner | Meaning |
|---|---|---|
| Authentication invocation context | AUTH-03 Router / AUTH-01 Facade | Correlation, start instant and structurally compatible pinned binding; not proof of identity |
| Protocol validation result | AUTH-04 Adapter | Verified protocol-specific subject and evidence; not yet internal identity or authorization |
| Principal resolution | AUTH-05 Identity Resolver | Resolve verified local key or external binding to an eligible internal principal in the expected domain |
| Normalized authentication evidence | AUTH-08 Assurance Mapper with AUTH-05 | Positive verified facts tied to the resolved actor and historical invocation; no invented assurance |
| Authenticated actor context | AUTH-09 Trusted Context Factory | Request/use-case scoped projection established after authoritative checks; not a reusable credential |
| Authorization evaluation context | Context Composer | Actor plus tenant/membership, operation, resource, authority and other trusted facts; separate subsystem |

No generic bag of claims or HTTP context in the canonical contracts. Identity owns stable principal identifiers. Authentication does not own Person correlation, employment, tenant membership, roles or delegated authority. A caller or workflow cannot establish identity by constructing a correctly shaped context. An invocation context does not contain a principal, session, password, token or user-supplied trust assertion.

## 2. Identity

`Principal` is a persistent security identity within exactly one Identity Domain. `UserAccount` is a human-operated account; `Workload` is a non-human actor. These are initial principal kinds, not roles. Kind is assigned by the authoritative identity subsystem; it is not inferred from a username, token shape, grant type alone or caller choice. Reject unknown kinds. `PrincipalReference` is the value pair of IdentityDomainId and PrincipalId; both must match. No reuse or reassignment of IDs. `Person` represents a human and may be linked to multiple accounts via governed correlation. No automatic authority sharing. PersonId and correlation contracts are deferred to identity/organization design. Workloads have no Person. Human-level separation of duties requires separately verified person evidence.

For OIDC, resolution uses the exact validated issuer and case-sensitive subject within the expected identity domain, with governed bindings and pairwise-subject semantics. Do not match email, username, display name or phone number; do not normalize issuer or subject using the semantic-ID grammar. No silent linking, cross-domain substitution or provisioning on ambiguous/unapproved binding. For local authentication, a verified internal account key is resolved through the owning account store; no artificial external issuer. Other mechanisms define validated subject keys according to their own protocol namespaces. Workload identity resolution must validate the applicable machine credential/profile and approved identity binding. AUTH1-05 will define typed adapter results, not a universal string key or a generic raw claims bag. OIDC ID tokens are not API access credentials. API bearer authentication independently validates the accepted access-token profile; not every bearer represents a human.

## 3. Evidence versus requirements

Record a positive, bounded immutable set of canonical AuthenticationMethodId values mapped from validated, issuer/profile-specific evidence or verified local mechanisms. These identifiers use the existing semantic identifier grammar, not raw AMR/ACR values. An empty set means no positive method evidence is established; it does not mean no authentication happened. A nonempty set may still be incomplete. Unknown raw methods must not become known assurance by default. Do not count methods to infer independent factors, MFA or phishing resistance. Assurance policy requirements and their versioned mapping are separate from evidence; detailed assurance classes, mapping revision/revalidation, factor independence and per-method times are deferred to phase 06 (assurance). Never combine unrelated attempts or principals to meet a requirement. AUTH1-05 adapter outcomes must distinguish successful identity-establishing evidence from renewal/sign-out/other operation results. No evidence may be minted by those operations solely because they succeeded.

Example: a signed token with `amr` or `acr` does not establish the intended assurance without configured issuer/profile interpretation. Absent `auth_time` is unknown, not `iat`, receipt time, session creation or now. An authenticated actor with missing method/time evidence can satisfy a basic authenticated requirement if its credential/context is independently valid, but cannot satisfy a requirement for positive evidence that is absent. Missing or unsupported mandatory assurance is rejected or remediated by an explicit step-up followed by fresh evaluation.

## 4. Temporal model

| Instant | Meaning |
|---|---|
| Invocation.StartedAtUtc | Trusted host start of logical authentication operation; callback resumes same attempt |
| Evidence.AuthenticatedAtUtc | Original authentication event when established, nullable |
| Evidence.ObservedAtUtc | Trusted time when source evidence was validated/observed by this host (not token issue time) |
| Context.ValidatedAtUtc | Last applicable authoritative validation of actor and its current credential/session |

Canonical instants are non-default DateTimeOffset with Offset == TimeSpan.Zero. No DateTime.Now, localized dates, wall-clock reads in constructors or silent clamping. Known authentication time <= observation time; invocation start <= observation <= context validation. Authentication may precede invocation due to SSO. Reject structurally contradictory instants; clock source, maximum skew, age/expiry and future checks belong to the runtime using injected TimeProvider and explicit policies. If tolerated protocol skew prevents a reliable authentication instant, reject when required or preserve unknown rather than inventing a time. UTC offset alone proves neither correctness nor freshness. Security elapsed durations are independent of UI calendar and business calendar. Revalidation and token rotation do not reset original auth time or strengthen methods. A new context may reuse evidence but updates validation time only after actual required checks. A stored snapshot does not stay trusted indefinitely.

## 5. Context origin and lifecycle

An authenticated context is either DirectCredential (verified credential used for an explicitly approved use case, no application session ID) or ApplicationSession (validated application session, session ID required). This is the current acceptance mechanism, distinct from historical authentication source. Browser sign-in normally creates an independent application session only after identity and current routing checks. The session manager validates protection, principal association, expiry, revocation and applicable security revisions under the deployment profile. A bare session GUID is not a cookie/token or authorization. A resource API validates a presented access credential per request; no synthetic session and no renewal of the caller credential by the resource server. Workloads are independent actors; no implicit human initiator, human browser session or inherited delegation. Profile-specific permitted session usage is enforced by the runtime, not by assuming a universal lifecycle rule from PrincipalKind.

Evidence retains the historical origin invocation/binding, principal and observed facts. Do not re-run the original login route for each cookie request. For pending authentication, route/provider/policy generation must be current before invocation and before commitment. For established sessions, apply explicit session revocation and dependency policies; historical route metadata alone neither invalidates nor keeps a session valid. Provider grant IDs, principal/session lifecycle revisions, expiry, session renewal and refresh concurrency belong to later units. No implicit session resurrection or authority transfer. No final context decision cache is introduced.

## 6. Proposed public contracts

Use the existing assemblies; Identity.Contracts never references Authentication.Contracts. Sealed non-positional records for IDs and references, enums with undefined zero, sealed immutable classes for snapshots. Metadata constructors enforce shape only. Keep current AUTH1-03 API unchanged. Strong typed IDs use existing patterns, no generic base abstraction. Proposed method set limit 32 entries (bounded iteration; no silent duplicate removal); reuse FrozenSet after defensive snapshot, without exposing mutable source. Method IDs reuse SemanticIdentifierValidation. No speculative built-in method catalog until canonical mapping semantics are defined; future named identifiers live in Constants.

| Project / namespace suffix | Type | Shape |
|---|---|---|
| Identity.Contracts | PrincipalId | Guid Value, non-empty |
| Identity.Contracts | PrincipalReference | IdentityDomainId + PrincipalId; value equality |
| Identity.Contracts | PrincipalKind | UserAccount = 1, Workload = 2; 0/undefined invalid at consuming boundary |
| Authentication.Contracts.Contexts | AuthenticationInvocationId | Guid Value, non-empty; correlation only |
| Authentication.Contracts.Contexts | AuthenticationInvocationContext | InvocationId, Binding, StartedAtUtc |
| Authentication.Contracts.Evidence | AuthenticationMethodId | string Value; existing 1–128 ASCII grammar |
| Authentication.Contracts.Evidence | AuthenticationEvidence | OriginInvocation, Principal, PrincipalKind, ObservedAtUtc, nullable AuthenticatedAtUtc, IReadOnlySet VerifiedMethods |
| Authentication.Contracts.Sessions | ApplicationSessionId | Guid Value, non-empty; reference only |
| Authentication.Contracts.Contexts | AuthenticationContextOrigin | DirectCredential = 1, ApplicationSession = 2; 0/undefined invalid |
| Authentication.Contracts.Contexts | AuthenticatedActorContext | Evidence, Origin, nullable SessionId, ValidatedAtUtc; Principal and PrincipalKind derived from Evidence |

`AuthenticationEvidence` verifies principal domain equals OriginInvocation.Binding.IdentityDomainId; validates kind and temporal ordering; rejects null collection/elements, duplicates, >32 entries, permits empty. It cannot verify subject correlation, proof of credential or eligibility of the source capability. `AuthenticatedActorContext` derives principal and kind from evidence instead of accepting a second independent identity; validates origin/session consistency and validation timestamp >= evidence observation. No separate user/person/tenant IDs or boolean IsAuthenticated/IsMfa/IsTrusted. No bearer token, raw claims, mutable collections, credentials, cookies, secrets, unvalidated issuer text, serialization attributes, HTTP/gRPC types, or arbitrary extensions bag. Snapshot reference equality is not security identity equality. No public setter, init, or with-based mutation of snapshots. Construction can be public for structural data and tests; protected operations must never accept arbitrary caller-constructed values as trusted. No public trust marker or boolean elevation.

## 7. Runtime trust boundary and transport independence

AUTH-09 establishes a context from validated protocol/credential or session evidence, authoritative identity, applicable route and lifecycle checks and trusted time. Only application-owned orchestration and protected ingress may establish the context consumed by security use cases. Restrict DI/service exposure, do not accept a caller-provided context as authorization, and test invocation paths for bypass. A trusted in-process context still has a bounded lifetime and explicit current-state requirements. No hostile plugin isolation is implied by .NET access modifiers; untrusted plugins need a real isolation boundary.

Remote ingress authenticates/authorizes the calling workload and separately validates represented human actor/delegation evidence, audience, expiry, replay defense and scope as appropriate; constructs its own context using authoritative checks. A serialized context, HTTP header, trace ID or gRPC metadata is not proof. No generic remote context forwarding protocol in this unit. Explicit actor vs initiator attribution is required for on-behalf-of processes; do not relabel the workload as a human. Colloquy checkpoints may retain non-secret references and approved audit evidence, never reusable trusted context; on resume re-establish current authority before effects. Never store passwords, access/refresh tokens or raw protocol claims in context or logs. Sanitize diagnostics, limit access to correlation IDs and identifiers, redact sensitive evidence; auditing uses stable codes independent of localization.

## 8. Deferred design

Typed protocol assertion and operation-specific outcomes/ports (AUTH1-05); executable factory, trusted registration and representative conformance (AUTH1-06 or relevant runtime milestones); subject binding persistence and Person correlation; route policy generation and authoritative revision checking; session/grant state and revocation windows; versioned assurance mapping and step-up; remote actor evidence protocol; clock skew, replay windows, privacy/retention and deployment benchmarks. None is implemented by these metadata contracts. Do not use context snapshots as authorization grants.

## References

- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html), subject identifiers, ID token validation and auth_time/acr/amr.
- [RFC 8176](https://www.rfc-editor.org/rfc/rfc8176.html), authentication method references.
- [RFC 9068](https://www.rfc-editor.org/rfc/rfc9068.html), JWT access-token profile and authentication information across token exchanges.
