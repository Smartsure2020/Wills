# Build And Dependency Results

## Toolchain

`dotnet --info` reports:

- SDKs installed: 8.0.422 and 10.0.301.
- Runtimes installed: ASP.NET Core and .NET runtimes 8.0.28 and 10.0.9.
- No workloads installed.

Important: both `global.json` files request SDK `8.0.0` with `rollForward: latestMajor`, so this machine selected SDK 10.0.301. A repeatable .NET 8 recovery baseline is not yet established.

## Restore

| Command | Result | Notes |
| --- | --- | --- |
| `dotnet restore .\WillApp.Client.sln` | Passed with network access | `Refit` critical vulnerability warning |
| `dotnet restore .\WillApp.Server.sln` | Passed with network access | `MailKit` moderate and `Npgsql` high vulnerability warnings |

`Ojave.Core` 1.1.5 and 1.1.7 restored from NuGet.org. Right to use and redistribute remains unanswered.

## Build

| Command | Result | Notes |
| --- | --- | --- |
| `dotnet build .\WillApp.Client.sln -c Debug --no-restore` | Passed after npm install | 1 NuGet vulnerability warning |
| `dotnet build .\WillApp.Client.sln -c Release --no-restore` | Passed | 120 C# warnings |
| `dotnet build .\WillApp.Server.sln -c Debug --no-restore` | Passed | 65 warnings |
| `dotnet build .\WillApp.Server.sln -c Release --no-restore` | Passed | 65 warnings |

First client build failed before npm install because MSBuild invoked `npm install` and the default npm cache had an `EPERM` error. Running `npm ci --cache .\.npm-cache` with registry access resolved dependency installation.

## Tests

| Command | Result | Notes |
| --- | --- | --- |
| `dotnet test .\WillApp.Client.sln --no-restore` | No tests executed | No test project found |
| `dotnet test .\WillApp.Server.sln --no-restore` | No tests executed | No test project found |

## npm

| Command | Result |
| --- | --- |
| `npm ci --cache .\.npm-cache` | Passed, installed 276 packages |
| `npm run buildcss:dev` | Passed |
| `npm run buildcss:release` | Passed |
| `npm audit --audit-level=low` | Failed due vulnerabilities |

npm audit result: 14 vulnerabilities, including 7 moderate and 7 high.

## .NET Vulnerabilities

Client:

- `Refit` 7.0.0: critical.
- Transitive high vulnerabilities: `AutoMapper`, `Microsoft.Extensions.Caching.Memory`, `System.Text.Json`.

Server:

- `MailKit` 4.1.0: moderate.
- `Npgsql` 8.0.1: high.
- Transitive high/moderate vulnerabilities include `AutoMapper`, `BouncyCastle.Cryptography`, `Microsoft.Extensions.Caching.Memory`, `MimeKit`, and `System.Formats.Asn1`.

## Docker

`docker --version` failed: Docker CLI is not installed on this workstation. Docker builds were not run.

