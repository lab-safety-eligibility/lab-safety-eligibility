# UI completion

Date: 31 December 2026

Status: complete for US-01 to US-14 and the v1.4 customer feedback. The remaining quality follow-ups are browser E2E, a formal screen-reader/contrast audit, the dependency graph, and token rotation.

## Eligibility

- Person, lab, and check-date form.
- Result banner with eligible or not eligible.
- Missing and expired training names.

## Exceptions

- Signed-in request form with a 14-day limit.
- Coordinator-only approve and reject actions.
- Self-decision rejection and audit entries.

## Person profile and pass

- Person profile with training status, exceptions, and eligibility per lab.
- Printable eligibility pass with a verification code.
- Eligibility checks and printed passes appear in the audit history.
- Visual refresh with a branded navigation, dashboard hero, and consistent cards and forms.

## Reports and notifications

- Compliance report by lab category with CSV export.
- Expiring-training and pending-exception notifications with read state.
- Coordinator and Technician access to reports.

## API and import

- Eligibility API and Coordinator exception decision endpoints.
- CSV training-record import with row-level validation errors.
- Swagger is available at `/swagger`.

## Management

- People and roles: create, edit, and delete people; assign Coordinator, Technician, Researcher, or Student.
- Training types: create, edit, and delete names and validity periods.
- Lab categories: create, edit, and delete categories and their required trainings.
- Labs: create, edit, and delete labs and their categories.
- All management actions write audit entries.

## Navigation

- Eligibility, exceptions, and the Coordinator-only manage hub are linked from the main navigation.
- Exception actions are hidden for non-Coordinator users.
