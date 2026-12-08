# ADR-0019 — Semantic identifiers and constant governance

**Status:** Accepted direction (implementation validation pending)
**Date:** 2026-12-07

## Context

Repeated string literals can produce valid but unintended identifiers. AUTH1-01 and AUTH1-02 use the same ASCII grammar with separate implementations. Persian and English presentation must not alter technical identities.

## Decision

- Keep constants with their semantic owning module, under `Constants/` where useful. No global constants assembly.
- Expose well-known provider types and capability IDs as immutable strongly typed `static readonly` fields. These are not an exhaustive registry or executable capability declarations.
- Provider kits own their actual kit IDs. Application operations are owned by consuming applications. Use framework protocol constants where suitable.
- Public semantic ID values are compatibility contracts; do not rename persisted values without a migration. Public `const` is inlined by consumers; preserve existing numeric constants.
- Use stable diagnostic codes and localization resources rather than translating technical keys. Do not centralize secrets, user text, or every incidental literal. Keep explicit literal assertions in compatibility tests independent of the catalog.
- Share syntax validation internally within Authentication.Contracts; retain distinct public value types, exact existing grammar, null handling, parameter names and length bounds. No generic ID framework or shared kernel.

## Alternatives and consequences

A global constants project or closed enum introduces coupling or restricts extension. Typed catalogs improve discovery and avoid accidental spelling differences but cannot prove registration or trust. Capability names are reserved vocabulary; executable behavior remains to be specified.

## Validation

Run existing AUTH1-01/02 tests and the new semantic compatibility and catalog tests. Review public API and ensure no extra packages or project references. See [refinement record](../development/auth1-r01.md).
