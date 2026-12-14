# AUTH1-06 — Apply and validate

Baseline reported by developer: 440 passing tests; AUTH1-05 committed and pushed. The conformance design was approved by proceeding. No production files or existing docs are replaced by this additive archive.

1. Ensure the AUTH1-06 design package has been added. Extract this ZIP directly into `D:\source\Dastan.Auth` (not into a nested directory). The files are under `tests/` and `docs/`, plus this guide. No project registration or NuGet change is necessary.
2. From PowerShell in the repository root, execute the following. Stop if a command fails. Do not relax warnings-as-errors or change package versions merely to make validation pass.

```powershell
Set-Location 'D:\source\Dastan.Auth'
git status --short
dotnet restore Dastan.Auth.slnx --locked-mode
dotnet build Dastan.Auth.slnx -c Release --no-restore
dotnet test Dastan.Auth.slnx -c Release --no-build --no-restore
```

Optional focused run (after a successful build):

```powershell
dotnet test Dastan.Auth.slnx -c Release --no-build --no-restore --filter 'FullyQualifiedName~.UnitTests.Conformance.'
```

Expected: 53 new declared cases, 493 cumulative if the previous baseline is unchanged. Check actual passed, failed and skipped counts. Docker is not required. The fixture suite is not real provider or integration testing.

3. Review [the implementation notes and traceability](docs/design/authentication/contract-conformance-implementation.md). Update [the existing Phase 01 gate record](docs/development/auth1-06-phase-gate.md) manually with actual validation, SDK version, any fixes, extension-interface decision and deferred risks. Keep existing ADR/C4 indexes and update navigation without overwriting local edits. No new ADR is necessary; the recommendation applies ADR-0025 and ADR-0026. Record the resulting commit hash in the phase gate record or follow-up commit; do not insert an unverified hash.
4. Commit after successful review and validation:

```powershell
git status --short
git add tests/ docs/ AUTH1-06-APPLY.md
git diff --cached --check
git diff --cached --stat
git commit -m "test(auth): validate authentication contract conformance"
git push
```

If solution items changed, stage `Dastan.Auth.slnx` as well. If a local analyzer or test failure appears, report it so the shared baseline can be reconciled. The package was prepared without a .NET SDK; source counts and archive checks are not a build or test run. Phase 02 remains a separate design and acceptance milestone.
