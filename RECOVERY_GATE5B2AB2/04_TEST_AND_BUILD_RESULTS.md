# Test and Build Results

## Server tests

Single test project covers all gates (Gate 5B2A, Gate 5B2B, Gate 5B2AB audit, and this gate) —
there is no separate suite per gate.

```
dotnet test  (Will-Server-master/WillApp.Server.RecoveryTests)
Passed!  - Failed: 0, Passed: 162, Skipped: 0, Total: 162, Duration: 2 s
```

- Baseline going into this gate: 139/139 (per the confirmed Gate 5B2AB runtime results).
- New in this gate: 23 test cases in `RecoveryGate5B2AB2Tests.cs` (14 `[Fact]` + 8 `[InlineData]`
  cases on one `[Theory]`, plus one more `[Fact]` — `PreSubmissionDraftEditsDoNotWriteAFieldsChangedHistoryRow`
  — added after the `UpdateDraft` regression fix), for 139 + 23 = 162.
- One assertion in the first draft of the new test file had to be corrected (an exact-string match
  against `ChecklistTemplateGuard.cs` that didn't account for its actual multi-line formatting) —
  fixed before any commit; final run is clean.
- Zero regressions in any pre-existing test file (`RecoveryGate5B2BTests.cs`,
  `RecoveryGate5B2ABTests.cs`, and all earlier-gate test files) — confirmed by the full-suite run
  above, not by isolating individual files.

## Server build

```
dotnet build Will-Server-master/WillApp.Server.sln
0 Errors, 84 Warnings
```

All 84 warnings are pre-existing (nullable-reference-type warnings on unrelated entities/
controllers, an unused variable in `AddDocumentCommand.cs`, a non-exhaustive switch in
`DropdownListQuery.cs`) — none originate from files touched in this gate.

## RECOVERY_LOCAL client build

```
dotnet build willapp-client-master/WillApp.Client.sln
0 Errors, 115 Warnings
```

All 115 warnings are pre-existing (nullable-reference-type warnings across Razor code-behind
files, unused fields). Notably, `Calculator.razor.cs` and `Calculator.razor` still contain only
unused-field warnings (`_showCustomerSelection`, `_propValue`, `_investValue`, `_vehicleValue`,
`_creditalue`) — direct evidence the estate-fee calculator was **not** touched or implemented in
this gate.

## Summary

| Item | Result |
| --- | --- |
| Server tests | 162/162 passing |
| Server build errors | 0 |
| Server build warnings | 84 (all pre-existing) |
| Client build errors | 0 |
| Client build warnings | 115 (all pre-existing) |
