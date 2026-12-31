# Test report

## Automated tests

| Area | Tests |
|---|---|
| Eligibility rule and lab service | 5 |
| Training expiry and record creation | 2 |
| Lab category requirements | 1 |
| Exception approval and maximum duration | 3 |
| Audit recording and CSV export | 3 |
| Training record query and pagination | 1 |
| Repository reads and writes | 6 |
| Seeder idempotency and chemistry upgrade | 3 |
| Smoke pages, sign-in, anti-forgery, and headers | 9 |
| Eligibility performance baseline | 1 |

Total: 34 tests. The suite includes PostgreSQL 16 repository and seeder tests and WebApplicationFactory smoke tests.

## Coverage

- Business: 95.7% line coverage (222/232 lines).
- DataAccess: 99.6% line coverage (518/520 lines).
- `scripts/check-coverage.sh` fails below 80% for either project.

## CI evidence

- `ci / build-test` runs on every pull request.
- Coverage, formatting, vulnerable-package, and container build checks run in the same job.
- CodeQL passes on the final quality-gate pull request.
- RED/GREEN runs are linked from `docs/tdd-evidence.md`.
- The integration test starts PostgreSQL 16, applies migrations, and checks the idempotent chemistry upgrade.

## Operational checks

- Load: 200 requests at 50 concurrent against `/Eligibility`; p95 24.8 ms, max 42.5 ms.
- Backup/restore: a 16.7 KB custom-format dump restored to a scratch database; source and restored counts matched.
- Accessibility: eight marker checks passed; the full checklist is in `docs/accessibility-checklist.md`.

## Manual smoke checklist

- `/` loads the dashboard.
- `/Eligibility` shows the eligibility rule and policy notes.
- `/TrainingRecords` filters by person and training type and paginates.
- `/Audit` lists recent entries; CSV export requires a signed-in Coordinator or Technician.
- `/Account/Login` signs in a seeded user; `/Account/Profile` shows the claims.
- `/health` returns `Healthy`.

## Known gaps

- A full browser E2E suite is not wired.
- The vulnerable-package scan reports high-severity transitive Testcontainers dependencies (SSH.NET, System.Net.Http, System.Text.RegularExpressions); an upgrade is a follow-up.
- Dependency review is blocked by repository settings.
- The accessibility check is marker-based; a formal screen-reader and contrast audit remains.
