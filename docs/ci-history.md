# CI history

## Required check

`ci / build-test` runs on pushes and pull requests. It restores, builds, runs the quality script, runs the 44 tests with coverage, enforces the 80% Business/DataAccess gate, uploads test results, and builds the container image.

## Selected history

| Date | Event | Run / revision | Result |
|---|---|---|---|
| 2026-12-10 | First US-03 RED pipeline | `47930375916` | Expected failure: missing `EligibilityService` |
| 2026-12-31 | Coverage/security PR | `52896417673` | Pass; 34 tests and coverage gate |
| 2026-12-31 | Security/load/backup PR | `52897498629` | Pass; CodeQL `52897498634` |
| 2026-12-31 | API/import PR first attempt | CodeQL check `164030227766` | Failed: two CSRF alerts on exception API |
| 2026-12-31 | API/import correction | `52978182502`, CodeQL `164031425916` | Pass after commit `4c24728` |
| 2026-12-31 | Security workflow first attempts | `52898190112`, `52898961200`, `52900216884` | Failed on action resolution |
| 2026-12-31 | Direct Trivy scan | `52900994226` | Pass; SARIF and SBOM uploaded |
| 2026-12-31 | v1.4 image publish | `52984420069` | Failed: transient GHCR blob error |
| 2026-12-31 | v1.4.1 retry | `52984730745` | Pass; release and image published |
| 2026-12-31 | v1.5 release | `53023481722` | Pass |
| 2026-12-31 | v1.6 release | `53026301165` | Pass |
| 2026-12-31 | Final theme PR | `53024444608`, CodeQL `164186340157` | Pass |

## Notes

- Failed RED runs are expected TDD evidence and are not merged into `main`.
- The dependency-review action could not run because the repository dependency graph is disabled; `dotnet list package --vulnerable --include-transitive` remains the dependency gate.
- The full run history is public at https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions.
