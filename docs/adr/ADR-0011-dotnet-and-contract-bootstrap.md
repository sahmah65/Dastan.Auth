# ADR-0011 — Dotnet and contract bootstrap

Status: Proposed | 2026-12-02

## Context
Phase 1 repository baseline and production-grade engineering practices.

## Decision
Target .NET 10 LTS/C# 14, use SLNX and CLI-compatible build. Begin with authentication contracts and a dedicated unit test project; postpone runtime and adapter projects.

## Alternatives considered
Start all module projects or target the newest STS release.

## Consequences
Initial package versions and SDK policy require local restore and review; compatibility is not yet proven.
