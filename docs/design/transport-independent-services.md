# Transport-independent service boundaries

**Status:** Proposed — design baseline; no runtime implementation  
**Scope:** Cross-cutting Dastan Auth services

## Layer responsibilities

| Layer | Owns |
|---|---|
| Core domain | Security invariants, canonical values, state transitions |
| Application ports and use cases | Typed requests/outcomes, orchestration, applicable security checks |
| Local adapter/composition | Trusted host context, direct dispatch, DI lifetime management |
| REST/gRPC inbound adapter | Transport authentication, authorization, wire validation, bounded requests, context establishment, safe response mapping |
| Remote client adapter | Wire mapping, approved endpoint and service credentials, deadlines, failure translation, safe retry policy |
| Messaging adapter | Versioned event envelopes, delivery handling, deduplication, outbox/inbox as needed |

Use explicit context, not ambient HTTP objects or arbitrary caller-supplied identity headers. A trusted context is established by validated mechanisms; a deserialized DTO is never trusted merely by its shape. A remote service validates the calling workload and separately verifies authorized actor delegation when acting for a human. Correlation IDs and tracing baggage are not identity evidence.

## Execution semantics

- In-process remains the default. Ports need not be one-to-one with network endpoints; expose only reviewed coarse-grained operations. Do not create remote per-fact or per-rule calls without a measured need.
- Preserve the distinction between business/security outcomes and transport failures. A successfully evaluated Deny may be returned in an otherwise successful RPC; a rejected RPC caller is a transport boundary authentication/authorization failure. A timeout or unavailable PDP never creates Permit.
- Apply overall deadline budgets and propagate remaining time. Cancellation does not imply rollback. Late completions must obey authoritative revision and lifecycle guards.
- Retry only where operation semantics and idempotency guarantees allow it. State-changing requests may need scoped idempotency and reconciliation. Do not use failover to a weaker authentication mechanism.
- Use encrypted authenticated channels for remote calls, bounded input and safe error mapping; authorize the service and any represented actor for each operation. Keep secrets out of logs, traces and generic DTOs.
- Keep synchronous decision calls distinct from asynchronous revocation events. Event delivery alone cannot establish current state; consistency and revocation guarantees must match the deployment risk profile.
- Version wire DTOs independently. For Protobuf, preserve field numbers, reserve removed fields/names and reject unsupported required semantic versions. Validate enum values, required IDs, limits and revisions before core invocation. Invariant identifiers and canonical timestamps do not depend on Persian/English presentation.

## AUTH1-03 implications

The six routing metadata contracts remain transport-neutral. No protobuf annotations, gRPC context, HTTP request, scheme name or messaging envelope belongs in them. An invocation binding describes a selection, not a credential. Authoritative entry-point policy generation is checked separately, as deferred in the routing design. An interactive OIDC transaction is recovered through trusted protected correlation; a remote request cannot manufacture the binding or widen allowed routes. Full trust establishment, executable service ports and remote deployment are future work.

## Acceptance scenarios (deferred until relevant implementation)

| ID | Scenario | Expected |
|---|---|---|
| TR-01 | Standalone host without remote packages | Core remains usable |
| TR-02 | Local and remote invocation of same valid decision request | Equivalent security outcome under equivalent authoritative state/evidence |
| TR-03 | Forged actor, tenant, binding or delegated context | No trusted context or unauthorized effect |
| TR-04 | Unauthenticated or unauthorized workload | Remote boundary rejects |
| TR-05 | Unsupported wire version, invalid enum or malformed ID | Reject before use case |
| TR-06 | Deadline after remote mutation may have occurred | Uncertain outcome, no unsafe repeat |
| TR-07 | Revocation concurrent with late response | Revision guards prevent stale security commitment |
| TR-08 | PDP/network unavailable | No permit through timeout or weaker fallback |
| TR-09 | Valid business denial vs RPC caller rejection | Distinct outcome mapping |
| TR-10 | Retries and duplicate messages | Operation-specific deduplication, no duplicate security effect where required |
| TR-11 | Persian vs English client | Same security result |
| TR-12 | Load, connection reuse and dependency contention | Measure p50/p95/p99, throughput, allocation and network cost against agreed budgets |

## References

- [Microsoft: compare gRPC and HTTP APIs (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/grpc/comparison?view=aspnetcore-10.0)
- [Microsoft: gRPC performance (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance?view=aspnetcore-10.0)
- [gRPC deadlines](https://grpc.io/docs/guides/deadlines/)
- [gRPC retries](https://grpc.io/docs/guides/retry/)
