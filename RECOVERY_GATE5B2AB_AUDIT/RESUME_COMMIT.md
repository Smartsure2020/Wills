# RESUME COMMIT (host operator, one-time)

The audit sandbox could not remove a stale `.git/index.lock` file (Windows-side ACL blocks
unlink through the WSL mount). Nothing is lost — all changes are on disk in the working tree
on the `recovery/gate-5b2ab-conformance-audit` branch. To complete the commit, run these
commands on your Windows host in PowerShell:

```powershell
cd C:\Users\renault\Documents\AI\WILLAPP

# 1. Confirm we're on the audit branch
git branch --show-current
# expected: recovery/gate-5b2ab-conformance-audit

# 2. Clear the stale index lock (safe: no other git process is running)
Remove-Item -Force .git\index.lock -ErrorAction SilentlyContinue

# 3. Stage exactly the intended files
git add .gitignore `
        RECOVERY_GATE5B2B\12_REMAINING_LIMITATIONS.md `
        RECOVERY_GATE5B2AB_AUDIT\ `
        Will-Server-master\WillApp.Server.RecoveryTests\RecoveryGate5B2BTests.cs `
        Will-Server-master\WillApp.Server\Controllers\EstateMatters\EstateMatterController.cs `
        Will-Server-master\WillApp.Server\DataAccess\Enums\ChecklistItemStatus.cs `
        Will-Server-master\WillApp.Server\DataAccess\Recovery\ExecutorChecklistTemplateV1Catalog.cs `
        Will-Server-master\WillApp.Server\DataAccess\Recovery\ChecklistTemplateGuard.cs

# 4. Verify the staged set. Should be exactly the above files.
git status --short
# Expected:
#  M  .gitignore
#  M  RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md
#  M  Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2BTests.cs
#  M  Will-Server-master/WillApp.Server/Controllers/EstateMatters/EstateMatterController.cs
#  M  Will-Server-master/WillApp.Server/DataAccess/Enums/ChecklistItemStatus.cs
#  M  Will-Server-master/WillApp.Server/DataAccess/Recovery/ExecutorChecklistTemplateV1Catalog.cs
#  A  Will-Server-master/WillApp.Server/DataAccess/Recovery/ChecklistTemplateGuard.cs
#  A  RECOVERY_GATE5B2AB_AUDIT/00_EXECUTIVE_SUMMARY.md
#  A  RECOVERY_GATE5B2AB_AUDIT/01_GIT_PROVENANCE.md
#  A  RECOVERY_GATE5B2AB_AUDIT/02_ORIGINAL_ARCHITECTURE_CONFORMANCE.md
#  A  RECOVERY_GATE5B2AB_AUDIT/03_GATE5B1A_REGRESSION.md
#  A  RECOVERY_GATE5B2AB_AUDIT/04_GATE5B2A_TRACEABILITY.md
#  A  RECOVERY_GATE5B2AB_AUDIT/05_GATE5B2B_TRACEABILITY.md
#  A  RECOVERY_GATE5B2AB_AUDIT/06_SCHEMA_AND_MIGRATION_AUDIT.md
#  A  RECOVERY_GATE5B2AB_AUDIT/07_SECURITY_AND_AUTHORIZATION_AUDIT.md
#  A  RECOVERY_GATE5B2AB_AUDIT/08_TEST_QUALITY_AUDIT.md
#  A  RECOVERY_GATE5B2AB_AUDIT/09_DEVIATIONS_FOUND_AND_FIXED.md
#  A  RECOVERY_GATE5B2AB_AUDIT/10_TEST_AND_BUILD_RESULTS.md
#  A  RECOVERY_GATE5B2AB_AUDIT/11_BROWSER_ACCEPTANCE.md
#  A  RECOVERY_GATE5B2AB_AUDIT/12_FILES_CHANGED.md
#  A  RECOVERY_GATE5B2AB_AUDIT/13_COMMANDS_RUN.md
#  A  RECOVERY_GATE5B2AB_AUDIT/14_REMAINING_LIMITATIONS.md
#  A  RECOVERY_GATE5B2AB_AUDIT/RESUME_COMMIT.md
# Plus (still ?? = untracked, deliberately NOT staged):
#  ?? GATE_5B2B_BRIEF.md
#  ?? RECOVERY_GATE5B2B/BROWSER_ACCEPTANCE_WALKTHROUGH.md
# and NOT PRESENT anywhere:
#  Database - Required Fields & Flow.xlsx    (gitignored — must not appear)
#  Estate Fees Calculator - Presenting Tool.xlsx (gitignored)
#  Executor Checklist - To wind up an Estate.xlsx (gitignored)
#  .claude/                                  (gitignored)

# 5. Commit
git commit -m "fix: align wills intake and executor workflow with approved requirements" -m "See RECOVERY_GATE5B2AB_AUDIT/ for the audit report, deviations, and runbook."
```

If step 4 shows any of the workbooks staged (`A  Database - Required Fields & Flow.xlsx` or
similar), **stop** — the `.gitignore` update did not take effect. Do not commit. Contact the
auditor to reconcile before proceeding.

## Optional additional commit for the two untracked briefs

The untracked `GATE_5B2B_BRIEF.md` and `RECOVERY_GATE5B2B/BROWSER_ACCEPTANCE_WALKTHROUGH.md`
are legitimate pre-audit content that the audit deliberately did not commit (they are not the
audit's own work). If you want them in the branch, follow up with:

```powershell
git add GATE_5B2B_BRIEF.md RECOVERY_GATE5B2B\BROWSER_ACCEPTANCE_WALKTHROUGH.md
git commit -m "docs: preserve pre-audit gate 5B2B brief and walkthrough"
```

## Backup

A patch of all tracked-file modifications and a bundle of all new-file contents live under the
session outputs folder (`commit-bundle/tracked-changes.diff` and
`commit-bundle/new-files-bundle.txt`). They are not needed if the steps above succeed; they
exist so the work can be reconstructed by hand if the branch is somehow lost.
