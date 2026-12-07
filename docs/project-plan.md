# Lab Safety Eligibility — Delivery Plan

## Scope

Build a small ASP.NET Core MVC application that checks whether a person may access a laboratory
category based on valid safety training records.

User stories:

- US-01: training types and training records with validity periods.
- US-02: lab categories and their required trainings.
- US-03: eligibility check on a given date.
- US-04: expiry handling and a 30-day expiry list.
- US-05: time-limited exceptions approved by a coordinator.
- US-06: audit history.

Change requests:

- CR-01: chemistry labs additionally require Chemical Waste Management training.
- CR-02: maximum duration for exceptions.

## Team

| Person | Responsibility |
|---|---|
| Hakan Davdav | GitHub, CI/CD, Docker, release, deployment |
| Beşir Seçilmiş | Test strategy, TDD evidence, coverage, defects, risks |
| Alihan Esentaş | Requirements, SRS, change log, traceability, customer communication |
| Mahmut Esat Kocabey | Design, architecture, UML, UI/UX consistency |

Customer: İsmail Esat Uluöz, Lab Coordinator. Alihan relays customer feedback into issues and
comments.

## Stack

- .NET 8
- ASP.NET Core MVC with Razor and Bootstrap
- EF Core with Npgsql
- PostgreSQL 16
- xUnit, Moq, Coverlet, Testcontainers
- Docker, Docker Compose, GitHub Actions, GHCR

## Working agreement

- Work happens on short-lived branches.
- Every change goes through a pull request.
- A reviewer outside the author pair approves.
- CI must be green before merge.
- Merge commits are used; squash merges are not.
- TDD commits are marked `[RED]`, `[GREEN]`, and `[REFACTOR]`.
- Pair commits include `Co-authored-by`.

## Iterations

| Date | Iteration | Focus |
|---|---|---|
| 7-13 Dec | Iteration 1 | training records, lab categories, eligibility rule, MVC pages, v0.1 |
| 14-20 Dec | Iteration 2 | expiry, exception approval, integration tests, deploy, v0.2, CR-01 |
| 21-27 Dec | Iteration 3 | CR-01 implementation, audit, CR-02, acceptance tests, rollback, v0.3 RC |
| 28-30 Dec | Final | v1.0, final report, evidence index, demo |

## Evidence

- issues and pull requests for every story
- TDD commits and CI runs
- release tags and container images
- test reports and coverage
- requirements, diagrams, decisions, risks, pairing log, and retrospectives under `docs/`
