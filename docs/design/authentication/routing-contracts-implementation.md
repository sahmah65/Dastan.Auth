# AUTH1-03 — Routing contract implementation

Status: Source implemented; compilation, analyzer and test execution pending local validation.

Related: [routing specification](routing.md), [ADR-0021](../../adr/ADR-0021-trusted-authentication-routing.md), [ADR-0022](../../adr/ADR-0022-transport-independent-services.md), [C4-AUTH-03](../../architecture/c4/04-code/authentication/routing-contracts.md), [routing acceptance scenarios](../../security/authentication-routing-validation.md).

## Implementation boundary

Six public types in `Dastan.Auth.Authentication.Contracts.Routing`; no new dependencies or project changes. Four sealed non-positional records use validated construction and get-only properties. Two sealed descriptors use reference equality; compare their typed references for revision identity. Entry point ID reuses the AUTH1-R01 grammar and public length limit. Route ID and revision follow the existing GUID and positive long conventions. The route descriptor permits disabled metadata; enabling a descriptor does not establish approval.

`AuthenticationInvocationBinding` accepts route, provider, kit and capabilitySet; it rejects null inputs and validates the route/provider enabled states, exact target instance and domain, provider reference on capabilitySet, kit ID, mechanism, required capability support and configuration, and the full configured subset. Validation is synchronous, bounded by the existing 128-entry limit, and independent of culture, I/O and transport. No new registry or handler is introduced. Exception parameter names use `nameof` in production. The binding stores six immutable references/identifiers, not descriptors, settings or credentials.

A supplied kit with the same identifier but changed supported capabilities can invalidate a previously constructed set; the binding must check the entire subset, not just the requested capability. A structurally valid binding cannot detect a kit change that leaves the set compatible, a fabricated snapshot, a stale route, or a change in entry point allowlist. Authoritative registry provenance, deployment compatibility, policy generation and revision checks are therefore mandatory in the runtime. Do not accept an incoming binding as trust or authorization evidence. Do not use this constructor as an activation validator for untrusted configuration or as a substitute for protocol security. The complete administrative validator will provide structured localized diagnostics; these exceptions are programmer-facing invariant violations.

Route reference and provider reference have independent revision counters. Neither exposes an increment method. Monotonicity and atomic version advancement are owned by future persistence. Entry point policy generation is intentionally deferred; it must be checked separately for invocation and security-state commitment, including protected callback transactions. A binding is not a transaction ID or credential. No executable routing port or remote wire contract is included; those are introduced when context/outcome semantics are available.

## Acceptance traceability

| Scenario | Test class / coverage |
|---|---|
| RT-C01–03 | AuthenticationEntryPointIdTests: valid/invalid grammar, null, length and culture |
| RT-C04 | AuthenticationRouteIdTests |
| RT-C05 | AuthenticationRouteRevisionTests |
| RT-C06–07 | AuthenticationRouteReferenceTests: equality and null members |
| RT-C08–09 | AuthenticationRouteDescriptorTests: null members and disabled metadata |
| RT-C10–11 | AuthenticationInvocationBindingTests: exact selection and null arguments |
| RT-C12–15 | AuthenticationInvocationBindingTests: route/provider status, instance and domain mismatch |
| RT-C16–19 | AuthenticationInvocationBindingTests: instance/revision mismatch, kit identity/type mismatch |
| RT-C20–22 | AuthenticationInvocationBindingTests: configured vs supported and entire subset validation |
| RT-C23 | AuthenticationInvocationBindingTests: public get-only properties and exact exposed binding metadata |
| RT-C24 | AuthenticationInvocationBindingTests: independent route and provider revisions |

65 declared test cases (facts and inline-data rows); counts are source inspection, not test runner results. The 26 runtime scenarios RT-R01–26 remain deferred. Earlier 174 tests passed according to the user's report. No changes to existing tests, including the user's CA1507 fix. New tests use named explicit parameter-name expectations where appropriate to avoid coupling public constructor compatibility to test parameter names.

## Architecture documentation alignment

The approved design already has C4-AUTH-03 and DYN-03. No duplicate diagrams are introduced. After local validation, update the status of ADR-0021, routing.md, routing-contracts.md and the contract section of authentication-routing-validation.md; keep runtime validation deferred. Record the user's approval of ADR-0022 independently of runtime delivery. Add navigation entries to the existing indexes rather than overwriting local edits.
