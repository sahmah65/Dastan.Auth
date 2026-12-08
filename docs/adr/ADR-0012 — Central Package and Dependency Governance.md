# ADR-0012 — Central Package and Dependency Governance

**Status:** Proposed

## Context

Dastan Auth is a reusable modular security infrastructure expected to contain multiple projects with different responsibilities and technology dependencies.

Uncontrolled package version management may introduce compatibility problems, security vulnerabilities, unnecessary coupling and maintenance overhead.

## Decision

- Use NuGet Central Package Management through a repository-level `Directory.Packages.props` file.
- Define package versions centrally.
- Declare package references only in projects that require them.
- Disable project-level package version overrides by default.
- Maintain package lockfiles for reproducible repository builds.
- Use locked package restoration in continuous integration.
- Enable NuGet vulnerability auditing.
- Introduce external dependencies incrementally, based on demonstrated requirements.
- Keep foundational contract projects free of unnecessary external dependencies.
- Defer central transitive pinning until a justified requirement arises.

## Alternatives considered

- Independent package version management in each project.
- Unrestricted project-level version overrides.
- Registering all anticipated infrastructure dependencies during solution initialization.

## Consequences

Centralized package management simplifies dependency maintenance, coordinated upgrades and security reviews.

Package upgrades must be reviewed and validated against the affected projects.

Centralized version management does not replace architectural dependency rules or package compatibility testing.

## Validation

- Projects use centrally defined package versions.
- Unauthorized version overrides are rejected.
- Locked restoration succeeds for committed dependency graphs.
- Dependency changes pass compilation, tests and vulnerability auditing.
- Architecture tests verify prohibited project dependencies when the relevant module boundaries are introduced.