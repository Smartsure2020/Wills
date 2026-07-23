# 01 — Git Provenance and Change Audit

## Baseline identification

| Role | Commit | Message |
| --- | --- | --- |
| Inherited baseline | `db4996a` | chore: preserve inherited wills application recovery baseline |
| Recovery infra bootstrap | `00a80ab` | chore: add disposable local recovery infrastructure |
| Local wills bootstrap | `dec2c22` | feat: bootstrap fresh local wills recovery environment |
| Local wills browser verification | `57dc367` | fix: complete local wills browser verification |
| Fresh local wills closure | `d1d1a27` | test: close fresh local wills bootstrap |
| Security foundation | `5ff5a69` | security: harden recovered wills application foundation |
| Staging candidate | `04af65b` | security: prepare wills staging candidate |
| Staging candidate closure | `d8f9344` | test: close wills staging candidate verification |
| Isolated staging deployment prep | `9538e37` | chore: prepare isolated wills staging deployment |
| Staging package closure | `8798f65` | test: prepare private staging package |
| Requirements audit | `aa5f32a` | docs: audit wills management requirements |
| Customer-create demo readiness | `b3b7df0` | fix: improve local wills customer demo readiness |
| Customer-create repair | `22228dd` | fix: repair local wills customer creation |
| **Last trusted pre-Claude closure** | **`8c7d214`** | **test: close wills customer demo readiness** |
| Gate 5B2A will intake | `fde7846` | feat: implement structured wills intake |
| Gate 5B2B estate matter workflow | `fee573e` | feat: implement estate executor workflow |
| Gate 5B2B profile route fix | `2bf9447` | fix: route customer profile to new estate matter flow |
| Gate 5B2B task 12 browser sign-off | `e34186e` | docs: record task 12 browser acceptance sign-off |

## Comparison A: inherited baseline → last trusted pre-Claude recovery closure
`git diff db4996a..8c7d214`

Scope: recovery infrastructure only. New files:
- `docker-compose.recovery.yml`, `docker-compose.staging.yml`, `global.json`, `scripts/validate-staging-package.ps1`.
- Recovery-only server additions: `DataAccess/Recovery/RecoveryDatabaseBootstrap.cs`,
  `DataAccess/Recovery/RecoveryDemoLookupCatalog.cs`, `S3/RecoveryStorageService.cs`,
  `Security/RecoveryKeycloakBackchannelHandler.cs`, `Security/RecordAuthorizationService.cs`,
  `Security/IRecordAuthorizationService.cs`.
- Client: `Core/Models/LookupLoadState.cs`, `Dockerfile.recovery`, `wwwroot` intake CSS.
- Removed: `Security/RsaSecurityBuilder.cs` (replaced by JWT/JWKS bearer flow).

No inherited business entity was renamed or dropped. No production URLs re-introduced.

## Comparison B: last trusted pre-Claude closure → current audit HEAD
`git diff 8c7d214..e34186e` — 106 files, 9,751 insertions, 45 deletions.

Distribution:
- **Server**: 45 new/changed files. New controllers (`WillIntakeController`,
  `EstateMatterController`), new entities (`Customer{Wishes,}`, `NextOfKin`, `EstateMatter`,
  `Checklist{Template,TemplateItem,Instance,InstanceItem,ItemHistory,ItemDocument}`), five new
  enums (`IntakeStatus`, `ChecklistItemStatus`, `EstateMatterStatus`,
  `ChecklistTemplateApprovalStatus`, `ChecklistLegalReviewStatus`), two SQL migration scripts
  (`Migration_Gate5B2A.sql`, `Migration_Gate5B2B.sql`), two extensions to
  `RecordAuthorizationService`, `ExecutorChecklistTemplateV1Catalog`, expanded
  `RecoveryDatabaseBootstrap` with the 5B2B template seed.
- **Client**: 24 new/changed files. New WASM pages (`WillIntakePage`, `WillIntakeListPage`,
  `WillIntakeDetailPage`, `EstateMatterListPage`, `EstateMatterDetailPage`), new models
  (`WillIntakeModels`, `EstateMatterModels`), new HTTP services, nav menu additions, page CSS
  bundles (`intake.css`, `estate.css`), `CustomerProfilePage` re-routed to Estate Matter flow.
- **Tests**: `RecoveryGate5B2ATests.cs` (624 lines), `RecoveryGate5B2BTests.cs` (570 lines +
  the audit's 41-line addition).
- **Docs**: `RECOVERY_GATE5B1A`, `RECOVERY_GATE5B1A1`, `RECOVERY_GATE5B2A`, `RECOVERY_GATE5B2B`
  folders. No workbooks were tracked.

## Comparison C: Gate 5B2A branch → current 5B2B
`git diff fde7846..e34186e` — Gate 5B2B's additive contribution:

- New estate matter controller and dependencies (`ChecklistProgressCalculator`,
  `ChecklistTransitionValidator`).
- 8 new entities and 3 new enums for the checklist workflow.
- `Migration_Gate5B2B.sql` (125 lines): 7 new tables, no changes to Gate 5B2A tables.
- 2 new `IRecordAuthorizationService` methods (`CanAccessEstateMatterAsync`,
  `CanAccessChecklistItemAsync`).
- 5 new client pages, 2 new HTTP services, `CustomerProfilePage` re-routing.

## Packaging deltas

`packages.lock.json` on server: unchanged package set at the audit tip (Npgsql, EF Core, JWT
bearer, etc.). Client `packages.lock.json` similarly reflects the pre-existing dependency set.
No new ORM, no new HTTP framework, no new identity library.

## Dirty tree at cut

Preserved on the audit branch:
- Modified: `RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md` (Keycloak `sub`-drift note appended).
- Untracked (safe): `GATE_5B2B_BRIEF.md`, `RECOVERY_GATE5B2B/BROWSER_ACCEPTANCE_WALKTHROUGH.md`.
- Untracked (ignored): three workbooks, `.claude/`. All three workbooks confirmed with
  `git check-ignore` after `.gitignore` update.

## Anomalies flagged

- Comparison B shows five files under `MailTemplates/` with 4–6 line churn from
  `db4996a..HEAD`. Verified: it is the historical staging-candidate mail template edit
  (`04af65b`), not a Claude change.
- No generated/output files (`bin/`, `obj/`, `.dotnet-home/`, `packages.lock.json` beyond what
  git ignore permits) were introduced by Claude's commits.
- No secrets or personal data present in Claude's commits or untracked files (scanned for
  password/secret/token/apikey/BEGIN RSA/BEGIN PRIVATE/ID number patterns).
