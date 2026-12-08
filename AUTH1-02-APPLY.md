# AUTH1-02 — Apply and validate

2026-12-07. Additive source and documentation package, based on AUTH1-01 and the AUTH1-02 design. No project/solution/CPM edits. First ensure the previously supplied AUTH1-02 design package is present (capabilities.md, ADR-0016, capability validation plan, business-calendar-contexts.md). Extract the contents of this ZIP into the existing repository root. Review filenames before extraction if you have already added similarly named files locally. The package does not modify existing files. ADR-0017 and ADR-0018 numbering assumes those numbers are unused; adjust if needed.

The production source belongs under the existing Authentication.Contracts project; tests belong in the existing Authentication.Contracts.UnitTests project. SDK-style globbing includes them automatically. IdentityDomainId remains only in Identity.Contracts. Do not create a second copy, new project, or additional PackageReference. No Docker services needed.

```powershell
dotnet restore Dastan.Auth.slnx --locked-mode
dotnet build Dastan.Auth.slnx --configuration Release --no-restore
dotnet test Dastan.Auth.slnx --configuration Release --no-build --no-restore
```

If locked restore fails, inspect the cause rather than disabling lock enforcement. This patch introduces no dependency change. If previous intentional changes require a lock update, review the regenerated files before committing.

Review and update the ADR index, documentation navigation and solution items as appropriate. Confirm AUTH1-02 design approval and record actual test results in the validation plan. ADR-0017/0018 remain proposed refinements. No live repository changes were performed.

```powershell
git status
git add src/ tests/ docs/ AUTH1-02-APPLY.md
git diff --cached --check
git diff --cached --stat
git commit -m "feat(auth): implement provider capability metadata contracts"
git push
```

Local acceptance: locked restore, Release build with analyzers, all existing/new tests pass, architecture documentation aligned, no new dependencies, no duplicate types. Full configuration validator, runtime registration, eligibility and Colloquy integration are explicitly deferred. Next: AUTH1-03 Routing design after local validation.
