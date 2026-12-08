# C4 architecture — v0.2 review draft

The software system in scope is a Dastan-enabled enterprise reference installation, not the reusable library alone. Containers are deployable applications and data stores; components are cohesive in-process responsibilities. Arrows in static views mean uses, not execution order. Dynamic views show sequence. Other deployment profiles are options, not mandatory infrastructure. [C4 reference](https://c4model.com/).

The diagrams now live in the [hierarchical C4 index](c4/README.md). Original headings remain for existing links.

## C1-01 — System context

[View diagram](c4/01-context/dastan-auth.md)

## C2-01 — Embedded reference profile

[View diagram](c4/02-containers/embedded-reference-profile.md)

## C3-01 — Authentication and identity components

[View diagram](c4/03-components/authentication/overview.md)

## C3-02 — Authorization and context components

[View diagram](c4/03-components/authorization/overview.md)

## C3-03 — Control plane and Rule Authoring

[View diagram](c4/03-components/administration/overview.md)

## DYN-01 — Federated browser sign-in

[View diagram](c4/dynamic/federated-browser-sign-in.md)

## DYN-02 — Policy-only change

[View diagram](c4/dynamic/policy-configuration-change.md)
