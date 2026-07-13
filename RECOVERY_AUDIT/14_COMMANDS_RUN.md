# Commands Run

Commands were run from `C:\Users\renault\Documents\AI\WILLAPP` or the noted project folder.

| Command | Result |
| --- | --- |
| `Get-ChildItem -Force` | Listed supplied folders and documentation |
| `git status --short --branch` | Failed: not a Git repository |
| `rg --files` | Inventoried repository files |
| `dotnet --info` | Succeeded |
| `dotnet restore .\WillApp.Client.sln` | Initially sandbox-blocked, then passed with network access |
| `dotnet restore .\WillApp.Server.sln` | Passed with network access |
| `dotnet build .\WillApp.Client.sln -c Debug --no-restore` | Initially npm cache failure, then passed |
| `dotnet build .\WillApp.Client.sln -c Release --no-restore` | Passed |
| `dotnet build .\WillApp.Server.sln -c Debug --no-restore` | Passed |
| `dotnet build .\WillApp.Server.sln -c Release --no-restore` | Passed |
| `dotnet list .\WillApp.Client.sln package --outdated` | Passed |
| `dotnet list .\WillApp.Server.sln package --outdated` | Passed |
| `dotnet list .\WillApp.Client.sln package --vulnerable --include-transitive` | Passed |
| `dotnet list .\WillApp.Server.sln package --vulnerable --include-transitive` | Passed |
| `dotnet test .\WillApp.Client.sln --no-restore` | No test output; no test project found |
| `dotnet test .\WillApp.Server.sln --no-restore` | No test output; no test project found |
| `npm.cmd ci --cache .\.npm-cache` | Initially sandbox-blocked, then passed with network access |
| `npm.cmd run buildcss:dev` | Passed |
| `npm.cmd run buildcss:release` | Passed |
| `npm.cmd audit --audit-level=low` | Failed due 14 vulnerabilities |
| `docker --version` | Failed: Docker not installed |
| `Select-String` / targeted file reads | Used for static audit evidence |
| DOCX XML extraction | Read inherited documentation text |

