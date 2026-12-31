# Accessibility checklist

Date: 31 December 2026

Scope: dashboard, eligibility, training records, audit, and account pages.

| Check | Result | Evidence |
|---|---|---|
| Page language | Pass | `<html lang="en">` |
| Skip link | Pass | "Skip to content" before the header |
| Viewport and responsive layout | Pass | `width=device-width, initial-scale=1`; Bootstrap breakpoints at 576, 768, 992, and 1200 px |
| Navigation name and toggle | Pass | Toggle has `aria-label="Toggle navigation"` |
| Form labels | Pass | Person and training filters have explicit labels |
| Pagination state | Pass | Active page has `aria-current="page"` |
| Table headers | Pass | Header cells use `scope="col"` |
| Empty states | Pass | Training records and audit have text when no rows match |
| Focus visibility | Pass | Bootstrap focus styles are enabled |
| Colour contrast | Manual review | Bootstrap defaults; no custom low-contrast text was introduced |
| Screen reader walk-through | Follow-up | Not completed in this environment |

The automated marker check is `scripts/check-accessibility.sh`; it passed eight checks against the deployed pages. A full assistive-technology review remains a follow-up.
