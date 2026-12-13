# AUTH1-05 — Authentication outcomes and executable capability ports

Status: Proposed — review before implementation | 2026-12-13

Related: [authentication subsystem](../authentication.md), [capabilities](capabilities.md), [routing](routing.md), [context](context.md), [configuration validation](configuration-validation.md), [transport independence](../transport-independent-services.md), [ADR-0025](../../adr/ADR-0025-typed-authentication-outcomes-and-ports.md), [validation matrix](../../security/authentication-outcome-validation.md).

## 1. Purpose and scope

AUTH1-04 is locally validated and committed, as reported by the developer. Expected cumulative baseline: 328 cases (239 previously confirmed + 89 supplied in AUTH1-04; exact runner count not reported for the latest run). AUTH1-05 specifies outcomes and typed capability-specific ports; AUTH1-06 will exercise representative consumer and adapter conformance. Neither unit performs real credential validation, issues tokens, implements a session/grant store, or authorizes resources. Retain all earlier contracts and project dependencies.

The adapter reports what it verified or what happened to its operation. The facade resolves identity and coordinates state commitment. The Trusted Context Factory establishes current context. The PDP decides access; the PEP enforces it. A provider result cannot directly issue a business Permit or manufacture an internal Principal. A valid context cannot by itself authorize a payslip (see [resource access enforcement](../../security/resource-access-enforcement.md)).

## 2. Stages and meaning of success

| Stage | Positive result | Does not establish |
|---|---|---|
| Interactive initiation | Interaction required; approved handoff prepared | Credential verification or identity |
| Credential verification | Typed provider assertion verified against approved profile | Eligible internal Principal, session, or authority |
| Principal resolution and evidence normalization | Internal identity resolved, verified facts mapped | Current session/credential acceptance without other checks |
| Facade completion | Actor context established after applicable current-state checks and required commitment | Tenant membership or resource permission |
| Grant renewal | Validated replacement credential response prepared for owned grant coordinator | Grant committed, fresh authentication, or actor authority |
| Provider sign-out | Provider acknowledgement according to supported profile | Global logout, all token revocations, or local session invalidation |

Use explicit result families rather than `bool Success`, `T?`, `IsAuthenticated` on every operation, generic workflow transitions, or exception-only expected security outcomes. No implicit success, no arbitrary mutable property bag, no authentication result that contains a PDP decision.

## 3. Failure vocabulary

`AuthenticationFailureKind` (enum; zero undefined):

| Kind | Meaning | Required consequence |
|---|---|---|
| NoCredential | No credential supplied to the approved operation | May initiate an explicitly approved challenge; not proof of identity |
| Rejected | Credential, protocol transaction, subject resolution or other required verification rejected | No actor establishment; safe outward response |
| NotEligible | Current lifecycle or security prerequisites prohibit the operation | Reject; do not broaden route or authority |
| Unsupported | No supported/configured implementation for this operation | Do not invoke; treat unexpected registration drift as configuration incident |
| Misconfigured | Required approved configuration/dependencies invalid or inconsistent | Block activation/invocation; do not downgrade |
| StaleBinding | Applicable route/provider/policy/grant/transaction version is no longer current | Reject completion; no silent rebind |
| Unavailable | Required dependency/verification unavailable, with no known ambiguous security mutation | No positive result; retry only under operation-specific rules |
| CancelledBeforeEffect | Cancellation with sufficient proof that no security-relevant effect occurred | No positive result; not evidence of rollback |
| OutcomeUncertain | A security-relevant effect may have occurred but cannot be established or safely reconciled from the response | Do not repeat blindly; reconcile or require reauthentication as appropriate |

Failure kind is not a permission, retry instruction, HTTP status, or user-facing reason. `AuthenticationDiagnosticCode` is a distinct semantic identifier with the existing 1–128 ASCII grammar; codes have authoritative owners and stable meanings. Proposed built-in codes in `Constants/AuthenticationDiagnosticCodes.cs`: `auth.credential.missing`, `auth.credential.rejected`, `auth.identity.rejected`, `auth.invocation.not-eligible`, `auth.capability.unsupported`, `auth.configuration.invalid`, `auth.binding.stale`, `auth.dependency.unavailable`, `auth.operation.cancelled-before-effect`, `auth.operation.outcome-uncertain`. Code/kind compatibility is validated for the built-in catalog; extension codes may be syntactically valid but require registration and safe mapping before runtime use. Avoid exposing account existence, claims, provider error bodies or secrets. No free-form message, raw Exception, retryable flag or arbitrary diagnostic parameters in the foundational failure object. Localization maps safe public messages separately from restricted operational diagnostics. Unknown codes use a generic safe outward message; an unknown wire kind is rejected.

NoCredential differs from Rejected. Neither authorizes automatic fallback after an invalid credential. Alternative routes may be offered only under explicitly approved entry-point rules as a separate interaction, never as a weaker substitute after failure. Authorization denial remains a PDP outcome, not a provider authentication failure.

## 4. Assertion boundary

`VerifiedProviderAssertion<TAssertion>` (sealed class, TAssertion : class): `AuthenticationInvocationContext Invocation`, `DateTimeOffset ObservedAtUtc`, `TAssertion Assertion`. Reject nulls, noncanonical time and observation before invocation start. Assertion is a typed, mechanism-specific set of verified facts, not raw credentials or normalized `AuthenticationEvidence`. It may include original authentication time when known and profile-specific method evidence, which the assurance mapper interprets later. Do not copy token issuance or observation time into unknown authentication time. The envelope records the invocation, not trust in arbitrary input. Constructors cannot prove validation happened.

Examples (illustrative, not final protocol DTOs): local verified account key in its approved account-store namespace; OIDC exact validated issuer and subject with relevant typed observations; a bearer profile verified subject key for the intended resource, which may represent a workload. Never invent issuer for local, match email/username or treat arbitrary `ClaimsPrincipal` as internal identity. OIDC issuer/subject values follow protocol semantics, not semantic-ID grammar. The registered typed resolver/mapper for the approved kit/profile consumes the assertion and establishes PrincipalReference/Kind and normalized evidence. No generic object cast, arbitrary claim bag, caller-supplied principal authority, or automatic account correlation. Generic type parameters are not a security guarantee: approved assertion/receipt/interaction types and their mapping require conformance review.

Secrets are permitted only in narrowly scoped adapter-owned inputs and protocol handling, not in common metadata or assertion outputs. Credential inputs are short-lived, not records with secret-printing generated ToString, not durable workflow state or generic wire objects. Host adapters retain framework HTTP/gRPC details and map them into specific inputs. Keep provider tokens in protected grant custody when needed; otherwise discard them. If a callback obtains credentials, stage them safely for the owning coordinator and clean up on rejected completion; never publish tokens simply because assertion verification succeeded. Phase 04/05 specifies exact custody, staging and crash recovery.

## 5. Proposed result contracts

All families use a closed set of sealed cases (e.g. nested sealed classes with a private base constructor, get-only validated properties). Do not use a public extensible base result, public init setters, default struct result, or a status enum paired with nullable success/failure payloads. Runtime consumers must handle all known cases explicitly and fail safely for null/unrecognized/invalid boundary data. A result case carries a non-null `AuthenticationInvocationId` inherited from its family; verified cases derive it from their assertion envelope, facade Established derives it from its context's origin invocation. Other cases accept the ID explicitly. All correlations are compared to the authoritative invocation/stage record before processing; a matching ID alone is not trust or replay protection.

| Family | Allowed cases and case payload |
|---|---|
| `IdentityVerificationOutcome<TAssertion>` | Verified(VerifiedProviderAssertion<TAssertion>); Failed(AuthenticationFailure) |
| `InteractionStartOutcome<TInteraction>` | InteractionRequired(TInteraction); Failed(AuthenticationFailure) |
| `InteractiveIdentityOutcome<TAssertion,TInteraction>` | Verified(VerifiedProviderAssertion<TAssertion>); InteractionRequired(TInteraction); Failed(AuthenticationFailure) |
| `CredentialRenewalOutcome` | Prepared(CredentialRenewalPreparationId); Failed(AuthenticationFailure) |
| `ProviderSignOutOutcome<TInteraction>` | Acknowledged(no additional payload); InteractionRequired(TInteraction); Failed(AuthenticationFailure) |
| `ActorEstablishmentOutcome` | Established(AuthenticatedActorContext); Failed(AuthenticationFailure) |

All Failed cases require a non-null `AuthenticationFailure` (sealed class with Kind, Code); all nonempty payloads reject null. All generic parameters above are reference types. `CredentialRenewalPreparationId` is a sealed non-positional record wrapping a non-empty GUID. It is an opaque reference to the validated replacement credential response under the coordinator's protected custody, not a credential, grant ID, bearer capability or proof of durable commitment. The coordinator must bind it to the owned grant, attempt, expected revision and selected provider before consumption. Actual prepared-result storage and grant versions remain phase 05 responsibilities. A process-local staging implementation may be appropriate for a simple profile only with safe crash handling; distributed profiles require stronger guarantees. Do not claim exactly-once rotation.

`ActorEstablishmentOutcome` is the finalization result for an identity-establishing invocation (sign-in or direct credential). It is not a general session revalidation result. Application-session origin requires successful required session creation before Established; direct credential origin requires validated current credential and no invented session. New step-up context can only be committed after target identity/session binding and assurance verification; previous authorization must be reevaluated. If an interaction is needed, the facade hands off a typed interaction before finalization; it does not invent an authenticated context. No `Established` on renewal/sign-out. The session validation port is phase 03 work, not forced into this family with a fake new historical invocation.

A challenge payload is typed for its specific profile, not a universal URL or unrestricted script. Trusted host/adapter validates destination and permitted interaction, binds short-lived single-use continuation to original invocation, transaction stage and applicable revisions, protects correlation/anti-CSRF/nonce/PKCE as applicable. InvocationId is not a continuation credential. Do not allow arbitrary user redirection or log sensitive handoff data. Generic `TInteraction` must be immutable or safely owned, bounded and explicitly reviewed; C# reference-type constraints do not enforce immutability or secrecy.

## 6. Proposed executable capability signatures

Namespace `Dastan.Auth.Authentication.Contracts.Capabilities`. Outcome/diagnostic contracts in `Outcomes/`, assertion envelope in `Evidence/`, preparation reference in `Grants/`, named codes in `Constants/`. Existing capability metadata stays unchanged. All type parameters in this signature sketch have `where T... : class`; exact concrete request/assertion/interaction types are owned by approved kits/profile adapters. No universal request, no universal `ExecuteAsync(object)`, no arbitrary reflection dispatcher. The generic signatures allow typed extension without a provider-specific DTO dependency in core. They are proposed public ports, not a claim that every concrete request has been specified. The implementation and AUTH1-06 gate must validate that the approach works for local and OIDC without extra generic machinery; simplify if concrete usage demonstrates a better boundary.

```csharp
public interface ILocalCredentialSignIn<TRequest, TAssertion, TInteraction>
    where TRequest : class where TAssertion : class where TInteraction : class
{
    Task<InteractiveIdentityOutcome<TAssertion, TInteraction>> SignInAsync(
        AuthenticationInvocationContext invocation, TRequest request,
        CancellationToken cancellationToken);
}

public interface IFederatedInteractiveSignIn<TStart, TCallback, TAssertion, TInteraction>
    where TStart : class where TCallback : class
    where TAssertion : class where TInteraction : class
{
    Task<InteractionStartOutcome<TInteraction>> BeginAsync(
        AuthenticationInvocationContext invocation, TStart request,
        CancellationToken cancellationToken);
    Task<InteractiveIdentityOutcome<TAssertion, TInteraction>> CompleteAsync(
        AuthenticationInvocationContext invocation, TCallback request,
        CancellationToken cancellationToken);
}

public interface IAccessTokenValidator<TCredential, TAssertion>
    where TCredential : class where TAssertion : class
{
    Task<IdentityVerificationOutcome<TAssertion>> ValidateAsync(
        AuthenticationInvocationContext invocation, TCredential credential,
        CancellationToken cancellationToken);
}

public interface ICredentialRenewal<TRequest> where TRequest : class
{
    Task<CredentialRenewalOutcome> RenewAsync(
        AuthenticationInvocationContext invocation, TRequest request,
        CancellationToken cancellationToken);
}

public interface IProviderStepUp<TRequest, TAssertion, TInteraction>
    where TRequest : class where TAssertion : class where TInteraction : class
{
    Task<InteractiveIdentityOutcome<TAssertion, TInteraction>> StepUpAsync(
        AuthenticationInvocationContext invocation, TRequest request,
        CancellationToken cancellationToken);
}

public interface IProviderSignOut<TRequest, TInteraction>
    where TRequest : class where TInteraction : class
{
    Task<ProviderSignOutOutcome<TInteraction>> SignOutAsync(
        AuthenticationInvocationContext invocation, TRequest request,
        CancellationToken cancellationToken);
}
```

Local, step-up and sign-out request types may distinguish initiation/continuation with mechanism-specific typed cases where needed; no obligation to implement meaningless callback methods. Federated begin and complete are deliberately distinct operations in one capability. Credential renewal request identifies the owned grant, attempt and expected revision; never accepts a caller's arbitrary refresh token or endpoint. Step-up request binds the existing actor/session or credential and requested assurance requirement through the authoritative coordinator. Sign-out request is scoped to the intended provider session/grant, where applicable, not arbitrary supplied identity. Exact grant/session/assurance inputs are deferred until their owning phases; no fake placeholders in public DTOs. Workload certificate/Kerberos/API-key ports, recovery and provisioning are not implied by access-token validation; design their specific interfaces when required.

The trusted registry/host composition must bind each capability ID to its exact closed port type, kit/profile and required implementation, not just string support or DI registration. Registry checks route/capability identity, active provider revision, applicable entry-point policy generation and scope; stateful operations additionally check protected transaction/grant/session ownership and stage. Renewal/step-up/sign-out use their own approved service-owned entry points and operation invocation, pinned to existing owned state; never select a new provider from a user hint. Local session invalidation does not require successful provider routing or sign-out. No unapproved cross-capability dispatch. Implement representative typed composition in AUTH1-06; do not build a generic registry engine here.

## 7. Exceptions, cancellation and remote execution

Expected security rejections and foreseeable dependency failures return explicit outcomes when the result can be established. Programmer invariant violations remain exceptions; unexpected faults are caught only at the responsible orchestration/transport boundary, sanitized, logged safely and fail closed. An exception after a potential effect must not be blindly converted to a definite failure. `OperationCanceledException` may propagate for ordinary cooperative cancellation when appropriate; the caller/coordinator must still account for dispatched effects. `CancelledBeforeEffect` is only a positive statement about known absence of security-relevant effect. If a remote response is lost, the caller cannot rely on the server returning an outcome. Translate ambiguous post-dispatch effects to uncertainty at the owning boundary and persist/reconcile state where necessary. Cancellation and deadlines are not rollback.

For stateful operations, persist/track attempt identity and expected state before dispatch as required by the deployment. Renewal rotation may succeed remotely before the response is lost or local persistence fails; enter OutcomeUncertain rather than reusing the old credential blindly. Use per-grant serialization, expected-version checks and revocation precedence in phase 05. Preparation does not advance authentication time. A late successful response cannot revive a revoked session/grant or complete a stale transaction. No generic retries or automatic fallback. For read-only validation a dependency timeout establishes no verified result, normally Unavailable; if a profile has security-relevant mutations, use its actual effect semantics.

Transport independence: no HttpContext, ServerCallContext, framework authentication results, Protobuf, RPC status, wire DTOs or Colloquy types in these ports. Explicit adapters map wire errors separately from security outcomes, validate caller workload and delegated actor where applicable, preserve deadline budget and independently check target/tenant authorization. Do not expose provider credential operations as public RPCs just because ports exist. Colloquy may coordinate permitted stages but cannot interpret a successful adapter result as a business grant. Persist only approved durable state and revalidate actor/authority at protected effects.

## 8. Independent lifecycle vocabulary

Retain conceptual session Active/Expired/Revoked and grant Active/Renewing/OutcomeUncertain/ReauthenticationRequired/Revoked/Expired from the authentication design. These describe authoritative persisted state, not result variants. No public lifecycle enum or transition engine yet: define precise state transitions in phases 03 and 05. A rejected sign-out may coexist with a revoked local session. An uncertain renewal may coexist with an established session that is independently valid under explicit policy. A failed operation never restores authority; no implicit resurrection. Identity/membership/evidence lifetimes remain separate.

## 9. Implementation boundary and conformance gate

Proposed additions: 2 failure supporting types plus diagnostic ID (3), 1 diagnostic catalog, 1 assertion envelope, 1 preparation ID, 6 result families (with nested cases), 6 interfaces. No new project/package, existing source changes or runtime infrastructure required. Use existing semantic identifier validation, UTC helper and strong GUID conventions. Do not claim generic payload deep immutability; test invariant construction, closed cases, correlation and safe composition with immutable fixture types. Unit tests cover the contract matrix; AUTH1-06 adds local/OIDC representative consumers and rejects mismatched capability types, fake assertions, invalid correlation and unsafe outcome interpretation in the fixture. Real registry, protocol transactions, persistence, refresh, session, trust and enforcement tests are deferred, not passed by fixture tests. No code implemented in this design increment.

References for protocol implementation later: [RFC 9700 OAuth security BCP](https://www.rfc-editor.org/rfc/rfc9700.html), [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html). These standards do not prescribe Dastan Auth's proposed C# result model.
