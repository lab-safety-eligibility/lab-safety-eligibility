# Demo script

> _Client (not a team member): İsmail Esat Uluöz (220316041), Lab Coordinator._

Target: 15 minutes, followed by individual defense. The detailed defense prompts are in `docs/defense.md`.

1. **Problem and scope (1 min).** Show the dashboard and state the client need: lab access depends on valid safety training, exceptions need Coordinator approval, and decisions need an audit trail.
2. **Eligibility (2 min).** Open **Eligibility**, select a person and lab, run the check, and show the eligible/not eligible result with missing or expired trainings.
3. **Profile and pass (2 min).** Sign in as the seeded Coordinator, open a person profile, show training status, exceptions, lab eligibility, and print the pass with its verification code.
4. **Exceptions (2 min).** Create a short request, approve or reject it as the Coordinator, and show the 14-day and self-decision rules.
5. **Records and import (1 min).** Show filters, pagination, status badges, and the CSV import page.
6. **Reports and notifications (1 min).** Show category compliance and CSV export; show the pending-exception notification and mark it read.
7. **Management and API (1 min).** Show people/roles, training types, categories, labs, and `/swagger`.
8. **TDD and quality (2 min).** Show one RED/GREEN cycle in `docs/tdd-evidence.md`, the 44-test suite, 92.2% Business coverage, 95.4% DataAccess coverage, and the fault-injection result.
9. **CI and delivery (2 min).** Show the failed CodeQL check and corrective commit, the v1.6 release, health check, and rollback evidence.
10. **Close (1 min).** State limitations honestly: browser E2E, formal screen-reader/contrast audit, dependency graph, and manual token rotation.

Useful links: `docs/final-report.md`, `docs/evidence-index.md`, `docs/defense.md`, and https://labeligibility.hakandavdav.dev/.
