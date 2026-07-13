# Build Verification

Command:

`powershell -ExecutionPolicy Bypass -File .\scripts\build-recovery.ps1`

Result: Passed.

## Tool Versions

| Tool | Version |
| --- | --- |
| Client selected .NET SDK | 8.0.422 |
| Server selected .NET SDK | 8.0.422 |
| Node | v22.23.1 |
| npm during final script run | 11.13.0 |

Earlier local shell check reported npm 10.9.8; final build verification used the npm reported by the executed script environment.

## Step Results

| Step | Result | Warning lines |
| --- | --- | ---: |
| Restore client locked mode | Passed | 1 |
| Restore server locked mode | Passed | 2 |
| `npm ci` frontend | Passed | 1 |
| Build frontend CSS release | Passed | 0 |
| Build client Release | Passed | 4 counted warning lines; MSBuild summary reported 1 warning |
| Build server Release | Passed | 5 counted warning lines; MSBuild summary reported 2 warnings |
| Test client solution | Passed | 0 |
| Test server solution | Passed | 0 |

## Test Discovery

- Client test projects: 0.
- Server test projects: 0.

`dotnet test` exited successfully for both solutions, but no test projects currently exist.

## Vulnerability Report

The script completed non-mutating vulnerability reports for NuGet and npm. Vulnerabilities were reported; dependencies were not changed.

## Production Service Contact

No intentional contact was made with historical Keycloak, identity-manager, AWS S3, AWS SES, or any database. Network access was used for NuGet/npm package restore and vulnerability metadata only.

