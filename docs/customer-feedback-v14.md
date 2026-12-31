# Customer feedback — v1.4 scope

Date: 31 December 2026

İsmail reviewed v1.3 and asked for:

- one person page with training records, exceptions, and eligibility for each lab;
- a printable pass that the lab technician can keep at the door;
- eligibility checks in the audit history;
- clearer status colours and a compliance snapshot on the dashboard.

## Implemented

- Person profile page at `/Persons/Details/{id}`.
- Print-friendly pass at `/Eligibility/Pass`.
- `EligibilityCheck` audit entries for checks and printed passes.
- Dashboard compliance bars and recent eligibility checks.
- Valid, expiring, and expired badges in the training records table.
- Visual refresh with a branded navigation, dashboard hero, coloured stat cards, and consistent cards, tables, and forms.
