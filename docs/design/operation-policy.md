# Operation and dynamic policy semantics (proposed)

Operation keys are stable developer-registered identifiers, independent of policy content. Every protected entry point must use the appropriate enforcement point; endpoint checks alone cannot establish resource facts or commit-time guarantees. Operation metadata defines scope, resource binding, baseline access, mandatory guards and enforcement capabilities. A UI feature may invoke multiple operations; a hidden button is not a security control.

## Baseline modes

- Public: explicitly declared, no authentication required; mandatory applicable guards remain.
- Authenticated: eligible authenticated actor, active membership where required.
- Authority required: additionally require the specified capability via complete valid authority paths.
- Policy-based grant: explicit positive grant conditions, not absence of a denial. Mandatory controls remain.

The baseline and binding are governed security configuration; only explicitly authorized administrators can modify them within developer/deployment ceilings. Default protected operation requires an explicit baseline and valid binding; unregistered protected operations fail closed. Public endpoints are explicitly declared and cannot be created accidentally by an empty policy.

## Policy version states

An active contextual policy may be `NoAdditionalConditions` or `Conditional`. The former is an intentional identity element for restriction, not a positive grant, and requires explicit selection and activation. Missing binding or policy, malformed expression, unavailable policy state and unresolved required facts never imply allow. Draft versions do not change the active version. Explicit disabled operation denies. Policy-based grant requires a positive applicable grant; an empty restriction cannot supply it.

## Example

Operation `Personnel.Decree.Issue`, baseline Authenticated in the appropriate tenant, active contextual v1 `NoAdditionalConditions`. An administrator drafts v2: actor employment hire date plus six calendar months is on or before trusted evaluation date. The authoritative HR fact must apply to the acting employee and tenant. Define business timezone, calendar/end-of-month semantics, rehire and interruption rules. Unknown hire date is indeterminate. Validate, simulate, approve where required, activate version atomically, advance revision, audit and invalidate affected plans. No app release if facts, functions and enforcement adapters already exist. Critical personnel changes may require stronger baseline controls; example is not a recommendation to expose such actions broadly in production.

## Acceptance scenarios

| Scenario | Outcome |
|---|---|
| Explicit unrestricted contextual policy + baseline satisfied | Permit subject to guards |
| Unauthenticated actor on protected operation | Reject/challenge |
| No required active policy | No permit |
| Draft condition while v1 active | v1 continues |
| v2 active and verified tenure below six months | Deny |
| v2 active and hire date unknown | Indeterminate |
| v2 active and tenure satisfied | Permit if all other requirements pass |
| Authority required but no valid path | No permit even with empty context |
| Policy-based grant without a positive grant | Deny by default |
| Unsupported new fact or query translation | Reject activation or fail safely; never strip predicate |
