# ADR-0024 — Resource-level access enforcement

Status: Proposed | 2026-12-12

## Context

An authenticated employee could previously obtain another employee's payslip by changing its image URL in a legacy application. An application-origin filter mitigated the observed behavior, but origin alone cannot establish entitlement to the requested document. Authentication, route selection and session validity are not object-level authorization. Files, APIs and background operations can bypass UI checks unless access is enforced at the protected boundary.

## Decision

- Default deny. Every protected operation, including content retrieval, has an explicit enforcement boundary and requires an applicable positive authorization decision for the actual target and scope. No Permit for missing required facts, unknown scope or unavailable enforcement.
- Application owns operation and resource semantics, authoritative resource lookup and fact contribution. Dastan Auth provides consistent decision/enforcement contracts and checks; application/storage integration must prevent alternate unprotected access paths. Operation-level permission and resource-level constraints are complementary; a basic authenticated operation is not permission to access arbitrary records.
- Request IDs, client claims, UI visibility, origin/referrer, guessed/unpredictable identifiers and caller-provided context are not authorization. Origin checks/CSRF protection remain distinct additional controls where appropriate.
- Protected documents are not public static assets. Resolve an opaque logical resource key to authoritative metadata in the correct scope, authorize the requested operation on that object, then deliver only the authorized object/version through the controlled boundary. No caller-supplied filesystem path. Handle aliases, range/conditional requests, caches and alternate delivery paths consistently. Temporary signed links require an explicitly approved separate capability model with constrained scope, expiry and revocation semantics; not the default.
- Apply equivalent security semantics to HTTP, embedded services, Blazor interactions, gRPC and durable workflows. Query/list/export/count enforcement must occur before disclosure and pagination/aggregation. Do not equate transport authentication with delegated human authority.
- Preserve mandatory tenant/domain isolation, current lifecycle checks and resource constraints against policy-only changes. Test horizontal and vertical access control and cross-tenant access with at least two identities and known existing resources; verify actual bytes/effects, not only status codes.

## Consequences

The application cannot outsource all enforcement to a library: it must expose protected operations and trustworthy resource facts, and keep storage private. Resource-specific policies and PEP integration require later implementation. No new public contracts or dependencies are introduced during AUTH1-04. See [resource enforcement specification and acceptance scenarios](../security/resource-access-enforcement.md) and [operation policy design](../design/operation-policy.md).
