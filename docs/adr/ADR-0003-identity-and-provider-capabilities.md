# ADR-0003 — Identity and provider capabilities

**Status:** Proposed  
**Date:** 2026-11-30

## Context

Providers have different protocol and lifecycle capabilities, and identities may span tenants.

## Decision

Use configured provider instances and capability-specific adapters, scoped identity resolution and independent memberships. Reuse framework handlers.

## Consequences

Need route validation, onboarding rules, issuer-specific assurance mapping and compatibility tests.
