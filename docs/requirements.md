# Requirements

Status values: Draft, Ready, In progress, Done.

## User stories

| ID | Requirement | Source | Priority | Status | Verification |
|---|---|---|---|---|---|
| US-01 | Maintain training types and training records with completion and expiry dates. | İsmail, 2026-12-07 | P0 | Ready | Unit and integration tests |
| US-02 | Maintain lab categories and the trainings they require. | İsmail, 2026-12-07 | P0 | Ready | Unit and integration tests |
| US-03 | Check whether a person is eligible for a lab category on a date. | İsmail, 2026-12-07 | P0 | Ready | Unit and acceptance tests |
| US-04 | Remove eligibility when a training expires and list trainings expiring within 30 days. | İsmail, 2026-12-07 | P1 | Ready | Unit and acceptance tests |
| US-05 | Allow only the coordinator to approve time-limited exceptions. | İsmail, 2026-12-07 | P1 | Ready | Unit and acceptance tests |
| US-06 | Record who did what and when in an audit history. | İsmail, 2026-12-07 | P1 | Ready | Integration tests |

## Non-functional requirements

| ID | Requirement | Priority | Status | Verification |
|---|---|---|---|---|
| NFR-01 | Eligibility query p95 under 200 ms for 1000 people and 5000 records. | P2 | Draft | Performance test |
| NFR-02 | Important actions are auditable. | P0 | Ready | Integration tests |
| NFR-03 | The MVC interface is usable on a desktop browser. | P1 | Draft | Manual demo |
| NFR-04 | Exception approval is restricted by role. | P0 | Ready | Unit and acceptance tests |

## Acceptance notes

- US-03: a person is eligible only when every required training is valid on the check date.
- US-03: a training that expires on the check date is still valid.
- US-04: expired training blocks access and appears in the expiry review.
- US-05: a student cannot approve their own exception.
- US-06: an audit entry is created for approvals, rejections, and revocations.

## Traceability

Issue and pull request links are added as the stories are implemented.
