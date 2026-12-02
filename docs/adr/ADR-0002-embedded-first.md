# ADR-0002 — Embedded first

**Status:** Accepted direction  
**Date:** 2026-11-30

## Context

A modular reference installation avoids mandatory microservices.

## Decision

Use an embedded-first logical architecture; support later shared administration and remote decisions if justified.

## Consequences

Keep runtime and control plane boundaries explicit. Exact container topology, shared state and packages remain reviewable.
