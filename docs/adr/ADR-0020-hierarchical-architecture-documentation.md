# ADR-0020 — Hierarchical architecture documentation

**Status:** Accepted direction (local validation pending)
**Date:** 2026-12-07

## Context

The existing C4 overview contains multiple architectural levels and will grow as the solution evolves.

## Decision

Maintain C1 context, C2 container, C3 component and selected C4 code diagrams under `docs/architecture/c4/01-context`, `02-containers`, `03-components` and `04-code`. Dynamic and deployment views are separate supporting categories. Add folders only when needed. Keep lifecycle and domain diagrams with specifications. A library is not automatically a container; a class is not automatically a component.

Maintain one canonical C4 view per diagram ID, preserve old headings as navigation anchors, label target versus implemented scope, and use relative links. Historical design sketches may remain as such; link to the current canonical C4 view rather than maintain competing current copies. Review diagrams alongside changes to their architectural scope. No obligation to diagram trivial classes.

## Alternatives and consequences

A single large document becomes harder to navigate; a diagram per class increases maintenance. The hierarchy adds navigation but preserves the old overview URL and section links.

## Validation

Verify diagram IDs and migrated Mermaid content, check relative links, render diagrams in Visual Studio or GitHub, and update solution items and ADR navigation where appropriate. See [C4 index](../architecture/c4/README.md).
