# Final report

## Project

Lab Safety Eligibility is an ASP.NET Core MVC application for checking whether a person is eligible for a lab, tracking training expiry, approving time-limited exceptions, reviewing the audit history, reporting compliance, and managing the underlying reference data.

## Delivered scope

- US-01: training types and records, with expiry derived from the validity period.
- US-02: lab categories and their required trainings.
- US-03: eligibility checks with missing and expired training reporting.
- US-04: 30-day expiry list and the training records page.
- US-05: Coordinator-only exception approval with self-approval rejection.
- US-06: audit recording and audit history page.
- US-07: training record search, filter, and pagination.
- US-08: audit CSV export.
- US-09: coordinator dashboard with counts and recent audit activity.
- US-10: people and role management for Coordinators.
- US-11: compliance report by lab category with CSV export.
- US-12: expiring-training and pending-exception notifications with read state.
- US-13: eligibility and exception decision API with Swagger.
- US-14: training-record CSV import with row-level validation errors.
- CR-01: chemistry waste requirement, with an idempotent upgrade for existing databases.
- CR-02: 14-day maximum exception duration.
- Customer feedback v1.4: person profile, printable eligibility pass, eligibility-check audit, dashboard compliance snapshot, training status badges, and a visual refresh.
- UI: dashboard, eligibility form and pass, training records, import, exceptions, audit, reports, notifications, management, account, and navigation pages.
- Security: cookie sign-in, role checks, anti-forgery, CSP, HSTS, and security headers.
- Quality: coverage gate, smoke and role tests, performance baseline, load check, backup/restore rehearsal, CodeQL, Trivy scan, SBOM, and accessibility markers.
- CI/CD: build and test on pull requests; releases v0.1 through v1.6; public GHCR images; Docker and Cloudflare deployment.

## Architecture

- `Shared`: entities, enums, and repository interfaces.
- `Business`: eligibility, category, expiry, exception, audit, query, export, and CSV import services.
- `DataAccess`: EF Core, PostgreSQL, repositories, migrations, seeding, and notification read state.
- `Presentation`: ASP.NET Core MVC controllers, Razor views, cookie authentication, and API controllers.
- `Testing`: xUnit, Moq, Testcontainers PostgreSQL, WebApplicationFactory, and Coverlet.

The eligibility rule is pure and reusable. Services compose repositories, and the chemistry upgrade is idempotent at startup.

## Quality

- 44 automated tests, including PostgreSQL repository and seeder tests, WebApplicationFactory smoke tests, and CSV import tests.
- Line coverage: Business 92.2%, DataAccess 95.4%; the CI gate requires 80% for both.
- The required `ci / build-test` check runs on every pull request.
- Branch protection requires one review and a green build before merge.
- Formatting, vulnerable-package, coverage, and container build checks run in CI.
- CodeQL passes; it caught the API CSRF gap, which was fixed with anti-forgery validation.
- The container scan and SPDX SBOM workflow is in place and the security workflow passes.
- Dependency review is blocked because the repository dependency graph is off and the available token cannot change security settings; the vulnerable-package scan is the fallback.
- The 1,000-record eligibility baseline runs under 100 ms. The v1.4.1 50-concurrent load check measured p95 106.1 ms.
- The PostgreSQL backup restored to a scratch database with matching counts: 4 persons, 8 records, 1 exception, and 0 notification reads.
- Accessibility marker checks passed for language, skip link, viewport, navigation label, form labels, pagination state, and table headers.
- Main reached 177 commits; the 120-commit target is met.
- Known gaps: a full browser E2E suite, a formal screen-reader and contrast audit, the dependency graph, and manual token rotation.

## Deployment

- The v1.6 image is the final release for this delivery.
- The image is deployed through the Docker Compose stack and Cloudflare Tunnel.
- `https://labeligibility.hakandavdav.dev/health` returns HTTP 200, and the main pages were checked after deployment.
- The v1.3 image carried the completed product scope; v1.4.1 added the customer profile, pass, dashboard, and first visual refresh; v1.5 added the desktop theme; v1.6 makes it full screen and removes the Windows marks and taskbar.

## Post-v1.4 improvements

- Windows 2002-inspired desktop theme: blue title bar, beige chrome, menu bar, status bar, beveled controls, and Explorer-style tables. v1.6 removes the Windows flag, Start button, taskbar, and window controls and fills the viewport.
- Responsive and print fallbacks keep the app usable and the eligibility pass printable.

## Post-v1.3 improvements

- Person profile with training status, exceptions, and lab eligibility.
- Printable eligibility pass with a verification code.
- Eligibility checks and printed passes in the audit history.
- Dashboard compliance snapshot and recent eligibility checks.
- Valid, expiring, and expired training badges.
- Branded navigation, dashboard hero, coloured stat cards, and a focused sign-in card.

## What we learned

- Small TDD steps and reviews outside the author pair kept the code stable.
- Scope growth needs a must-have/stretch split; the final week was compressed.
- Starting the UI and quality gates earlier would have reduced the pressure at the end.
- CodeQL earned its place by catching the API CSRF gap before release.
- Customer feedback was most useful when it described a real workflow, such as the printed door pass.
- Branch sync before review avoids last-minute merge friction.
