# Fault-injection diagnostic

Date: 31 December 2026

A controlled boundary fault was introduced in a scratch clone, not in `main`.

## Target rule

A training record is valid through its expiry date (`ExpiresOn >= checkDate`).

## Injected fault

`Business/Services/EligibilityService.cs` was changed to `ExpiresOn > checkDate`, making a record that expires exactly on the check date invalid.

## Result

- RED: `dotnet test --filter FullyQualifiedName~EligibilityServiceTests` failed 1 of 4 tests: `IsEligible_WhenTrainingExpiresOnTheCheckDate` expected `True` but received `False`.
- Restored the original comparison.
- GREEN: the same filter passed 4 of 4 tests.

This shows the boundary test is sensitive to a real rule change. The scratch clone was not committed.
