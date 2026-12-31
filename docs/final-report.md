# Final report

## Project

Lab Safety Eligibility is an ASP.NET Core MVC application for checking whether a person is eligible for a lab, tracking training expiry, approving time-limited exceptions, and reviewing the audit history.

## Delivered scope

- US-01: training types and records, with expiry derived from the validity period.
- US-02: lab categories and their required trainings.
- US-03: eligibility checks with missing and expired training reporting.
- US-04: 30-day expiry list and the training records page.
- US-05: Coordinator-only exception approval with self-approval rejection.
- US-06: audit recording and audit history page.
- US-07: training record search, filter, and pagination.
- US-08: audit CSV export.
- CR-01: chemistry waste requirement, with an idempotent upgrade for existing databases.
- CR-02: 14-day maximum exception duration.
- US-09: coordinator dashboard with counts and recent audit activity.
- UI: eligibility, training records, audit, dashboard, account, and navigation pages.
- Security: cookie sign-in, role checks, anti-forgery, CSP, HSTS, and security headers.
- Quality: coverage gate, smoke and role tests, performance baseline, load check, backup/restore rehearsal, CodeQL, and accessibility markers.
- CI/CD: build and test on pull requests; releases v0.1, v0.2, v0.3, v1.0, v1.1, and v1.2; public GHCR images; Docker and Cloudflare deployment.

## Architecture

- `Shared`: entities, enums, and repository interfaces.
- `Business`: eligibility, category, expiry, exception, audit, query, and export services.
- `DataAccess`: EF Core, PostgreSQL, repositories, migrations, and seeding.
- `Presentation`: ASP.NET Core MVC controllers, Razor views, and cookie authentication.
- `Testing`: xUnit, Moq, Testcontainers PostgreSQL, WebApplicationFactory, and Coverlet.

The eligibility rule is pure and reusable. Services compose repositories, and the chemistry upgrade is idempotent at startup.

## Quality

- 34 automated tests, including repository and seeder tests on PostgreSQL 16 and WebApplicationFactory smoke tests.
- Line coverage: Business 95.7%, DataAccess 99.6%; the CI gate requires 80% for both.
- The required `ci / build-test` check runs on every pull request.
- Branch protection requires one review and a green build before merge.
- Formatting, vulnerable-package, coverage, and container build checks run in CI.
- CodeQL passes. The container scan and SPDX SBOM workflow is in place.
- Dependency review is blocked because the repository dependency graph is off and the available token cannot change security settings; the vulnerable-package scan is the fallback.
- The 1,000-record eligibility baseline runs under 100 ms. The 50-concurrent load check measured p95 24.8 ms.
- The PostgreSQL backup restored to a scratch database with matching counts: 4 persons, 8 records, and 1 audit entry.
- Accessibility marker checks passed for language, skip link, viewport, navigation label, form labels, pagination state, and table headers.
- Known gaps: a full browser E2E suite, a formal screen-reader and contrast audit, the dependency graph, and the stretch US-10 to US-14 stories. The 120-commit target was not met; main had 99 commits before the final documentation merge.

## Deployment

- The v1.2 image is the final release for this delivery.
- The image is deployed through the Docker Compose stack and Cloudflare Tunnel.
- `https://labeligibility.hakandavdav.dev/health` returns HTTP 200, and the main pages were checked after deployment.
- The v1.1 image carried the dashboard, quality, and UI work while the final quality gates were being completed.

## Post-v1.0 improvements

- US-09 dashboard merged (#48).
- Formatting and vulnerable-package quality gates wired (#49).
- Responsive tables, empty states, skip link, and pagination aria-current (#50).
- Coverage, smoke, auth, and security gates merged (#58).
- CodeQL, container scan, SBOM, load, backup, and accessibility evidence merged (#59).
- Final report and v1.2 release notes (#60).

## What we learned

- Small TDD steps and reviews outside the author pair kept the code stable.
- Scope growth needs a must-have/stretch split; the final week was compressed.
- Starting the UI and quality gates earlier would have reduced the pressure at the end.
- Branch sync before review avoids last-minute merge friction.
