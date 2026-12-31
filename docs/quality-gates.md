# Quality gates

Last updated: 28 December 2026

## Automated checks

| Gate | Evidence |
|---|---|
| Unit and integration tests | 34 tests pass locally and in CI |
| Coverage | Business 95.7%, DataAccess 99.6%; the CI gate requires 80% line coverage for both |
| Formatting | `dotnet format whitespace LabSafety.sln --verify-no-changes --no-restore` |
| Vulnerable packages | `dotnet list package --vulnerable --include-transitive` |
| Smoke pages | `/`, `/Eligibility`, `/TrainingRecords`, `/Audit`, `/health` |
| Role checks | `/Account/Profile` and `/Audit/Export` require a signed-in Coordinator or Technician |
| Anti-forgery | Login POST without a token returns 400 |
| Security headers | CSP, HSTS, X-Content-Type-Options, X-Frame-Options, Referrer-Policy, Permissions-Policy |
| Performance baseline | 1,000 eligibility records under 100 ms locally |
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
