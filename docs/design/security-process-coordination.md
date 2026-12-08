# Multi-stage policies and security-process coordination

Status: Proposed extension to ADR-0013; 2026-12-07

## Distinguish the execution models

- A conditional authorization policy evaluates typed requirements in the PDP. It remains side-effect-free and bounded.
- Staged fact acquisition resolves dependencies and evidence through the Context Composer, with explicit budgets and source authority. It is not a durable business workflow.
- A security process (delegation approval, account provisioning, policy activation approval) can include waits, events, recovery and human decisions. Colloquy is the preferred optional candidate for this coordination, subject to security conformance; no external workflow engine is required by default.

```mermaid
flowchart TD
  A[Authorized process request] --> C[Optional Colloquy coordinator]
  C --> M[Manager approval operation]
  M --> W[Wait for compliance approval]
  W --> E[Activation operation]
  E --> P[Dastan Auth enforcement and domain invariants]
  P -->|Authorized and valid| S[Atomic security-state change]
  P -->|Denied or indeterminate| R[Reject or require fresh evidence]
```

Colloquy owns execution coordination; Dastan Auth owns policy evaluation, security decisions, enforcement, and authoritative state. Each protected step enforces its own authorization at execution time. Historical approval evidence is a typed, scoped, versioned fact with provenance and validity, not a reusable permit. At final activation, evaluate required approvals against current policy, relevant revisions and approval validity rules (including whether revocation invalidates historical approval); never assume every past approval remains valid or must always become invalid. Bind evidence to process/request, target and applicable scope, policy and workflow versions. Distinguish initiating human, actual workload actor and approvers. Do not forward arbitrary tenant/actor identifiers as trusted context. Revalidate after resumption and before state changes; use revision checks/transactions as appropriate. Reject stale or ambiguous evidence unless a governed rule resolves it. Workflow transitions must not bypass PEP enforcement.

Before security-sensitive durable integration, independently establish idempotency, exclusive resume ownership/fencing, typed outcomes including uncertainty, workflow version compatibility, trusted actor/tenant propagation, protected checkpoint state, bounded execution, audit and recovery guarantees. No mandatory dependency of either core on the other. Avoid placing every policy evaluation into durable execution. Optional adapter remains a future milestone, not an AUTH1-02 implementation dependency.

## Acceptance scenarios (future)

| Scenario | Expected |
|---|---|
| Basic policy with Colloquy absent | Same decision semantics |
| Manager approval followed by revocation before activation | Evaluate current approval validity rules; never treat previous workflow success as permit |
| Workflow attempts Continue after a denied protected action | Cannot bypass enforcement |
| Duplicate resume or ambiguous side-effect outcome | No unsafe repeat; reconcile explicitly |
| Workflow context provides a different tenant | Trusted enforcement rejects unauthorized scope |
| Workflow definition changes while suspended | Compatible pinned version or governed migration; otherwise safe failure |
| Required approval evidence missing/expired | No activation |
| Change UI calendar or language | No change to decision or process validity |
