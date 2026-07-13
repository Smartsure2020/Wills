# Commands Run

Representative commands run during Gate 1:

| Command | Purpose | Result |
| --- | --- | --- |
| `Get-Content RECOVERY_AUDIT\*.md` | Read audit context | Passed |
| `Get-ChildItem -Force` | Verify workspace | Passed |
| `git status --short --branch` | Check Git state | Initially failed before init, passed after init |
| `git init` | Initialize repository | Passed with approval due `.git` metadata write |
| Secret/data scan with PowerShell `Select-String` | Pre-commit check | Passed |
| `dotnet --version` in client/server folders | Verify selected SDK | `8.0.422` |
| `node --version` | Record Node version | `v22.23.1` |
| `npm --version` / `npm.cmd --version` | Record npm version | 10.9.8 in local check; 11.13.0 in final script environment |
| `dotnet restore .\WillApp.Client.sln --use-lock-file` | Create client lock file | Passed with NuGet access |
| `dotnet restore .\WillApp.Server.sln --use-lock-file` | Create server lock file | Passed with NuGet access |
| `powershell -ExecutionPolicy Bypass -File .\scripts\build-recovery.ps1` | Verify repeatable build | Passed on final run |
| `git remote -v` | Check remote | No remote configured |
| `git ls-files --others --ignored --exclude-standard` | Confirm generated ignores | Passed |
| `git add .` | Stage inherited baseline and Gate 1 recovery files | Passed with approval due `.git` metadata write |
| `git reset -- Will-Server-master/.idea` | Remove server IDE metadata from staged baseline | Passed with approval due `.git` metadata write |
| `git reset -- willapp-client-master/.idea` | Remove client IDE metadata from staged baseline | Passed with approval due `.git` metadata write |
| `git commit -m "chore: preserve inherited wills application recovery baseline"` | Create Gate 1 baseline commit | Passed with approval due `.git` metadata write |
| `git switch -c recovery/gate-1-build-baseline` | Create/switch to recovery branch | Passed with approval due `.git` metadata write |

No destructive SQL, migrations, production database access, historical Keycloak access, identity-manager access, S3 access, or SES access was performed.
