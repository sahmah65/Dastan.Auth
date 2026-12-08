# C4 architecture index

[Original overview and stable anchors](../c4-model.md). Structural arrows indicate uses; dynamic diagrams indicate sequence. Target views are not claims of implemented behavior.

## Context and containers

- [C1-01 — System context](01-context/dastan-auth.md)
- [C2-01 — Embedded reference profile](02-containers/embedded-reference-profile.md)

## Components

- [C3-01 — Authentication and identity components](03-components/authentication/overview.md)
- [C3-02 — Authorization and context components](03-components/authorization/overview.md)
- [C3-03 — Control plane and Rule Authoring](03-components/administration/overview.md)

## Code

- [C4-AUTH-01 — Provider contracts](04-code/authentication/provider-contracts.md)
- [C4-AUTH-02 — Capability contracts](04-code/authentication/capability-contracts.md)
- [C4-ID-01 — Identity domain reference](04-code/identity/identity-domain-contracts.md)

## Dynamic

- [DYN-01 — Federated browser sign-in](dynamic/federated-browser-sign-in.md)
- [DYN-02 — Policy-only change](dynamic/policy-configuration-change.md)

## Deployment

Add deployment views when an actual topology needs documenting; no empty placeholder directories. Lifecycle and conceptual ER diagrams stay with their design specifications.

[ADR-0020](../../adr/ADR-0020-hierarchical-architecture-documentation.md).
