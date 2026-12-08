# DYN-02 — Policy-only change

**Status:** Target architecture — review draft; not an implementation claim.

[Diagram index](../README.md)

```mermaid
sequenceDiagram
 actor A as Administrator
 participant P as Policy administration
 participant S as Policy store
 participant R as Runtime resolver
 A->>P: Add hire-date condition to existing operation
 P->>P: Validate, simulate and obtain required approval
 P->>S: Activate complete version and advance revision
 R->>S: Resolve active version for next evaluation
 Note over A,R: Business application is unchanged when required inputs already exist
```
