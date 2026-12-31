# Quality gates

Last updated: 31 December 2026

## Automated checks

| Gate | Evidence |
|---|---|
| Unit and integration tests | 43 tests pass locally and in CI |
| Coverage | Business 92.2%, DataAccess 95.4%; the CI gate requires 80% line coverage for both |
| Formatting | `dotnet format whitespace LabSafety.sln --verify-no-changes --no-restore` |
| Vulnerable packages | `dotnet list package --vulnerable --include-transitive` |
| Smoke pages | `/`, `/Eligibility`, `/TrainingRecords`, `/Audit`, `/health`, management, reports, notifications, and import pages |
| Role checks | `/Account/Profile`, `/Audit/Export`, `/Reports`, `/Notifications`, and management pages require sign-in; management is Coordinator-only |
| Anti-forgery | Login and exception API POSTs without a token are rejected |
| Security headers | CSP, HSTS, X-Content-Type-Options, X-Frame-Options, Referrer-Policy, Permissions-Policy |
| Performance baseline | 1,000 eligibility records under 100 ms locally |
| Load check | 200 requests at 50 concurrent; p95 83.5 ms on v1.3 against the deployed eligibility page |
| Backup and restore | PostgreSQL dump restored to a scratch database; 4 persons, 8 records, and 1 audit entry matched |
| Accessibility markers | 8 checks passed on the deployed pages |
| CodeQL | Passes; it caught the API CSRF gap before release |
| Dependency review | Blocked by repository settings; the vulnerable-package scan is the fallback |
| Container scan and SBOM | Trivy and SPDX SBOM workflow added and passing |
| Integration database | Testcontainers PostgreSQL 16 |

## Commands

```bash
dotnet test LabSafety.sln -c Release --collect:"XPlat Code Coverage" --results-directory TestResults
./scripts/check-coverage.sh
dotnet format whitespace LabSafety.sln --verify-no-changes --no-restore
dotnet list package --vulnerable --include-transitive
```

## Notes

- Repository and seeder tests use a shared PostgreSQL 16 container.
- The Testcontainers dependency chain still reports the known SSH.NET and System.Net.Http advisories; the finding is documented and tracked separately.
- The demo sign-in uses the configured `DemoAuth:Password` value and seeded lab accounts. Production deployments should replace it with the institution identity provider.
