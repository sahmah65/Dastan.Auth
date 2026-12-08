# ADR-0018 — Optional security-process coordination

Status: Proposed | 2026-12-07

## Context

Multi-stage security processes may require durable approvals, waits and recovery. Colloquy is an existing capability-oriented coordination infrastructure. Ordinary authorization must remain bounded and independently usable. ADR-0013 establishes the independent core boundary.

## Decision

Prefer evaluating Colloquy for optional long-running security processes instead of mandating an external workflow engine. Keep conditional policy evaluation and bounded fact composition in Dastan Auth. Workflow outcomes are not authorization decisions. Each protected operation revalidates applicable security requirements; durable workflow state and approval evidence cannot substitute for current enforcement. Preserve independent core dependencies. Require security conformance before adopting the runtime for sensitive processes.

## Consequences

Simple deployments need no workflow engine. Complex deployments may opt in to an adapter once concurrency, idempotency, recovery, trusted context and versioning guarantees are validated. This is not a commitment to integrate Colloquy in Phase 01 or to reuse its current runtime unchanged.

## Validation

[Security-process coordination specification](../design/security-process-coordination.md).
