# AUTH1-06 — Conformance acceptance matrix

Status: Proposed; no new tests executed | 2026-12-13

[Conformance specification](../design/authentication/contract-conformance.md). Scenario IDs below are design requirements, not discovered test counts. The first ten rows refine all ten OUT-F scenarios in [AUTH1-05 acceptance](authentication-outcome-validation.md). Positive and negative cases must observe actor establishment, invocation counts, fixture state and effects rather than only the returned case label. All fixtures are test-only.

| ID | Trace | Scenario | Expected |
|---|---|---|---|
| CONF-01 | OUT-F01 | Local-only adapter composition | No forced federated or renewal methods |
| CONF-02 | OUT-F02 | Local initial/continuation | Interaction cannot establish actor; valid completion maps via typed resolver |
| CONF-03 | OUT-F03 | Federated begin and complete | Begin yields no actor; callback resumes original invocation and expected stage |
| CONF-04 | OUT-F04 | Distinct assertion profiles explicitly mapped to same internal Principal | Same PrincipalReference; preserve distinct evidence and binding |
| CONF-05 | OUT-F05 | Configured capability lacks executable registration | Reject fixture activation before invocation |
| CONF-06 | OUT-F06 | Different closed generic profile | Reject even if kit ID and capability ID match |
| CONF-07 | OUT-F07 | Mismatched invocation, route or stage | No actor or protected effect |
| CONF-08 | OUT-F08 | Rejected, unsupported or unavailable result | No actor; no second provider invocation |
| CONF-09 | OUT-F09 | Prepared renewal or acknowledged sign-out | No identity establishment or claim of durable grant commitment or global revocation |
| CONF-10 | OUT-F10 | Fabricated assertion/context, including matching ID and binding | Reject at simulated ingress; not proof of real provenance validation |
| CONF-11 | ADR-0026 | Duplicate registrations | Reject without last-registration-wins |
| CONF-12 | CAP-03 | Registration for wrong mechanism, undeclared capability or wrong port family | Reject candidate |
| CONF-13 | ROUTING | Same invocation ID, different domain/provider revision/route revision/entry point/kit/capability | Refuse finalization; parameterize mismatches |
| CONF-14 | OUT-R06 (fixture analogue) | Repeated or out-of-stage continuation | No duplicate fixture completion |
| CONF-15 | OUT-R08 (fixture analogue) | Simulated current provider or route revision changed in flight | Reject stale completion |
| CONF-16 | OUT-R09/10 (fixture analogue) | Missing or disabled mapped Principal | No Established result |
| CONF-17 | AUTH1-04 | Original authentication time unknown or older than invocation | Preserve null or historical instant; no fabricated freshness |
| CONF-18 | OUT-R14 (fixture analogue) | Renewal returns OutcomeUncertain | No blind retry or positive result |
| CONF-19 | Ports | Direct access-token port consumer returns verified or failed | No invented ApplicationSession; no renewal in resource server |
| CONF-20 | OUT-R21 (fixture analogue) | Step-up assertion maps to a different Principal | No upgrade |
| CONF-21 | Transport independence | Pre-cancellation/no dispatch; cancellation token propagation | No fabricated positive result or rollback claim |
| CONF-22 | Outcome boundary | Adapter supplies null result (fault injection) | Fail safely, no actor |
| CONF-23 | ADR-0026 | Correlate two outcome families using shared ID | Document measured consumer ergonomics; interface only if needed |
| CONF-24 | Phase 01 gate | Production assembly references and port signatures | Identity does not depend on Authentication; no infrastructure, HTTP, gRPC, Colloquy or test dependency in production contracts |

The 24 scenarios do not replace the 26 OUT-R runtime cases, earlier routing/context runtime cases, or BAC resource enforcement scenarios. Tests demonstrating that a fixture rejects an input do not establish production cryptographic verification, distributed consistency, concurrency safety, credential secrecy, actual session revocation or authorization. The future payslip enforcement scenario remains mandatory for the authorization milestone.
