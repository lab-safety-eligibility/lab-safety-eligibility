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
| Smoke pages, sign-in, anti-forgery, and headers | 15 |
| Eligibility performance baseline | 1 |
| CSV import validation | 4 |

Total: 44 tests. The suite includes PostgreSQL 16 repository and seeder tests and WebApplicationFactory smoke tests.

## Coverage

- Business: 92.2% line coverage (308/334 lines).
- DataAccess: 95.4% line coverage (578/606 lines).
- `scripts/check-coverage.sh` fails below 80% for either project.

## CI evidence

- `ci / build-test` runs on every pull request.
- Coverage, formatting, vulnerable-package, and container build checks run in the same job.
- CodeQL passes on the final API/import pull request after the CSRF fix.
- RED/GREEN runs are linked from `docs/tdd-evidence.md`.
- The integration test starts PostgreSQL 16, applies migrations, and checks the idempotent chemistry upgrade.

## Operational checks

- Load: 200 requests at 50 concurrent against `/Eligibility`; p95 106.1 ms on v1.4.1.
- Backup/restore: a custom-format dump restored to a scratch database; source and restored counts matched.
- Accessibility: eight marker checks passed; the full checklist is in `docs/accessibility-checklist.md`.

## Manual smoke checklist

- `/` loads the dashboard hero, compliance snapshot, recent checks, and audit.
- `/Eligibility` performs a person, lab, and date check; the result links to the printable pass.
- `/TrainingRecords` filters, paginates, shows status badges, and imports CSV for authorized users.
- `/Exceptions` creates a request and lets the Coordinator approve or reject it.
- `/Audit` lists entries; CSV export requires a signed-in Coordinator or Technician.
- `/Reports` shows compliance rows and exports CSV.
- `/Notifications` shows pending exceptions and read state.
- `/Manage`, `/Persons`, `/TrainingTypes`, `/LabCategories`, and `/Labs` load for the Coordinator.
- `/Persons/Details/{id}` shows the profile and the pass links.
- `/swagger` exposes the eligibility and exception API.
- `/Account/Login` signs in a seeded user; `/Account/Profile` shows the claims.
- `/health` returns `Healthy`.

## Known gaps

- A full browser E2E suite is not wired.
- The vulnerable-package scan reports high-severity transitive Testcontainers dependencies (SSH.NET, System.Net.Http, System.Text.RegularExpressions); an upgrade is a follow-up.
- Dependency review is blocked by repository settings.
- The accessibility check is marker-based; a formal screen-reader and contrast audit remains.
