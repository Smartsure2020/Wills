# .NET 10 Upgrade Assessment

## Current State

Both projects target `net8.0`, but `global.json` uses `rollForward: latestMajor`, so .NET 10 SDK is selected on this workstation. That is not an intentional .NET 10 application upgrade.

## Package Compatibility Snapshot

| Package area | Current | Latest observed | Upgrade risk |
| --- | --- | --- | --- |
| ASP.NET/Blazor packages | 8.0.1 | 10.0.9 | High; framework upgrade |
| EF Core | 8.0.1 | 10.0.9 | High; provider/model behavior changes |
| Npgsql EF provider | 8.0.0 | 10.0.3 | High; database behavior changes |
| Npgsql | 8.0.1 | 10.0.3 | Medium/high |
| Refit | 7.0.0 | 13.1.0 | High; major API changes possible |
| AWSSDK.S3 | 3.7.x | 4.0.x | Medium/high |
| Quartz | 3.8.0 | 3.18.2 | Medium |
| Ojave.Core | 1.1.5/1.1.7 | 1.1.11 | Unknown private/vendor risk |

## Likely Required Code Changes

- Blazor authentication configuration review.
- Refit major-version update review.
- EF Core model and Npgsql compatibility testing.
- JWT bearer/token validation package updates.
- Nullable and analyzer warning cleanup.
- Docker base image updates.

## Recommendation

Stay on .NET 8 for recovery. Treat .NET 10 as Gate 7 in a separate branch with tests and rollback.

