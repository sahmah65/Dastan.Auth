# C3-01 — Authentication and identity components

**Status:** Target architecture — review draft; not an implementation claim.

[Diagram index](../../README.md)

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
