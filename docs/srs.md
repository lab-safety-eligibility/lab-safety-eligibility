# Software Requirements Specification

## 1. Purpose

This document describes the requirements for the Lab Safety Eligibility application. The application
helps the laboratory coordinator decide who may access which laboratory category based on valid
safety training records.

## 2. Scope

The system covers:

- training types and training records
- laboratory categories and their required trainings
- eligibility checks on a given date
- expiry handling and a 30-day expiry list
- time-limited exceptions approved by a coordinator
- an audit history of decisions and changes

The application is a web application with an ASP.NET Core MVC interface and a PostgreSQL database.

## 3. Stakeholders

| Stakeholder | Interest |
|---|---|
| İsmail Esat Uluöz (220316041), Lab Coordinator — _client, not a team member_ | Approves access exceptions, owns the access policy |
| Lab Technician | Maintains training records and laboratory data |
| Student / Researcher | Wants to know whether access is allowed |
| Safety Trainer | Records completed safety trainings |
| Development team | Builds and operates the system |

Alihan Esentaş is the main contact for requirements and customer feedback. Team members: Hakan Davdav (220316066), Beşir Seçilmiş (220316030), Alihan Esentaş (220316034), Mahmut Esat Kocabey (210316062).

## 4. Glossary

| Term | Meaning |
|---|---|
| Training type | A safety training with a defined validity period |
| Training record | A completed training for a person, with completion and expiry dates |
| Lab category | A group of laboratories with the same required trainings |
| Eligibility | A person has all required trainings valid on the check date |
| Exception | A time-limited approval that allows access without a missing training |
| Audit entry | A record of who did what and when |

## 5. Assumptions

- Training validity is measured in months from the completion date.
- The check date is supplied by the user or defaults to today.
- A training record is valid through its expiry date.
- Only the coordinator can approve or reject exceptions.
- Data in the system is synthetic.

## 6. Functional requirements

- FR-01: maintain training types and their validity periods.
- FR-02: maintain training records for people.
- FR-03: maintain laboratory categories and their required trainings.
- FR-04: maintain laboratories and assign them to categories.
- FR-05: check eligibility for a person and laboratory on a date.
- FR-06: list trainings that expire within 30 days.
- FR-07: request, approve, reject, and revoke exceptions.
- FR-08: record audit entries for important actions.

## 7. Non-functional requirements

- NFR-01: an eligibility check should return in under 200 ms at p95 for 1000 people and 5000 records.
- NFR-02: important actions must be auditable.
- NFR-03: the interface must be usable on a normal desktop browser.
- NFR-04: access to exception approval must be restricted by role.

## 8. Out of scope

- physical door or lock hardware
- biometric devices
- real personal data
- email notifications
- bulk CSV import
- legal compliance certification
- custom domain and TLS work beyond the Cloudflare tunnel

## 9. Change history

| Date | Change |
|---|---|
| 2026-12-07 | Initial draft |
