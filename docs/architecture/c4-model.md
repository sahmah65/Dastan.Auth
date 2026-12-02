# C4 architecture — v0.2 review draft

The software system in scope is a Dastan-enabled enterprise reference installation, not the reusable library alone. Containers are deployable applications and data stores; components are cohesive in-process responsibilities. Arrows in static views mean uses, not execution order. Dynamic views show sequence. Other deployment profiles are options, not mandatory infrastructure. [C4 reference](https://c4model.com/).

## C1-01 — System context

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

## C2-01 — Embedded reference profile

```mermaid
flowchart LR
 U[Browser or API client] -->|HTTPS| APP
 subgraph SYS[Dastan-enabled installation]
 APP[ASP.NET Core host: business app, admin UI, embedded Dastan modules]
 DB[(PostgreSQL: separate logical security and business ownership)]
 APP -->|EF Core or SQL| DB
 end
 APP -->|OIDC over TLS| IDP[Optional identity provider]
 APP -->|Scoped adapters| HR[Optional fact sources]
 APP -->|Telemetry| SIEM[Optional monitoring]
```

Shared control plane with local evaluators and remote PDP with local enforcement are future alternatives. Multi-node deployments require compatible shared state, key protection and coordination; a broker is optional only where other mechanisms meet guarantees.

## C3-01 — Authentication and identity components

```mermaid
flowchart TD
 ENTRY[Web or API integration] --> FAC[Authentication facade]
 FAC --> ROUTE[Provider routing]
 FAC --> CAP[Registered protocol capabilities]
 ROUTE --> REG[Provider instance registry]
 CAP --> IDP[External IdP or local identity adapter]
 FAC --> IR[Identity resolver]
 IR --> IM[Identity management]
 FAC --> SM[Session manager]
 FAC --> CTX[Trusted authentication context factory]
 SM --> SS[(Session store)]
 REN[Credential renewal coordinator] --> CAP
 REN --> GS[(Protected credential grant store)]
 SM --> GS
 CTX --> SM
 CTX --> ASS[Assurance mapper]
 ASS --> REG
 PEP[Authorization request factory] --> CTX
```

Session and grant stores are logical ownership boundaries within the reference store, not necessarily distinct physical databases. Authentication facade coordinates flows; protocol handlers establish evidence, not business authority. API credential validation may be sessionless.

## C3-02 — Authorization and context components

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

## C3-03 — Control plane and Rule Authoring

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

## DYN-01 — Federated browser sign-in

```mermaid
sequenceDiagram
 actor U as User
 participant H as Web host
 participant R as Provider router
 participant I as OIDC provider
 participant V as Protocol handler
 participant L as Identity resolver
 participant S as Session manager
 U->>H: Sign in
 H->>R: Resolve approved route
 R-->>H: Pinned provider instance
 H->>I: Authorization code challenge with PKCE
 I-->>V: Callback via browser
 V->>I: Redeem code and validate response
 V->>L: Validated issuer and subject
 L-->>V: Enabled internal principal
 V->>S: Establish application session
 S-->>U: Protected session cookie via host
 Note over U,S: Tenant membership and operation authorization are evaluated separately
```

## DYN-02 — Policy-only change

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
