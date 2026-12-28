# TDD evidence

Formal red/green/refactor cycles start in Iteration 1. The bootstrap tests below are the baseline for
the eligibility rule.

## Baseline tests

| Test | Purpose |
|---|---|
| `IsEligible_WhenAllRequiredTrainingsAreValid` | All required trainings are valid |
| `IsNotEligible_WhenARequiredTrainingIsMissing` | A required training is absent |
| `IsNotEligible_WhenARequiredTrainingIsExpired` | A required training expired |
| `IsEligible_WhenTrainingExpiresOnTheCheckDate` | Boundary: expiry date is inclusive |

## TDD cycles

| Cycle | Issue | Test | RED commit | GREEN commit | Refactor | CI run |
|---|---|---|---|---|---|---|
| US-03 | #17 | `CheckForLabAsync_ReturnsEligible_WhenAllRequiredTrainingsAreValid` | `04fac7f` | `1129975` | — | RED [47930375916](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/47930375916); GREEN [48157653408](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/48157653408) |
| US-01 | #15 | `Create_DerivesExpiryFromValidityPeriod` | `13128ef` | `8b1c1c8` | — | RED [48158595187](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/48158595187); GREEN [48625598223](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/48625598223) |
| US-02 | #16 | `GetRequirementsAsync_ReturnsRequiredTrainingTypes` | `4036ce4` | `8fee8ec` | — | RED [48158598789](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/48158598789); GREEN [48625689276](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/48625689276) |
| US-04 | #18 | `ListExpiringSoonAsync_ReturnsRecordsInsideWindow` | `1b1afa3` | `5186984` | — | RED [50159524554](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/50159524554); GREEN [50159980164](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/50159980164) |
| US-05 | #19 | `ApproveAsync_RejectsStudentApprover` | `980f202` | `4d9583a` | — | RED [50184036751](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/50184036751); GREEN [50959552199](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/50959552199) |
| US-06 | #20 | `RecordAsync_AddsAuditEntry` | `69d3fb5` | `8f3e73c` | — | RED [51222976741](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51222976741); GREEN [51359320589](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51359320589) |
| CR-01 | #36 | `SeedAsync_RestoresChemicalWasteRequirementForExistingData` | `edf18ae` | `ce6f240` | — | RED [51874839413](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51874839413); GREEN [51876916081](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51876916081) |
| CR-02 | #37 | `ApproveAsync_RejectsExceptionLongerThanMaximum` | `82a75be` | `2c627c4` | — | RED [51879808198](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51879808198); GREEN [51879978742](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51879978742) |
| US-07 | #34 | `SearchAsync_FiltersByTrainingTypeAndPaginates` | `35afed3` | `e89f858` | — | RED [51880433520](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51880433520); GREEN [51881296590](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51881296590) |
| US-08 | #35 | `ToCsv_IncludesHeaderAndRows` | `f1b93a0` | `65ac821` | — | RED [51881761279](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/51881761279); GREEN [52325035910](https://github.com/lab-safety-eligibility/lab-safety-eligibility/actions/runs/52325035910) |

## Notes

- RED commits stay on the feature branch so the failure is visible in CI.
- GREEN commits make the check pass.
- Refactor commits keep the tests green.
- US-03 RED failed because `CheckForLabAsync` did not exist; GREEN loads the lab category requirements and reuses the eligibility rule.
- US-01 GREEN adds `TrainingRecord.Create`, which derives `ExpiresOn` from `CompletedOn` and `ValidityMonths`.
- US-02 GREEN adds `ILabCategoryRepository` and `LabCategoryService` so category requirements can be loaded with their training types.
- US-04 GREEN adds `TrainingExpiryService`, which filters the person's records to the inclusive 30-day window and excludes expired records.
- US-05 GREEN adds `ExceptionApprovalService`, which checks the Coordinator role and rejects self-approval.
- US-06 GREEN adds `AuditService`, which records an audit entry with the actor, action, entity, and details.
- CR-01 GREEN makes the seeder idempotent and restores the chemistry waste requirement for existing databases at startup.
- CR-02 GREEN enforces a 14-day maximum exception duration before approval.
- US-07 GREEN adds `TrainingRecordQueryService` and `PagedResult<T>` for filtered, paginated record queries.
- US-08 GREEN adds `AuditExportService`, which writes a CSV header and escapes commas and quotes.
