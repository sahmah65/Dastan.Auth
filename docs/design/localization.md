# Bilingual experience and calendar semantics

Status: Requirement accepted; implementation details proposed | 2026-12-05

Related: [ADR-0015](../adr/ADR-0015-globalization-localization-and-calendar-semantics.md).

## Profiles

| Profile | Language | Direction | Default calendar | Digits |
|---|---|---|---|---|
| fa-IR | فارسی | rtl | Solar Hijri | Persian |
| en-US | English | ltr | Gregorian | Latin |

The presentation profile controls display and parsing only. The business calendar, business time zone and security clock are independently governed. UI language is not authorization evidence.

```mermaid
flowchart TD
    P[Language preference] --> L[Supported presentation profile]
    L --> R[Localized resources and labels]
    L --> D[Document direction and layout]
    L --> C[Calendar-aware display and input]
    C --> V[Canonical typed values]
    B[Explicit business calendar and time zone] --> E[Policy evaluation]
    V --> E
    T[Trusted evaluation time] --> E
```

Only canonical typed values enter policy evaluation. Changing the presentation profile cannot change the business calendar or evaluation time. For an employment policy, six calendar months must use the declared calendar and end-of-month convention, not an approximation in days. For session expiration, compare absolute instants, not localized dates.

## Design requirements

Use language tags and HTML dir on the document, logical CSS properties and isolated technical values. Preserve Persian Unicode text including normal zero-width non-joiners. Treat arbitrary user-authored labels as untrusted display data: encode on output, safely isolate bidirectional content, and review control-character policy at the presentation boundary. Never embed labels in executable expressions. Support accessible RTL navigation, dialogs, tables, date pickers, validation, policy previews, audit exports and mixed Persian/English text. Do not assume native digit shaping or date pickers honor culture automatically. Evaluate third-party components before adopting them.

Localization resources contain product strings; user-authored semantic metadata translations are separate. Localized labels never define identifier equality. Missing translations use a defined fallback without changing meaning. Security errors use safe localized messages derived from stable codes, not raw exception text. Technical audit payloads remain invariant and can be rendered for an authorized viewer in either culture.

## Acceptance scenarios

| ID | Scenario | Expected | Stage |
|---|---|---|---|
| LOC-01 | Change language | Labels, lang, dir and calendar change consistently | UI |
| LOC-02 | Reopen application | Saved supported preference restored | UI |
| LOC-03 | Unknown language | Configured supported fallback | UI |
| LOC-04 | Mixed Persian and technical IDs | Readable layout, safe isolation, no identifier mutation | UI |
| LOC-05 | Nowruz and Esfand leap-year boundary | Correct conversion and validation | UI/calendar |
| LOC-06 | Persian/Gregorian date entry round trip | Same canonical date | UI/calendar |
| LOC-07 | Persian/Arabic-Indic/Latin numeric input | Valid input maps to the same typed value | UI |
| LOC-08 | Switch language during policy simulation | Same result for same canonical inputs | Policy |
| LOC-09 | Six Persian vs Gregorian calendar months | Explicit declared semantics retained on language change | Policy |
| LOC-10 | Session expiry across midnight/time zones | Same expiration instant in both languages | Sessions |
| LOC-11 | Provider identifier equality under fa-IR/en-US/tr-TR | Same equality and validation | AUTH1-01 |
| LOC-12 | Persian provider display label | Preserved without affecting security identity | AUTH1-01 |
| LOC-13 | Missing localized error resource | Safe fallback, no sensitive exception content | UI |
| LOC-14 | Keyboard/assistive navigation in RTL | Correct focus and accessible labels | UI |
| LOC-15 | Windows and Linux globalization | Correct supported calendars, digits and time-zone data | Integration |

No UI implementation is included in AUTH1-01. Later host integration will select supported calendars and locale data explicitly and validate the actual rendering and input components.

References: [ASP.NET Core Blazor localization](https://learn.microsoft.com/aspnet/core/blazor/globalization-localization?view=aspnetcore-10.0), [.NET calendars](https://learn.microsoft.com/dotnet/standard/datetime/working-with-calendars).
