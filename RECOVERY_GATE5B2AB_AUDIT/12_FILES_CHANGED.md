# 12 — Files Changed by This Audit

## Code / migrations / tests

| Path | Change | Purpose |
| --- | --- | --- |
| `.gitignore` | Modified | Add `.claude/`, `.agents/`, `.codex/`, explicit workbook filenames, catch-all `*.xlsx`/`*.xls`/`*.xlsm`. |
| `Will-Server-master/WillApp.Server/DataAccess/Enums/ChecklistItemStatus.cs` | Modified | Added `ChecklistItemStatusText` helper with the approved display labels ("Not Applicable" / "To Do" / "Done"). |
| `Will-Server-master/WillApp.Server/DataAccess/Recovery/ExecutorChecklistTemplateV1Catalog.cs` | Modified | 8 note strings updated to exactly match the audit prompt's approved wording. |
| `Will-Server-master/WillApp.Server/DataAccess/Recovery/ChecklistTemplateGuard.cs` | Added | `HasBeenInstantiatedAsync` / `ThrowIfInstantiatedAsync` — the enforcement class the `ChecklistTemplate` entity comment promised but that did not exist. |
| `Will-Server-master/WillApp.Server/Controllers/EstateMatters/EstateMatterController.cs` | Modified | `StatusText(ChecklistItemStatus)` now returns via `ChecklistItemStatusText.For(...)` instead of raw enum name. |
| `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2BTests.cs` | Modified | Three new tests locking the display label mapping, the guard class existence, and the 8 seed note wording strings. |

## Documentation

| Path | Change |
| --- | --- |
| `RECOVERY_GATE5B2AB_AUDIT/00_EXECUTIVE_SUMMARY.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/01_GIT_PROVENANCE.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/02_ORIGINAL_ARCHITECTURE_CONFORMANCE.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/03_GATE5B1A_REGRESSION.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/04_GATE5B2A_TRACEABILITY.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/05_GATE5B2B_TRACEABILITY.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/06_SCHEMA_AND_MIGRATION_AUDIT.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/07_SECURITY_AND_AUTHORIZATION_AUDIT.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/08_TEST_QUALITY_AUDIT.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/09_DEVIATIONS_FOUND_AND_FIXED.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/10_TEST_AND_BUILD_RESULTS.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/11_BROWSER_ACCEPTANCE.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/12_FILES_CHANGED.md` | Added (this file) |
| `RECOVERY_GATE5B2AB_AUDIT/13_COMMANDS_RUN.md` | Added |
| `RECOVERY_GATE5B2AB_AUDIT/14_REMAINING_LIMITATIONS.md` | Added |

## Existing dirty edits preserved (not part of the audit's own changes)

| Path | Change |
| --- | --- |
| `RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md` | Modified (Keycloak `sub` drift hazard appended). Preserved for commit — see D5 in `09_DEVIATIONS_FOUND_AND_FIXED.md`. |
| `GATE_5B2B_BRIEF.md` | Untracked. Preserved copy in `outputs/safety/`. Committing this into the repo is left for the operator to decide. |
| `RECOVERY_GATE5B2B/BROWSER_ACCEPTANCE_WALKTHROUGH.md` | Untracked. Preserved copy in `outputs/safety/`. Committing left to the operator. |

## Files verified unchanged during the audit

- Nothing was modified in `MailTemplates/`, `S3/`, `Security/RecoveryKeycloakBackchannelHandler.cs`,
  `Program.cs`, `docker-compose.recovery.yml`, `docker-compose.staging.yml`, or any
  `.env.recovery.*` file. The audit is code-scoped to the conformance issues it identified.
- No files were deleted.
