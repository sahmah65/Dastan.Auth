# ADR-0010 — Isolated development dependencies

Status: Proposed | 2026-12-02

## Context
Phase 1 repository baseline and production-grade engineering practices.

## Decision
Use Compose with separate dependency containers, project-scoped network/volume, loopback ports, local secrets and optional profiles. Use disposable test infrastructure for automated tests.

## Alternatives considered
Install shared host services or build a single all-in-one dependency image.

## Consequences
Docker is needed only when external integrations are exercised; port conflicts still need explicit resolution.
