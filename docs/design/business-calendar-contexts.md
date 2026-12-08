# Business calendar contexts — refinement to localization

Status: Proposed refinement | 2026-12-06

Extends [localization](localization.md) and ADR-0015 without changing the existing files. Developer example: shipping operations use Gregorian periods while personnel wage calculations use Solar Hijri periods in the same organization.

## Decision direction

Separate presentation profile (language, direction, displayed calendar and formatting), business temporal semantics (calendar system, period convention, applicable time zone and potentially a holiday/workday schedule), and trusted security time (absolute instants and elapsed durations). A calendar system is not the same as a working-day/holiday schedule. Gregorian and Solar Hijri are initial calendar systems. A tenant can contain multiple business calendars and schedules. A business context or operation may supply an approved default, but a calendar-dependent activated policy must resolve and pin its effective calendar semantics, including versioned schedule rules if relevant. No silent change from locale, tenant default or application settings. Exact default precedence, schedule data sources and temporal rule contracts will be designed in fact/policy units, not Authentication.Contracts.

```mermaid
flowchart LR
  L[User language] --> P[Presentation calendar and direction]
  A[Shipping context] --> G[Gregorian business periods]
  B[Payroll context] --> S[Solar Hijri business periods]
  G --> R[Versioned rule semantics]
  S --> R
  T[Trusted security clock] --> E[Evaluation]
  R --> E
  P --> V[Display and typed input conversion only]
```

## Acceptance additions

| ID | Scenario | Expected |
|---|---|---|
| CAL-01 | Shipping and payroll in one tenant | Each uses its configured business calendar |
| CAL-02 | Switch between Persian and English | Same canonical dates, business period calculations and security outcomes |
| CAL-03 | Change a business default after a policy is activated | Activated rule retains pinned semantics until governed new version |
| CAL-04 | End of month, leap years, differing business time zones | Explicit deterministic period convention; tested boundary results |
| CAL-05 | Rule needs business working days | Approved holiday/weekend schedule and revision; missing required evidence is not permission |
| CAL-06 | Session expires while UI calendar differs | Identical absolute expiration regardless of display |

No new implementation, calendar package or dependency is required for AUTH1-02.
