# Security checks

Date: 31 December 2026

## Workflows

- `codeql.yml` runs CodeQL analysis for C# on pushes, pull requests, and a weekly schedule.
- The dependency-review action is not enabled because the repository dependency graph is off and the available token cannot change security settings. The vulnerable-package scan remains the dependency gate.
- `security.yml` builds the image, runs a Trivy high/critical scan, uploads SARIF, and publishes an SPDX SBOM artifact.

## Application controls

- Cookie authentication with a demo sign-in.
- `[Authorize]` on the profile page and the audit export.
- Anti-forgery validation on the login, logout, exception, and exception API POST actions.
- CSP, HSTS in production, `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, and `Permissions-Policy`.
- No secrets are committed; deployment secrets live under `/root/engineering/docker/secrets.env`.

## Known findings

The Testcontainers dependency chain brings SSH.NET 2023.0.0, System.Net.Http 4.3.0, and System.Text.RegularExpressions 4.3.0 into the Testing project. The vulnerable-package scan reports them as high severity transitive findings. They are test-only dependencies and remain documented until Testcontainers updates its graph.
