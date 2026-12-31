# Demo and individual defense

> _Client (not a team member): İsmail Esat Uluöz (220316041), Lab Coordinator._

## 15-minute demonstration

| Time | Segment | Evidence |
|---|---|---|
| 0:00–1:30 | Client problem, scope, and MVP boundary | `docs/srs.md`, `docs/final-report.md` |
| 1:30–4:00 | Eligibility form: valid, missing, and expired training | `/Eligibility`, `docs/test-report.md` |
| 4:00–6:00 | Person profile and printable pass | `/Persons/Details/{id}`, `/Eligibility/Pass` |
| 6:00–8:00 | Exception request, Coordinator approval, 14-day limit, self-decision block | `/Exceptions`, `docs/change-log.md` |
| 8:00–9:30 | Reports, notifications, management, API, CSV import | `/Reports`, `/Notifications`, `/Manage`, `/swagger`, `/TrainingRecords/Import` |
| 9:30–11:00 | TDD cycle and coverage | `docs/tdd-evidence.md`, `docs/test-report.md` |
| 11:00–12:30 | CI failure and correction; release and rollback | `docs/ci-history.md`, `docs/deployment-evidence.md` |
| 12:30–14:00 | Requirement change and process improvement | `docs/change-log.md`, `docs/process-improvements.md` |
| 14:00–15:00 | Limitations and close | `docs/final-report.md` |

## Normal and boundary cases to show

- Eligible person with all required trainings.
- Missing training and expired training.
- Training expiring exactly on the check date.
- Exception longer than 14 days rejected.
- Student cannot approve their own exception; non-Coordinator cannot approve.
- Unauthenticated `/Audit/Export` returns 302.
- CSV import with one valid row and one invalid row.

## Individual defense

### Hakan Davdav — 220316066 — DevOps and delivery

**Show:** release workflow, image tag, health, rollback rehearsal, CI failure correction.

**Questions to prepare:**
- Why is `ci / build-test` the required check?
- How does the release workflow tie the image to a source revision?
- What happened when the v1.4 image push failed, and how was it corrected?
- How did the rollback rehearsal handle the database schema?

**Evidence:** PRs #58, #59, #63, #85; `docs/deployment-evidence.md`, `docs/ci-history.md`.

### Beşir Seçilmiş — 220316030 — testing and quality

**Show:** coverage gate, repository/smoke tests, fault-injection diagnostic, defect learning.

**Questions to prepare:**
- Why did DataAccess coverage start at 0%, and how was it fixed?
- Which test catches the expiry boundary fault?
- What is the difference between the RED evidence and a broken main branch?
- Which defect changed a test or pipeline policy?

**Evidence:** PR #58, `docs/quality-gates.md`, `docs/defects.md`, `docs/fault-injection.md`.

### Alihan Esentaş — 220316034 — requirements and client

**Show:** SRS, client feedback, CR-01/CR-02, customer feedback v1.4, evidence index.

**Questions to prepare:**
- How was the chemistry waste requirement elicited and validated?
- How did the 14-day exception rule change the acceptance criteria?
- How was the v1.4 customer feedback prioritized and traced to PRs?
- Where is the release source revision recorded?

**Evidence:** `docs/srs.md`, `docs/client-meetings.md`, `docs/change-log.md`, `docs/customer-feedback-v14.md`, `docs/evidence-index.md`.

### Mahmut Esat Kocabey — 210316062 — design and UI

**Show:** eligibility/exception screens, person profile/pass, dashboard, desktop theme, responsive/print behavior.

**Questions to prepare:**
- How does the UI show missing versus expired training?
- How is the printable pass tied to an audit entry?
- How was the Windows-inspired theme kept accessible and responsive?
- Which UI acceptance gap changed the Definition of Done?

**Evidence:** PRs #69, #77, #78, #83, #85; `docs/ui-completion.md`, `docs/visual-refresh-v15.md`.

## Traceability example

| Requirement | Implementation | Test | Release |
|---|---|---|---|
| US-03 eligibility | `EligibilityController`, `EligibilityService` | `EligibilityServiceTests`, `SmokeTests` | v1.3–v1.6 |
| US-05 exception approval | `ExceptionsController`, `ExceptionApprovalService` | `ExceptionApprovalServiceTests`, `ExceptionApprovalDurationTests` | v1.0–v1.6 |
| CR-01 chemistry waste | `DbSeeder.EnsureChemistryWasteRequirementAsync` | `ChemistryLabSeedTests` | v0.3–v1.6 |
| CR-02 14-day limit | `ExceptionApprovalService` | `ExceptionApprovalDurationTests` | v0.3–v1.6 |
| Customer v1.4 profile/pass | `PersonsController.Details`, `EligibilityController.Pass` | `SmokeTests` | v1.4.1–v1.6 |
