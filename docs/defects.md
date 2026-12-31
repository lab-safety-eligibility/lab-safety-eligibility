# Defect log

| ID | Symptom | Discovery | Affected behaviour | Root cause | Severity | Corrective action | Regression evidence |
|---|---|---|---|---|---|---|---|
| DEF-01 | `/Eligibility` showed policy text but no person/lab form | Acceptance review after v1.1 | US-03 eligibility check was not usable from the UI | Backend service and unit tests were delivered, but the MVC form was left as a placeholder; Definition of Done did not require a UI acceptance check | High | PR #69 wired the form, result, missing/expired names, and check audit | `EligibilityPageShowsTheCheckForm`; live form/API verification |
| DEF-02 | CodeQL reported two high-severity CSRF alerts on the exception API POST actions | CodeQL on PR #72 | A cookie-authenticated API could be called without a CSRF token | `[ValidateAntiForgeryToken]` was missing on `approve` and `reject` | High | Commit `4c24728` added anti-forgery validation; docs updated | CodeQL rerun `164031425916` passed; MVC anti-forgery smoke test |
| DEF-03 | v1.4 release failed while pushing the image | Release run `52984420069` | No v1.4 image or GitHub Release was published | Transient GHCR `blob unknown to registry` error during push | High for release | Re-tagged the same source as v1.4.1; release run `52984730745` succeeded | v1.4.1 image pulled; health 200; later v1.5/v1.6 releases succeeded |
| DEF-04 | Dependency-review action failed before analysis | PR #59 check | Dependency review was unavailable | Repository dependency graph is disabled; the available token cannot change security settings | Medium | Removed the action and documented the vulnerable-package scan as the fallback | `dotnet list package --vulnerable` runs in CI; limitation documented |
| DI-01 | Controlled diagnostic: eligibility boundary rule changed from `>=` to `>` | Fault-injection exercise on a scratch clone | A training expiring exactly on the check date became ineligible | Deliberately injected boundary fault | Controlled diagnostic | Restored the original comparison | RED: 1 failed (`IsEligible_WhenTrainingExpiresOnTheCheckDate`); GREEN: 4 passed |

## Lessons applied

- DEF-01 changed the Definition of Done to include a UI acceptance check and smoke coverage for new pages.
- DEF-02 added CodeQL and anti-forgery review to the API checklist.
- DEF-03 added a post-publish image pull check and a patch-tag retry path.
- DEF-04 is recorded as an environment limitation, not hidden as a passing gate.
- DI-01 confirms the boundary test is sensitive to a real rule change.

## Known limitations

- The Testcontainers dependency graph reports SSH.NET, System.Net.Http, and System.Text.RegularExpressions advisories. They are test-only transitive findings and remain tracked.
- No full browser E2E suite or formal screen-reader/contrast audit is included.
