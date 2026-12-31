# Process improvements

## PI-01 — Coverage gate after the DataAccess blind spot

**Before:** The first coverage baseline showed Business 95.7% but DataAccess 0% because only service tests were measured. CI collected coverage but did not fail below a threshold.

**Action:** Added PostgreSQL repository and seeder tests, a shared Testcontainers test database, and `scripts/check-coverage.sh` with an 80% line gate for Business and DataAccess. PR #58.

**After:** Business 92.2% and DataAccess 95.4%; the gate runs after the test step on every pull request. The lower Business percentage reflects the larger final scope, not a lost test.

**Evidence:** PR #58, CI run `52896417673`, `docs/quality-gates.md`.

## PI-02 — Security gate and CSRF correction

**Before:** CI ran formatting and a vulnerable-package scan. There was no CodeQL, container scan, or SBOM workflow.

**Action:** Added CodeQL, Trivy, and SPDX SBOM workflows in PR #59. CodeQL then found missing anti-forgery validation on the exception API in PR #72. Added `[ValidateAntiForgeryToken]` in commit `4c24728`.

**After:** CodeQL passes on the corrective revision; the security workflow uploads SARIF and an SBOM. The failed check is preserved as evidence rather than hidden.

**Evidence:** PR #59, PR #72, commit `4c24728`, CodeQL run `164031425916`, security run `52900994226`.

## PI-03 — UI acceptance in the Definition of Done

**Before:** The eligibility page passed backend tests but remained a placeholder, so the core workflow was not demonstrable.

**Action:** Added UI acceptance and smoke checks for new pages; delivered the eligibility form and exception screens in PR #69, then the person profile/pass in PR #77.

**After:** New pages have signed-in/unauthorized smoke coverage and the final demo follows the actual workflow.

**Evidence:** PR #69, PR #77, `docs/ui-completion.md`, `Testing/SmokeTests.cs`.

## PI-04 — Release recovery

**Before:** The first v1.4 image publish failed with a transient registry error and blocked the release.

**Action:** Kept the source revision, created a patch tag v1.4.1, and re-ran the release workflow.

**After:** The patch image was published and deployed; later releases include a pull check before deployment.

**Evidence:** Failed run `52984420069`; successful run `52984730745`; `docs/deployment-evidence.md`.
