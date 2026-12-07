# Architecture decisions

## ADR-001 — Layered solution

Use separate projects for domain/shared types, data access, business rules, and the MVC
presentation layer.

**Status:** Accepted.

## ADR-002 — PostgreSQL with EF Core migrations

Use PostgreSQL 16 and EF Core migrations for schema changes. Seed data is synthetic.

**Status:** Accepted.

## ADR-003 — ASP.NET Core MVC

Use ASP.NET Core MVC with Razor views and Bootstrap for the user interface.

**Status:** Accepted.

## ADR-004 — Docker, GHCR, and Cloudflare Tunnel

Build the application as a container, publish images to GHCR, and expose the deployment through a
Cloudflare Tunnel.

**Status:** Accepted.

## ADR-005 — Branch and pull request workflow

Use short-lived branches, pull requests, one approval, and a green CI check before merging. Use merge
commits, not squash merges.

**Status:** Accepted.

## ADR-006 — Synthetic data only

Do not store real personal data. Seed data uses example addresses and names.

**Status:** Accepted.
