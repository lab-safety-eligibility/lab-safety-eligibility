# Evidence index

## Release and source revision

- Release tag: **v1.6**
- Source revision: **`63ebaf9df804aad07899ec13b50dddb0f94d827b`**
- Release: https://github.com/lab-safety-eligibility/lab-safety-eligibility/releases/tag/v1.6
- Image: `ghcr.io/lab-safety-eligibility/lab-safety-eligibility:v1.6`
- Image digest: `sha256:e1e67f9c66cda8df151a23b62e90ae165e1342ce81d616ce5ea902182655afbc`
- Deployment: https://labeligibility.hakandavdav.dev/
- Health: https://labeligibility.hakandavdav.dev/health
- Final evidence package: issue #86, PR #87

The repository, project board, and CI history are public. The instructor can read them without an invitation.

## Team

| Name | Student ID | Role |
|---|---|---|
| Hakan Davdav | 220316066 | DevOps, CI/CD, and delivery |
| Beşir Seçilmiş | 220316030 | Test strategy and quality |
| Alihan Esentaş | 220316034 | Requirements and client communication |
| Mahmut Esat Kocabey | 210316062 | Design and UI/UX |

> _Client (not a team member): İsmail Esat Uluöz (220316041), Lab Coordinator._

## Repository and planning

- Repository: https://github.com/lab-safety-eligibility/lab-safety-eligibility
- Project board: https://github.com/orgs/lab-safety-eligibility/projects/1
- Project plan: `docs/project-plan.md`
- Final-week plan: `docs/final-week-plan.md`
- Setup guide: `docs/setup.md`
- Risks: `docs/risks.md`
- Decisions: `docs/decisions.md`
- Change log: `docs/change-log.md`
- Retros: `docs/retros.md`
- Pairing log: `docs/pairing-log.md`

## Requirements and design

- SRS: `docs/srs.md`
- Requirements baseline: `docs/requirements.md`
- Client meetings: `docs/client-meetings.md`
- Customer feedback v1.4: `docs/customer-feedback-v14.md`
- Use case diagram: `docs/diagrams/use-case.puml`
- Class diagram: `docs/diagrams/class-diagram.puml`
- Sequence diagram: `docs/diagrams/sequence-eligibility.puml`
- State diagram: `docs/diagrams/state-exception.puml`
- Diagram notes: `docs/diagrams/README.md`

## Process and collaboration

- Contribution records: `docs/contributions.md`
- TDD evidence: `docs/tdd-evidence.md`
- Process improvements: `docs/process-improvements.md`
- Defect learning: `docs/defects.md`
- Fault-injection diagnostic: `docs/fault-injection.md`
- CI history: `docs/ci-history.md`
- Deployment and rollback evidence: `docs/deployment-evidence.md`
- Pull requests: https://github.com/lab-safety-eligibility/lab-safety-eligibility/pulls?q=is%3Apr
- Issues: https://github.com/lab-safety-eligibility/lab-safety-eligibility/issues?q=is%3Aissue

## Testing and quality

- Test report: `docs/test-report.md`
- Quality gates: `docs/quality-gates.md`
- Coverage script: `scripts/check-coverage.sh`
- Load script: `scripts/load-test.sh`
- Accessibility checklist: `docs/accessibility-checklist.md`
- Security checks: `docs/security.md`
- Backup and restore: `docs/backup-restore.md`
- API and import: `docs/api-and-import.md`
- Reports and notifications: `docs/reports-notifications.md`
- UI completion: `docs/ui-completion.md`
- Visual refresh: `docs/visual-refresh.md`, `docs/visual-refresh-v15.md`

## CI and delivery

- Actions: https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions
- Release workflow: `.github/workflows/release.yml`
- CI workflow: `.github/workflows/ci.yml`
- Security workflow: `.github/workflows/security.yml`
- CodeQL workflow: `.github/workflows/codeql.yml`
- Final v1.6 release run: `53026301165`
- Rollback rehearsal: v1.6 → v1.5 → v1.6, health 200 at each step
- Independent setup: fresh clone; restore, build, and 44 tests passed

## Defect and improvement evidence

- DEF-01: eligibility UI placeholder; fixed in PR #69.
- DEF-02: missing API anti-forgery; CodeQL finding; fixed in `4c24728`.
- DEF-03: v1.4 image publish failure; retried as v1.4.1.
- DEF-04: dependency-review limitation; vulnerable-package scan fallback.
- DI-01: controlled expiry-boundary fault detected by the boundary test.
- PI-01 to PI-04: coverage gate, security gate, UI acceptance, release recovery.

## Demonstration and defense

- Demo script: `docs/demo.md`
- Individual defense: `docs/defense.md`
- Final report: `docs/final-report.md`
- Release source revision: `63ebaf9df804aad07899ec13b50dddb0f94d827b`

## Known limitations

- No full browser E2E suite.
- No formal screen-reader/contrast audit.
- Dependency review is blocked by repository settings; the vulnerable-package scan is the fallback.
- Testcontainers reports test-only transitive advisories (SSH.NET, System.Net.Http, System.Text.RegularExpressions).
- Token rotation is manual and was not performed.
- The sign-in uses a demo shared password; production would use the institution identity provider.
- Physical door integration, email notifications, and legal compliance certification are out of scope.
