# Change log

## Baseline

The baseline covers US-01 to US-06 as described in `requirements.md`.

## Iteration 1

| Date | Change | Issue | PR |
|---|---|---|---|
| 2026-12-10 | Derived training expiry | #15 | #24 |
| 2026-12-10 | Lab category requirements | #16 | #25 |

## Iteration 2

| Date | Change | Issue | PR |
|---|---|---|---|
| 2026-12-18 | 30-day expiry list | #18 | #30 |
| 2026-12-18 | Exception approval role checks | #19 | #31 |

## Iteration 3

| Date | Change | Issue | PR |
|---|---|---|---|
| 2026-12-23 | Audit recording service | #20 | #39 |
| 2026-12-26 | Chemistry waste upgrade | #36 | #40 |
| 2026-12-26 | Maximum exception duration | #37 | #41 |
| 2026-12-26 | Record search and pagination | #34 | #42 |
| 2026-12-28 | Audit CSV export | #35 | #43 |

## Final quality gates

| Date | Change | Issue | PR |
|---|---|---|---|
| 2026-12-31 | Coverage, repository tests, smoke tests, sign-in, and security headers | #52, #53, #55 | #58 |
| 2026-12-31 | CodeQL, container scan, SBOM, load, backup/restore, and accessibility evidence | #54, #56 | #59 |
| 2026-12-31 | Final report and v1.2 release | #57 | #60 |

## Final product completion

| Date | Change | Issue | PR |
|---|---|---|---|
| 2026-12-31 | Eligibility check form and exception request/decision screens | #64 | #69 |
| 2026-12-31 | People, role, training type, lab category, and lab management | #65 | #70 |
| 2026-12-31 | Compliance report and notification read state | #66 | #71 |
| 2026-12-31 | Eligibility/exception API and CSV import | #67 | #72 |
| 2026-12-31 | Final v1.3 report and release | #68 | #73 |

## Customer feedback v1.4

| Date | Change | Issue | PR |
|---|---|---|---|
| 2026-12-31 | Person profile, printable pass, and eligibility-check audit | #75 | #77 |
| 2026-12-31 | Dashboard compliance snapshot and visual refresh | #76 | #78 |
| 2026-12-31 | Final v1.4 report and release | #79 | #80 |
| 2026-12-31 | v1.4.1 image publish retry | - | - |
| 2026-12-31 | Windows 2002-inspired desktop theme | #82 | #83 |
| 2026-12-31 | Full-screen window and no Windows marks | #84 | #85 |

## CR-01 — Chemistry labs require Chemical Waste Management

| Field | Value |
|---|---|
| Requested by | İsmail Esat Uluöz, via Alihan |
| Date | 2026-12-07 |
| Reason | Chemistry labs handle chemical waste and need an additional training. |
| Affected requirements | US-02, US-03 |
| Impact | New required training for chemistry categories, seed data, tests, and UI labels. |
| Decision | Implemented in Iteration 3; the seeder upgrade is idempotent at startup and needs no schema change. |
| Status | Implemented. |

## CR-02 — Maximum exception duration

| Field | Value |
|---|---|
| Requested by | İsmail Esat Uluöz, via Alihan |
| Date | 2026-12-07 |
| Reason | Exceptions should not stay open indefinitely. |
| Affected requirements | US-05 |
| Impact | Validation on exception end date, tests, and UI. |
| Decision | Implemented in Iteration 3; maximum duration is 14 days. |
| Status | Implemented. |
