# ADR-0004 — Explicit policy restrictions

**Status:** Proposed  
**Date:** 2026-11-30

## Context

A protected operation may start with no extra conditions and later receive dynamic restrictions.

## Decision

Register stable operation keys, explicit baseline access and active NoAdditionalConditions or Conditional policy versions. Missing configuration never establishes permission.

## Consequences

Policy edits can avoid redeployment for available facts/functions. Activation, governance, audit and revision handling are required.
