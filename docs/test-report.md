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
| Chemistry waste seed upgrade (integration) | 1 |

Total: 16 tests, 15 unit tests and 1 Testcontainers PostgreSQL integration test.

## CI evidence

- `ci / build-test` runs on every pull request.
- RED/GREEN runs are linked from `docs/tdd-evidence.md`.
- The integration test starts PostgreSQL 16, applies migrations, and checks the idempotent chemistry upgrade.
- Formatting and vulnerable-package checks run through `scripts/check-quality.sh`.

## Manual smoke checklist

- `/` loads the dashboard shell.
- `/Eligibility` shows the eligibility rule and policy notes.
- `/TrainingRecords` filters by person and training type and paginates.
- `/Audit` lists recent entries and exports CSV.
- `/health` returns `Healthy`.

## Known gaps

- Coverage threshold and automated smoke/E2E tests are not wired yet.
- The vulnerable-package scan reports high-severity transitive Testcontainers dependencies (SSH.NET, System.Net.Http, System.Text.RegularExpressions); an upgrade is a follow-up.
- Load, SBOM, backup/restore, and accessibility audits remain stretch items.
