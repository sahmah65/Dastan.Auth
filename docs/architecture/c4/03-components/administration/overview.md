# C3-03 — Control plane and Rule Authoring

**Status:** Target architecture — review draft; not an implementation claim.

[Diagram index](../../README.md)

```mermaid
flowchart TD
 UI[Guided admin UI] --> PAP[Policy administration]
 UI --> ID[Identity and organization management]
 UI --> AM[Authority assignment and delegation management]
 UI --> PR[Provider configuration]
 PAP --> AST[Reusable typed rule AST and metadata]
 PAP --> VAL[Validation, dependency analysis and simulation]
 PAP --> ACT[Version activation and policy binding]
 VAL --> AST
 ACT --> STORE[(Versioned policy store)]
 PDP[Runtime policy resolver and evaluator] --> STORE
 PDP --> EVAL[Restricted evaluator adapters]
 EVAL --> AST
 AM --> CH[Security revision and change publication]
 ID --> CH
 ACT --> CH
 PR --> CH
```

Reusable rule infrastructure has no dependency on Dastan Auth; authorization-specific semantics live in Dastan Auth. Audit applies to all administrative commands.
