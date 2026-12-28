# Pairing log

| Date | Pair | Issue | What we learned |
|---|---|---|---|
| 2026-12-08 | Esat + Hakan | #17 | Load the lab requirements in the service and keep the pure rule testable. |
| 2026-12-10 | Beşir + Alihan | #15 | Expiry belongs to the record; derive it from the training type's validity period. |
| 2026-12-10 | Beşir + Alihan | #16 | Category requirements need a repository that includes the training type navigation. |
| 2026-12-18 | Beşir + Esat | #18 | The 30-day window is a service filter; include the boundary and exclude expired records. |
| 2026-12-18 | Alihan + Hakan | #19 | Role checks belong in the approval service; self-approval is a separate rule. |
| 2026-12-23 | Alihan + Esat | #20 | Audit recording is a thin service over the repository; keep the entry shape explicit. |
| 2026-12-26 | Beşir + Hakan | #36 | The seeder must be idempotent for existing databases; restore the chemistry waste requirement on startup. |
| 2026-12-26 | Alihan + Esat | #37 | A 14-day maximum keeps exceptions time-limited; validate before changing status. |
| 2026-12-26 | Beşir + Hakan | #34 | Keep filtering and pagination in a query service; return a paged result with the total count. |
| 2026-12-28 | Alihan + Esat | #35 | CSV export needs a header, one row per entry, and escaping for commas and quotes. |
| 2026-12-28 | Alihan + Esat | #34/#35 | Keep the UI thin; the query and export services carry the logic. |
| 2026-12-28 | Esat + Hakan | #47 | Keep the dashboard read-only and use direct queries for the counts. |
| 2026-12-28 | Hakan + Beşir | QG-04 | Formatting and vulnerable-package checks are cheap enough to run on every PR. |
| 2026-12-28 | Esat + Alihan | QG-06 | Responsive tables, empty states, and a skip link cover the first accessibility pass. |

## Notes

- Add an entry after each pairing session.
- Keep it short: what changed, what was tricky, what to remember.
