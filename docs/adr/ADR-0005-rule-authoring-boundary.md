# ADR-0005 — Rule authoring boundary

**Status:** Accepted direction  
**Date:** 2026-11-30

## Context

Existing Rule Builder is useful across multiple business contexts.

## Decision

Evolve reusable rule authoring around a typed versioned semantic AST, with authorization-specific validation and adapters owned by Dastan Auth.

## Consequences

Review and migrate existing code later; engine compatibility and safe execution have not been demonstrated.
