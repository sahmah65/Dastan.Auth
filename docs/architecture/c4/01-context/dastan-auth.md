# C1-01 — System context

**Status:** Target architecture — review draft; not an implementation claim.

[Diagram index](../README.md)

```mermaid
flowchart LR
 U[Application user] -->|Performs business operations| S[Dastan-enabled installation]
 A[Security or business administrator] -->|Manages security| S
 M[Department manager] -->|Delegates responsibilities| S
 AU[Auditor] -->|Reviews evidence| S
 S -->|Federates authentication| IDP[External identity provider optional]
 S -->|Acquires authoritative facts| HR[HR and resource systems optional]
 S -->|Exports security telemetry| SIEM[Monitoring optional]
```
