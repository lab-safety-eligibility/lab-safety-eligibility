# Final report

## Release and source revision

- Release tag: **v1.6**
- Source revision: **`63ebaf9df804aad07899ec13b50dddb0f94d827b`**
- Release: https://github.com/lab-safety-eligibility/lab-safety-eligibility/releases/tag/v1.6
- Image: `ghcr.io/lab-safety-eligibility/lab-safety-eligibility:v1.6`
- Deployment: https://labeligibility.hakandavdav.dev/
- Health: https://labeligibility.hakandavdav.dev/health

## Team

| Name | Student ID | Role |
|---|---|---|
| Hakan Davdav | 220316066 | DevOps, CI/CD, and delivery |
| Beşir Seçilmiş | 220316030 | Test strategy and quality |
| Alihan Esentaş | 220316034 | Requirements and client communication |
| Mahmut Esat Kocabey | 210316062 | Design and UI/UX |

> _Client (not a team member): İsmail Esat Uluöz (220316041), Lab Coordinator._

## Project and scope

Lab Safety Eligibility is an ASP.NET Core MVC application for a laboratory coordinator. It tracks safety training, checks whether a person is eligible for a lab, handles time-limited exceptions, records audit history, reports compliance, and manages the reference data.

The client is İsmail Esat Uluöz (220316041), Lab Coordinator — a client, not a team member. Alihan Esentaş relayed requirements and feedback. The client was simulated as allowed by the assignment; no real meetings or statements were invented.

The delivered MVP covers a coherent end-to-end workflow:

- US-01 to US-09: training records, lab requirements, eligibility, expiry, exceptions, audit, search/filter/pagination, CSV export, and the coordinator dashboard.
- US-10 to US-14: people and role management, compliance report, notifications, eligibility/exception API with Swagger, and training-record CSV import.
- CR-01: chemistry labs require Chemical Waste Management training.
- CR-02: exceptions are limited to 14 days.
- Customer feedback v1.4: person profile, printable eligibility pass, eligibility-check audit, dashboard compliance snapshot, and status badges.
- v1.5/v1.6: a full-screen, early-2000s Windows-inspired desktop theme without Windows logos or taskbar marks.

Deferred features: physical door integration, biometric devices, email notifications, production identity provider, legal compliance certification, browser E2E, and a formal WCAG audit.

## Architecture and decisions

- `Shared`: entities, enums, repository interfaces.
- `Business`: eligibility, category, expiry, exception, audit, query, export, and CSV import services.
- `DataAccess`: EF Core, PostgreSQL 16, repositories, migrations, and seeding.
- `Presentation`: MVC controllers, Razor views, cookie authentication, API controllers, and Swagger.
- `Testing`: xUnit, Moq, Testcontainers PostgreSQL, WebApplicationFactory, and Coverlet.

Important decisions:

- XP with short iterations, pairing, TDD, refactoring, collective ownership, and CI.
- .NET 8 / ASP.NET Core MVC with Razor and Bootstrap.
- PostgreSQL 16 and EF Core migrations.
- Docker Compose, GHCR images, and a Cloudflare Tunnel.
- Protected `main`, short-lived branches, pull requests, one approval, and a required `ci / build-test` check.
- Synthetic data only; no production personal data.
- Demo cookie authentication; a real deployment should use the institution identity provider.

The detailed decisions are in `docs/decisions.md`.

## Deviations from the plan

- The six-week window was compressed; the final week carried a large share of the UI and quality work.
- The 120-commit target was met after the final scope expansion; main reached 183 commits.
- The v1.4 image publish failed with a transient GHCR blob error. The same source was published as v1.4.1 and deployed.
- Dependency review could not run because the repository dependency graph is disabled and the available token cannot change security settings. The vulnerable-package scan is the fallback.
- Browser E2E, a formal screen-reader/contrast audit, and token rotation remain follow-ups.
- The UI scope expanded after the customer asked for a profile, printable pass, dashboard clarity, and a more distinctive visual style.

## Requirement changes

- CR-01: chemistry labs additionally require Chemical Waste Management training. The seed upgrade is idempotent; the change affected US-02, US-03, tests, and UI labels.
- CR-02: exception duration is capped at 14 days. The change affected US-05, validation, tests, and the request UI.
- Customer feedback v1.4: person profile, printable eligibility pass, eligibility-check audit, dashboard compliance snapshot, training status badges, and a visual refresh.
- v1.5/v1.6: the customer-facing style changed to a full-screen early-2000s desktop theme; Windows logos, Start, taskbar, and window-control glyphs were removed.

The change records are in `docs/change-log.md` and `docs/customer-feedback-v14.md`.

## Testing and quality results

- 44 automated tests, including PostgreSQL repository/seeder tests, WebApplicationFactory smoke tests, and CSV import tests.
- Business line coverage: 92.2% (308/334 lines).
- DataAccess line coverage: 95.4% (578/606 lines).
- CI enforces 80% line coverage for Business and DataAccess.
- The 1,000-record eligibility baseline runs under 100 ms.
- The v1.6 50-concurrent load check measured p95 91.8 ms.
- Backup/restore rehearsal matched 4 persons, 8 records, 1 exception, and 0 notification reads.
- Eight accessibility marker checks pass; the full checklist is in `docs/accessibility-checklist.md`.
- CodeQL passes; it caught and corrected the API CSRF gap.
- The security workflow uploads Trivy SARIF and an SPDX SBOM.
- The fault-injection diagnostic detected the expiry-boundary change; see `docs/defects.md` and `docs/fault-injection.md`.

## Delivery and operation

- The v1.6 image is deployed with Docker Compose and Cloudflare Tunnel.
- The web container is healthy; `/`, `/Eligibility`, `/TrainingRecords`, `/Audit`, `/Account/Login`, `/swagger/index.html`, and `/health` return 200.
- Signed-in profile, exceptions, reports, notifications, management, import, and audit export return 200.
- Unauthenticated `/Audit/Export` returns 302.
- A rollback rehearsal moved the stack from v1.6 to v1.5 and back, with health 200 at each step.
- A fresh clone restored, built, and passed all 44 tests independently.
- The setup guide is `docs/setup.md`; deployment evidence is in `docs/deployment-evidence.md`.

## Open limitations

- No full browser E2E suite.
- No formal screen-reader/contrast audit.
- Dependency review is blocked by repository settings.
- Testcontainers brings test-only transitive advisories (SSH.NET, System.Net.Http, System.Text.RegularExpressions).
- Token rotation is manual and was not performed.
- The demo sign-in uses a shared password; production would use the institution identity provider.
- Physical doors, email notifications, biometrics, and legal compliance certification are out of scope.

## Process learning

- Small TDD steps and reviews outside the author pair kept the code stable.
- Pairing records and linked work were more useful than raw commit counts.
- CodeQL earned its place by catching the API CSRF gap before release.
- Coverage became meaningful only after the repository layer was tested.
- Customer feedback was most useful when it described a real workflow, such as the printed door pass.
- Scope growth needs a must-have/stretch split and an explicit Definition of Done that includes UI acceptance.
- Release recovery must include the image and the database migration, not only the source tag.

## Evidence and defense

- Evidence index: `docs/evidence-index.md`
- Contribution records: `docs/contributions.md`
- Demo: `docs/demo.md`
- Individual defense: `docs/defense.md`
- Release tag and source revision: v1.6 at `63ebaf9df804aad07899ec13b50dddb0f94d827b`

The product scope, requirements changes, testing, CI, delivery, and limitations above are supported by the linked artifacts. The remaining gaps are explicit follow-ups, not hidden claims.
