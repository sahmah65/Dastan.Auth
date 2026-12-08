# ADR-0015 — Globalization, localization and calendar semantics

Status: Proposed implementation approach; bilingual requirement agreed | 2026-12-05

## Context

Dastan Auth must support Persian and English, automatically adapting writing direction and displayed calendar. Security semantics must remain independent of UI language.

## Decision

- Initial presentation profiles: `fa-IR` (RTL, Solar Hijri/Persian calendar, Persian display digits) and `en-US` (LTR, Gregorian calendar, Latin display digits). English regional profile and fallback are proposed defaults, not a constraint on future cultures.
- Resolve supported culture from explicit user selection, saved preference, deployment default and supported browser preference according to a documented precedence. Propose user selection > saved preference > supported browser preference > configured fallback. Persist preference; never treat it as identity/tenant evidence. Apply culture per request/circuit, not globally per user.
- Set document `lang` and `dir` from the resolved presentation profile. Use CSS logical properties, accessible controls, bidirectional isolation for mixed-direction text, and LTR presentation for technical identifiers where appropriate. Do not reverse strings manually.
- Use ASP.NET Core localization, stable resource keys and `.resx` resources for product labels. Localizable administrator-authored metadata will have stable semantic keys and translated labels with a defined fallback. Keep initial provider descriptor a single Unicode display label; localized label selection belongs to the future presentation projection.
- Explicitly configure and verify calendar formatting, digit rendering, date picking, parsing and round-tripping on supported platforms. Do not assume changing culture alone switches a third-party date picker or digits. Accept supported Persian, Arabic-Indic and Latin digits for appropriate UI numeric/date inputs after validation; never normalize protocol identifiers, secrets or passwords using UI rules.
- Represent absolute security instants canonically in UTC (prefer DateTimeOffset at boundaries), date-only facts as DateOnly where appropriate, and machine payloads using invariant ISO 8601 Gregorian representations. Display time zone is a separate preference. Never store formatted date strings as security state.
- Calendar periods in policies explicitly identify the business calendar, business time zone when relevant, and end-of-month/leap behavior. Changing UI language or display calendar must not affect policy evaluation. An elapsed duration is distinct from a calendar period.
- Keep foundational contracts framework-free and culture-independent. Technical exception messages are not user-facing messages; translate structured error codes at the presentation boundary when those contracts are introduced.
- No globalization-invariant mode for hosts that require Persian and English; test the actual Windows/Linux/container globalization data and time-zone availability.

## Alternatives

Translate only at the end; store calendar-formatted dates; infer policy calendar from current culture. Rejected because they introduce semantic drift, unsafe comparisons and expensive rework.

## Consequences

Localized UI, domain-authored metadata, audit display and policy rendering require dedicated tests. No UI framework or calendar package is added to AUTH1-01. Calendar input/rendering is not yet implemented.

## Validation

See [localization specification](../design/localization.md). Unit 01 verifies Persian labels and culture-independent provider keys; full UI, calendar and policy acceptance remain future milestones.
