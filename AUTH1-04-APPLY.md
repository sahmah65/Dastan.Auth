# AUTH1-04 — Apply and validate

2026-12-12 | Additive implementation on the developer-confirmed 239 passing tests baseline.

## Apply

Ensure AUTH1-04 design docs are present (from the separate design archive). Extract this archive into `D:\source\Dastan.Auth`, preserving relative paths. Review `git status --short` before and after; do not overwrite local edits. No new project references, packages, solution or CPM changes. No Git patch or Docker services needed. SDK-style projects include the files automatically.

```powershell
Set-Location 'D:\source\Dastan.Auth'
git status --short
dotnet restore Dastan.Auth.slnx --locked-mode
dotnet build Dastan.Auth.slnx -c Release --no-restore
dotnet test Dastan.Auth.slnx -c Release --no-build --no-restore
```

Stop if any command fails. Expected 89 new cases, 328 cumulative if the previous 239 remain unchanged; record actual discovered/passed counts and analyzer results. Strict analyzers stay enabled. The preparation environment has no .NET SDK; build and tests are not independently verified. These tests are structural; none establishes actual runtime trust or resource-level access.

## Documentation

- [Implementation notes](docs/design/authentication/context-contracts-implementation.md)
- [ADR-0024 — Resource-level access enforcement](docs/adr/ADR-0024-resource-level-access-enforcement.md)
- [Payslip enforcement and 22 future acceptance scenarios](docs/security/resource-access-enforcement.md)

Merge ADR-0023/0024, C4-AUTH-04 and DYN-04 entries into your local indexes if not already present. Preserve local changes. ADR-0023 is accepted direction based on your approval; after validation, record implementation and test status in the existing design and C4 code view. Add this clarification to ADR-0023: ApplicationSessionId refers only to the application session validated as the basis of the current context, not an upstream or provider session. A direct credential may be session-linked upstream without making the current context session-origin. ADR-0024 is Proposed and awaits review; DYN-04 remains a proposed runtime flow. Do not mark deferred CTX-R or BAC scenarios passed.

After a successful gate:

```powershell
git add src/ tests/ docs/ AUTH1-04-APPLY.md
git diff --cached --check
git diff --cached --stat
git commit -m "feat(auth): implement authentication evidence and actor context contracts"
git push
```

Stage the solution file separately only if you change Solution Items. Next: AUTH1-05 typed operation outcomes and capability interfaces. No live repository changes were made by package preparation.
