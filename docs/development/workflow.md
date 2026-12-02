# Engineering workflow

Status: proposed implementation baseline | 2026-12-02

> Design -> review -> implement with tests -> integrate -> verify -> document -> commit/push.

## Per unit

1. Record purpose, ownership, inputs/outputs, trust boundary, failure semantics, invariants, UX impact and acceptance scenarios in the relevant design document. Update an ADR for a significant architectural choice; supersede accepted ADRs rather than silently replacing their rationale.
2. Review the design before writing production code. Write tests for behavior/invariants before or alongside implementation. Use deterministic time and fixtures; test outcomes rather than implementation details.
3. Build, run unit tests, review static analysis and dependencies, and update documentation. Integrate small increments; do not defer all integration checks to a milestone end.
4. Inspect git diff, commit a coherent change, push to a feature branch and review before merge. Do not commit secrets, local databases, generated output or real customer data.

## Test layers

| Layer | When | Purpose |
|---|---|---|
| Unit | Each unit | Pure behavior, negative cases, boundaries and failures; no Docker |
| Contract / architecture | As contracts stabilize | Compatibility, consumers, prohibited dependencies and public surface |
| Integration | When a boundary is implemented | Actual database/provider/host interactions; isolated disposable resources |
| End-to-end/security | Milestones | Complete workflows, abuse cases, isolation, revocation and recovery |
| Performance | Relevant milestones | Representative load, contention and latency budgets |

Use xUnit as the initial runner. The scaffold uses a conservative xUnit 2/VSTest package set; verify restore and audit, review package versions and consider xUnit v3 before first implementation. Do not count empty suites as passing. Use Testcontainers for .NET when actual external integrations exist; use dedicated fresh databases/volumes and dynamically mapped ports, never the persistent developer database. ASP.NET Core WebApplicationFactory can be used for integration tests when a host exists. Unit tests cannot prove protocol, database, distributed concurrency or deployment guarantees.

## Build and initial checks (repository root)

```powershell
 dotnet --info
 dotnet restore Dastan.Auth.slnx
 dotnet build Dastan.Auth.slnx --no-restore
```

Commit generated `packages.lock.json` files after reviewing them. Then use:

```powershell
 dotnet restore Dastan.Auth.slnx --locked-mode
 dotnet build Dastan.Auth.slnx -c Release --no-restore
 dotnet test Dastan.Auth.slnx -c Release --no-build --no-restore
 dotnet list Dastan.Auth.slnx package --vulnerable --include-transitive
```

At scaffold stage there are no test cases, so test execution cannot establish readiness. Check expected test counts and test result artifacts in CI when tests exist. A vulnerability listing alone is not a gate; triage vulnerabilities and configure CI to fail on disallowed findings. Add a CI pipeline after remote hosting is selected, with locked restore, builds, tests and appropriate security checks; do not commit a vendor-specific pipeline before deciding the host.

## Git bootstrap (new local repository only)

```powershell
 git init -b main
 git status --short
 git add .
 git diff --cached --check
 git diff --cached --stat
 git commit -m "chore: establish Dastan Auth solution and phase 1 design baseline"
```

Review the full staged diff before committing. Create an empty private remote in the chosen Git hosting platform and use its actual URL with `git remote add origin <url>` then `git push -u origin main`. Never force-push an existing branch. If this is an existing repository, do not reinitialize it; merge the scaffold on a reviewed branch. Protect main and require checks/review once configured. Suggested branch: `feature/authentication-contracts`.

## Eight authentication milestones

1. Contracts (current): unit and consumer conformance tests.
2. Local authentication: real local sign-in/recovery controls, store/host integration tests.
3. Session lifecycle: revocation, expiry and backend enforcement.
4. OIDC: real Keycloak reference environment and protocol failure tests.
5. Credential renewal: rotation, crash ambiguity, replay and concurrency tests.
6. Assurance: mapping, evidence age, step-up and re-evaluation.
7. Provider routing: mixed provider isolation and configuration races.
8. Distributed authentication: cross-node security state, keys, revocation and failure/load tests.

Threat modeling and documentation continue throughout. Contract-only Phase 1 is not a working authentication system or a production release.
