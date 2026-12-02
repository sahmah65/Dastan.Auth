# Architecture documentation

Keep this directory under version control with the code. Use pull requests to review material architectural changes; update affected diagrams, specifications, ADRs and acceptance tests together. Use relative links and stable IDs. ADRs record decisions and rationale; supersede an accepted ADR with a new one rather than rewriting its history. Specifications describe current target behavior; diagrams are selected views, not additional sources of truth.

| Document | Purpose |
|---|---|
| [C4 model](architecture/c4-model.md) | System, container, component and dynamic views |
| [Authentication](design/authentication.md) | AUTH component boundaries, lifecycles, failure and profiles |
| [Operation and policy](design/operation-policy.md) | Stable operation binding and explicit no-additional-conditions behavior |
| [Authentication validation](security/authentication-validation.md) | Threats and acceptance scenarios |
| [ADRs](adr/README.md) | Decisions, proposals, consequences and open questions |

Source baseline: Enterprise Identity, Authentication & Authorization — Big Picture Architecture v0.1 (2026-11-23), sections 4–7, 9–17 and 19–20; subsequent Dastan Auth design and C4 discussions. The original source document is not duplicated here.

## Phase 1 repository baseline

- [Solution structure](architecture/solution-structure.md)
- [Authentication Phase 1 design and gate](design/authentication-phase-01.md)
- [Engineering workflow](development/workflow.md)
- [Development dependencies](../infra/docker/README.md)
