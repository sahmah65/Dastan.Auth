# AUTH1-02 — Authentication capabilities and provider kits

Status: Proposed / design review | 2026-12-06

Parent: Phase 01 Authentication Contracts. Related: [provider design](providers.md), [implementation notes](provider-contracts-implementation.md), ADR-0014, [ADR-0016](../../adr/ADR-0016-capability-oriented-provider-contracts.md). AUTH1-01 local tests passed, as reported by the developer; final repository gate is not independently verified.

## Purpose and scope

Expose independently supported authentication operations without a universal provider interface or mandatory orchestration runtime. Preserve local-only setup and support later OIDC, workloads and extensions. AUTH1-02 first implements capability metadata and structural compatibility; executable ports are designed by behavior and finalized with routing, context and outcomes (AUTH1-03–05), then validated in AUTH1-06. Do not invent placeholder request/result types or deploy protocol handlers now.

## Vocabulary and ownership

| Concept | Meaning | Owner |
|---|---|---|
| Provider type | Stable mechanism identity (`local`, `oidc`) | Authentication |
| Provider kit | Registered implementation family for a mechanism | Adapter / composition root |
| Capability | Stable semantic operation with a specific typed contract | Authentication or governed extension owner |
| Kit support | Behavior that the installed kit declares and implements | Kit registration |
| Instance configuration | Subset explicitly configured for one provider revision | Authentication administration |
| Eligibility | Whether an approved route, provider status, current revision, prerequisites and caller context allow a particular invocation | Runtime / relevant coordinator |
| Operational availability | Whether dependencies can currently perform the behavior | Runtime; not an administrative setting |

A capability is not a permission, an authority path, a feature flag or evidence that a user completed authentication. A declaration is metadata, not executable code or proof of trust. Host-owned session management and internal identity resolution are separate from provider capabilities.

```mermaid
flowchart TD
  Type[Provider type] --> Kit[Installed provider kit]
  Kit --> Support[Declared supported capabilities]
  Instance[Provider instance and security revision] --> Config[Configured capability set]
  Support --> Config
  Config --> Gate[Runtime invocation gate]
  Route[Approved route and current state] --> Gate
  Health[Dependency availability] --> Gate
  Gate --> Port[Specific typed capability port]
```

A kit registration implements exactly one provider type in the initial model. One package may register multiple logical kits. Multiple kits may implement one type; multiple provider instances may select the same kit. A configured revision selects exactly one approved kit. A kit ID is a logical identifier, not a package version, scheme, vendor identity or trust credential. There is no automatic kit substitution when an implementation is missing.

## Capability vocabulary (candidate keys; not final executable contracts)

| Key | Meaning / boundary | Initial implementation |
|---|---|---|
| `local-credential-sign-in` | Validate local human credentials and required local authentication steps through framework facilities | Phase 2 |
| `federated-interactive-sign-in` | Initiate and complete one bound interactive provider transaction; protocol steps remain cohesive | Phase 4 |
| `access-token-validation` | Validate a presented API access credential for the intended resource; no caller token renewal | Later reference API scenario |
| `credential-renewal` | Renew a grant owned by the authorized client, with typed uncertain outcomes | Phase 5 |
| `provider-step-up` | Request stronger/recent authentication evidence, not an authorization decision | Phase 6 |
| `provider-sign-out` | Provider-side logout when supported; does not replace local invalidation | When federated logout is needed |

These are example capabilities, not a mandatory checklist for every kit. Support does not imply other capabilities. An OIDC kit need not support bearer validation or renewal; a configured instance may omit renewal. Local session invalidation must work independently of provider logout. A local MFA operation may be an internal part of local sign-in; do not model each low-level protocol step as a public capability. Workload flows will have specific contracts when needed. No password management, password recovery or provisioning port is assumed for every provider.

## Proposed public contracts

Namespace: `Dastan.Auth.Authentication.Contracts.Capabilities`. Existing provider IDs/reference/descriptor remain unchanged. No new project or package required.

| Type | Shape and behavior |
|---|---|
| `AuthenticationCapabilityId` | Sealed immutable record, string `Value`; same 1–128 lowercase ASCII segmented grammar as `AuthenticationProviderTypeId`, ordinal equality; distinct strong type. |
| `AuthenticationProviderKitId` | Sealed immutable record, string `Value`, same semantic key grammar; distinct strong type. |
| `AuthenticationProviderKitDescriptor` | Sealed immutable class; `KitId`, `TypeId`, `SupportedCapabilities`; `Supports(id)` checks declaration only. |
| `AuthenticationProviderCapabilitySet` | Sealed immutable class; constructor accepts provider descriptor, kit descriptor and configured capability IDs; retains `ProviderReference`, `KitId`, `ConfiguredCapabilities`; `IsConfigured(id)` checks membership only. |

Descriptors use reference equality; compare their stable keys/references or sets explicitly as appropriate. Use defensive materialization and immutable set exposure, e.g. BCL `FrozenSet<T>` behind a read-only set contract. Do not expose a mutable collection through a read-only interface. Order is not semantic. Reject null inputs, null elements, duplicates and more than 128 capability entries per set (proposed defensive bound, not an extensibility limit on the catalog). Empty sets are valid metadata for kits or drafts; enabled provider projections with no configured capability are invalid in this proposed baseline. Disabled/retired providers may retain historical configured capability metadata; membership is not permission to invoke. No built-in catalog/constants until the individual behavior contracts stabilize; examples above are candidate reserved keys.

Construction of the configured set checks the kit type matches the provider type and configured capabilities are a subset of declared supported capabilities. A set is bound to the exact `AuthenticationProviderReference` and selected kit ID. This is structural compatibility only; arbitrary constructed inputs cannot establish registration or trust. The trusted registry will later verify authoritative provenance, registered semantic IDs, actual port binding and current approved configuration. Compare the reference at consumption, not just instance ID. This unit does not design public wire deserialization; any future boundary must revalidate shape and trust.

```mermaid
classDiagram
  class AuthenticationCapabilityId {
    +string Value
  }
  class AuthenticationProviderKitId {
    +string Value
  }
  class AuthenticationProviderKitDescriptor {
    +AuthenticationProviderKitId KitId
    +AuthenticationProviderTypeId TypeId
    +IReadOnlySet SupportedCapabilities
    +Supports(id) bool
  }
  class AuthenticationProviderCapabilitySet {
    +AuthenticationProviderReference ProviderReference
    +AuthenticationProviderKitId KitId
    +IReadOnlySet ConfiguredCapabilities
    +IsConfigured(id) bool
  }
  AuthenticationProviderKitDescriptor --> AuthenticationCapabilityId
  AuthenticationProviderKitDescriptor --> AuthenticationProviderKitId
  AuthenticationProviderCapabilitySet --> AuthenticationCapabilityId
  AuthenticationProviderCapabilitySet --> AuthenticationProviderKitId
  AuthenticationProviderCapabilitySet --> AuthenticationProviderReference
```

## Structural validation versus runtime validation

The installed kit's declared support is an upper bound. An instance configuration may narrow it; a request cannot widen it. Startup and activation verify known registrations, exact type and kit selection, implementation binding per capability, required settings, declared dependencies, safe route eligibility and required deployment guarantees. Do not silently drop unsupported configured IDs or auto-enable all supported capabilities. Unknown extension keys are valid syntax but cannot be activated without a registered contract/implementation. An enabled status does not establish health or successful credential validation. Runtime checks remain necessary after startup, including drift/revocation checks and protocol-specific security checks. Activation failure must preserve existing approved configuration or explicitly deny if no valid configuration remains.

Dependencies are initially explicit validation rules in the owning adapter/feature (e.g. renewal needs appropriate grant ownership/storage; a rotating grant requires safe coordination; a federated callback needs a bound transaction). Do not build a generic capability dependency graph or infer capabilities from package presence. Local-only deployments do not require these federated dependencies. Runtime health failure is distinct from unsupported capability, invalid configuration, disabled provider and invalid credential. No fallback to a weaker provider or capability after failure.

## Versioning and security binding

Configuration activation binds the kit selection and configured set to the provider security revision; a security-relevant change in selected kit, capability set, or its effective trust behavior must advance that revision atomically. A binary/package version change is not automatically a security semantic change, but deployment compatibility and actual registered behavior must be validated; reject unsafe drift, including incompatible nodes in a distributed deployment. A kit ID is not a compatibility guarantee. No reuse of a semantic key for a different meaning. In-flight flows use the pinned reference and selected kit, revalidate at completion, and reject stale/disabled configuration by default. Existing sessions and grants follow their separately governed lifecycle; capability change does not itself specify every revocation consequence.

## Typed executable port direction

Use cohesive operation-specific ports (e.g. a federated sign-in port with begin and complete operations, a credential-renewal port with one operation). Inputs carry only the minimal trusted binding and necessary operation data; outputs report facts and typed outcomes, not workflow transitions or authorization. Async I/O accepts cancellation, honors bounded deadlines and distinguishes uncertain remote outcomes. Do not expose secrets in public descriptors, telemetry or arbitrary dictionaries. Do not force ports into a universal `IAuthenticationProvider`, a generic object dispatcher, or Colloquy's `ICapability`. Optional adapters may bridge later. Exact C# signatures require AUTH1-03–05 context and outcome semantics, then AUTH1-06 conformance; this sequencing is a deliberate refinement, not a cancellation of the port deliverable.

## UX and localization

Simple setup picks a known local kit and safe configured defaults without showing capability IDs. Enterprise setup chooses a provider template and presents only supported relevant features, e.g. renewal or provider logout if configured and approved. Show configuration validation feedback and required equipment before activation. Advanced diagnostic views distinguish supported, configured, eligible and unavailable. Technical keys remain invariant; English/Persian labels and safe error messages are presentation resources, not contract equality. Do not expose provider configuration or availability to unauthenticated callers unnecessarily.

## Security invariants

CAP-01: Stable culture-independent capability/kit IDs; syntactic validity is not registration.
CAP-02: Provider capability declarations never establish authentication or business authority.
CAP-03: One approved kit per provider revision; type compatibility and subset validation; no implicit expansion.
CAP-04: Immutable sets; no duplicate/null entries or mutable aliasing.
CAP-05: Runtime invokes only registered, configured, current, eligible operations via approved bindings.
CAP-06: Disabled/retired/stale/unavailable/unsupported states cannot be bypassed by fallback.
CAP-07: Host session invalidation independent of provider sign-out; bearer validation does not renew caller grants.
CAP-08: Security-relevant changes advance provider revision atomically; deployment drift fails safely.
CAP-09: Typed ports retain specialized security semantics, no unbounded generic execution or mandatory workflow dependencies.
CAP-10: Localized labels and errors cannot alter identifiers or decisions.

See [validation scenarios](../../security/authentication-capability-validation.md). Contract tests do not establish runtime enforcement. No production code is included in this design draft.
