# ADR-0006 — Authentication lifecycle separation

**Status:** Proposed  
**Date:** 2026-11-30

## Context

Local sessions, external grants, API credentials and assurance have independent lifetimes.

## Decision

Separate their lifecycle contracts and use issuer-specific renewal, bounded revalidation and explicit uncertain refresh outcomes.

## Consequences

Need protected storage, concurrency coordination for multi-node rotating grants and risk-specific revocation guarantees.
