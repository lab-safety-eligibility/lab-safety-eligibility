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

## Notes

- RED commits stay on the feature branch so the failure is visible in CI.
- GREEN commits make the check pass.
- Refactor commits keep the tests green.
- US-03 RED failed because `CheckForLabAsync` did not exist; GREEN loads the lab category requirements and reuses the eligibility rule.
