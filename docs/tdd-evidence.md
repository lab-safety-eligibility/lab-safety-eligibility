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
| | | | | | | |

## Notes

- RED commits stay on the feature branch so the failure is visible in CI.
- GREEN commits make the check pass.
- Refactor commits keep the tests green.
