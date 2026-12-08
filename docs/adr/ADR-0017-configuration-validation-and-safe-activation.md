# ADR-0017 — Configuration validation and safe activation

Status: Proposed | 2026-12-07

## Context

Progressive complexity must not permit administrators to accidentally save executable invalid settings. Authentication capabilities have provider, deployment and security prerequisites. Incomplete configuration work may need to be retained safely.

## Decision

Treat configuration validation as an explicit administrative responsibility, with UI guidance, structural contract checks, semantic/dependency validation, authoritative activation validation and runtime revalidation. Safe incomplete inputs may remain isolated drafts, not executable configuration. Invalid active settings are rejected. Only authorized administrators may save or activate settings. Activation must validate and publish the exact expected revision atomically. Failed activation cannot override revocation or independently invalid state. Report actionable, localized, secret-free diagnostics. Do not require a validation library or general workflow engine.

## Alternatives and consequences

UI-only validation is bypassable; startup-only checks are too late and miss drift; forbidding all drafts causes needless loss of work. Defense in depth requires explicit validation at each ownership boundary and later integration tests. No assumption that structural construction establishes trust or operational readiness.

## Validation

[Configuration validation design and future acceptance scenarios](../design/authentication/configuration-validation.md).
