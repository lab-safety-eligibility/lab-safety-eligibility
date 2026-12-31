# API and CSV import

Date: 31 December 2026

## Eligibility API

`GET /api/eligibility?personId={id}&labId={id}&date={yyyy-MM-dd}`

Returns the eligibility result, missing training type ids, and expired training type ids. Swagger is available at `/swagger`.

## Exception decisions

- `POST /api/exceptions/{id}/approve` requires a Coordinator cookie and an anti-forgery token.
- `POST /api/exceptions/{id}/reject` requires a Coordinator cookie and an anti-forgery token.
- The API reuses the same duration and self-decision rules as the MVC screens.

## CSV import

- Page: `/TrainingRecords/Import` for Coordinator and Technician users.
- Header: `PersonEmail,TrainingType,CompletedOn`.
- Date format: `yyyy-MM-dd`.
- Invalid rows are reported by line; valid rows are imported and audited.

Example:

```csv
PersonEmail,TrainingType,CompletedOn
ayse.yilmaz@example.test,Lab Safety Basics,2026-12-01
```
