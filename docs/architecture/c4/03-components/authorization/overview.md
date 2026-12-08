# C3-02 — Authorization and context components

**Status:** Target architecture — review draft; not an implementation claim.

[Diagram index](../../README.md)

```mermaid
flowchart TD
 APP[Business operation] --> PEP[Enforcement gateway]
 PEP --> REQ[Trusted request factory]
 PEP --> ORCH[Authorization orchestrator]
 ORCH --> REG[Operation registry]
 ORCH --> POL[Policy resolver]
 ORCH --> COMP[Context composer]
 COMP --> PLAN[Bounded dependency planner]
 PLAN --> FREG[Fact definition registry]
 COMP --> ACQ[Acquisition coordinator]
 ACQ --> CONT[Fact contributors]
 ACQ --> CACHE[Fact cache optional]
 COMP --> FR[Fact authority resolver]
 FR --> FAR[Fact authority registry]
 COMP --> DER[Fact derivation]
 COMP --> SNAP[Snapshot builder]
 ORCH --> AR[Authority resolver]
 ORCH --> PDP[Policy decision point]
 PDP --> COMB[Decision combiner]
 PEP --> ENF[Obligation and execution revalidation]
 PEP --> QUERY[Data-scope enforcement and query adapter]
 PEP --> AUD[Audit]
```

The orchestrator passes composed evidence to authority resolution and can request bounded additional stages. Final PDP evaluation has no arbitrary I/O. Acting capacity selection is finalized from justified paths; it cannot bypass the PDP.
