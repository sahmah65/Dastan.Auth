# AUTH1-R01 — Semantic identifiers and diagram organization

**Status:** Implementation prepared; local validation pending.

This refinement changes no authentication workflow, registration, trust or eligibility decision. All three identifier constructors retain their original syntax (including consecutive internal hyphens), public MaxLength, equality, exception types and parameter names. The capability collection limit and frozen snapshot behavior remain unchanged. The typed catalog includes only the agreed local/OIDC types and six candidate capability names. Presence in the catalog is not registration or activation. No kit IDs are asserted by the core.

## Acceptance

- Existing tests pass, including the culture tests and frozen-set checks.
- New tests pin the public catalog values, custom extension, grammar and length parity across the three identifier types.
- Exactly one internal syntax implementation exists; no new dependencies or project references.
- C4 migration retains original seven diagram IDs, content and legacy navigation headings. New code-level diagrams describe actual contract relationships, not future runtime behavior.
- Review Markdown links and Mermaid rendering locally; update Solution Items and the ADR index as needed.
- Commit and push after successful validation. Record actual test counts rather than assuming discovery results.

Related: [ADR-0019](../adr/ADR-0019-semantic-identifiers-and-constant-governance.md), [C4 model](../architecture/c4-model.md).
