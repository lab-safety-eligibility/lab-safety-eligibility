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
- UI: eligibility, training records, audit, dashboard, and navigation.
- Quality: formatting and vulnerable-package checks in CI; UI polish and accessibility pass.
- CI/CD: build and test on pull requests; releases v0.1, v0.2, v0.3, and v1.0; public GHCR images; Docker and Cloudflare deployment.

## Architecture

- `Shared`: entities, enums, and repository interfaces.
- `Business`: eligibility, category, expiry, exception, audit, query, and export services.
- `DataAccess`: EF Core, PostgreSQL, repositories, migrations, and seeding.
- `Presentation`: ASP.NET Core MVC controllers and Razor views.
- `Testing`: xUnit, Moq, and one Testcontainers PostgreSQL integration test.

The eligibility rule is pure and reusable. Services compose repositories, and the chemistry upgrade is idempotent at startup.

## Quality

- 16 tests: 15 unit tests and 1 Testcontainers integration test.
- The required `ci / build-test` check runs on every pull request.
- Branch protection requires one review and a green build before merge.
- Formatting and vulnerable-package checks run through `scripts/check-quality.sh`; the current transitive Testcontainers vulnerabilities are documented.
- Known gaps: the 80% coverage gate, automated smoke/E2E tests, CodeQL, container scan/SBOM, load test, backup/restore rehearsal, and the WCAG audit are still pending.

## Deployment

- The v1.0 image is deployed through the Docker Compose stack and Cloudflare Tunnel.
- `https://labeligibility.hakandavdav.dev/health` returns HTTP 200.
- The post-v1.0 dashboard, quality, and UI improvements are on main; a v1.1 release is optional.

## Post-v1.0 improvements

- US-09 dashboard merged (#48).
- Formatting and vulnerable-package quality gates wired (#49).
- Responsive tables, empty states, skip link, and pagination aria-current (#50).

## What we learned

- Small TDD steps and reviews outside the author pair kept the code stable.
- Scope growth needs a must-have/stretch split; the final week was compressed.
- Starting the UI earlier would have reduced the pressure at the end.
- Branch sync before review avoids last-minute merge friction.
