# AUTH1-05 — Apply and validate

Status: Implementation prepared; local build and test gate pending | 2026-12-13

Baseline: AUTH1-04 applied, tests passed and changes committed, per developer report. Expected source baseline 328 cases; actual latest runner count was not separately reported. This package adds 18 top-level public types (six result families also contain 14 sealed case classes), 11 test classes, one test fixture and three documentation files including this guide. No existing files, projects, packages or lockfiles are changed. Expected new declared cases: 112; cumulative expected 440 if the local baseline is unchanged.

## Apply

Ensure the AUTH1-05 design documents are present. Check local changes, then extract the contents of the ZIP into `D:\source\Dastan.Auth`. Do not replace any local file with the same path without reviewing it. SDK-style projects include the new source files automatically. No Git patch or Docker services required.

```powershell
Set-Location 'D:\source\Dastan.Auth'
git status --short
dotnet restore Dastan.Auth.slnx --locked-mode
dotnet build Dastan.Auth.slnx -c Release --no-restore
dotnet test Dastan.Auth.slnx -c Release --no-build --no-restore
```

Stop if any command fails; report the diagnostic and retain strict analyzer configuration. The supplied source was inspected against the earlier archives but not compiled or executed here (no .NET SDK). Public nested case classes intentionally close the outcome hierarchy with a private base constructor; if a locally enabled analyzer reports a design warning, review it rather than disabling analyzers globally.

## Documentation

- [Implementation and traceability](docs/design/authentication/outcome-contracts-implementation.md)
- [ADR-0026 — Purposeful extension metadata and explicit registration](docs/adr/ADR-0026-purposeful-extension-metadata-and-explicit-registration.md) (proposed)
- Existing [ADR-0025](docs/adr/ADR-0025-typed-authentication-outcomes-and-ports.md), [design](docs/design/authentication/outcomes-and-ports.md), [C4-AUTH-05](docs/architecture/c4/04-code/authentication/outcome-contracts.md), [DYN-05](docs/architecture/c4/dynamic/authentication-outcome-processing.md) and [validation](docs/security/authentication-outcome-validation.md) remain authoritative. Update statuses/indexes manually after review and successful validation. Preserve local changes; no duplicate diagrams.

## Commit

```powershell
git add src/ tests/ docs/ AUTH1-05-APPLY.md
git diff --cached --check
git diff --cached --stat
git commit -m "feat(auth): implement typed authentication outcomes and capability ports"
```

Stage `Dastan.Auth.slnx` if you add solution items. Push according to your existing branch workflow. Do not mark the runtime scenarios passed: OUT-F01–F10 belong to AUTH1-06; OUT-R01–R26 require later runtime implementations. No authentication, session, credential or resource authorization behavior is implemented by this increment.
