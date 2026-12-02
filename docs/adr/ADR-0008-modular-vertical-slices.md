# ADR-0008 — Modular vertical slices

Status: Proposed | 2026-12-02

## Context
Phase 1 repository baseline and production-grade engineering practices.

## Decision
Use a modular embedded reference host, DDD for boundaries and invariants, vertical slices for use cases, and inward dependencies. Create physical projects only when justified.

## Alternatives considered
Layer-per-module solution or microservices from day one.

## Consequences
Requires deliberate internal API and data ownership reviews; simpler initial solution.
