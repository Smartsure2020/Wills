# Executive Summary

Audit date: 2026-07-13

Conclusion: C. RECOVERABLE ONLY IF MISSING DATABASE/KEYCLOAK/IDENTITY ASSETS ARE OBTAINED

The application is not safe to self-host as supplied. It is probably recoverable, because both .NET solutions restore and build locally after dependency installation, but the supplied folders are not sufficient to recreate a trustworthy production-equivalent system. Critical missing assets include a Keycloak realm export, the separate `identity-manager` service or its replacement design, verified database schema/seed data, production/staging configuration, and proof that the `Ojave.Core` packages may be used and redistributed.

## Confirmed Findings

- Both source folders are present as `willapp-client-master/` and `Will-Server-master/`.
- Parent folder is not a Git repository.
- `App Documentation.docx` is present and confirms the intended stack: .NET 8, Blazor WASM, ASP.NET Core API, Keycloak, PostgreSQL, S3, SES/SMTP, Tailwind, Docker.
- Both solutions target `net8.0`, but each `global.json` requests SDK `8.0.0` with `rollForward: latestMajor`, causing this machine to select .NET 10.0.301 instead of the installed .NET 8.0.422 SDK.
- Client and API restore successfully from `https://api.nuget.org/v3/index.json`, including `Ojave.Core` 1.1.5 and 1.1.7.
- Client and API Debug/Release builds succeed after npm dependencies are installed.
- No test projects were found or executed by `dotnet test`.
- Docker cannot be tested on this workstation because `docker` is not installed.
- Frontend authentication and redirect URIs are hardcoded in `WillApp.Client/Program.cs`.
- Frontend API URL is hardcoded to `https://localhost:7257` in `StringProvider.cs`; the production URL is commented out.
- Frontend calls `https://identity-manager.elevateprotector.online`; no identity-manager source is present.
- New Keycloak identity creation sends the universal default password `Password@123` from client-side code.
- API JWT validation uses a hardcoded RSA public key rather than OIDC discovery/JWKS rotation.
- API connection string provider always selects local PostgreSQL.
- API CORS effectively permits any origin while allowing credentials.
- `Tables.sql` is incomplete compared with the EF Core model.
- No EF Core migrations, seed scripts, Docker Compose file, Keycloak realm export, NuGet config, or git submodules were found.

## Critical Blockers

1. Missing Keycloak realm export and identity-manager source.
2. Incomplete database recovery assets: `Tables.sql` does not match EF Core and lacks required lookup/queue tables.
3. Unsafe identity provisioning with universal default password and client-side identity-manager calls.
4. Hardcoded old production domains, localhost API address, CORS wildcard behavior, and hardcoded JWT public key.
5. No tests or authorization policy coverage for record-level ownership.

## Build Result

Builds are technically passing after dependency installation, but this should not be treated as production recoverability. It only proves the current source can compile on this machine with network access and installed Node/.NET tooling.

## Recommended Next Task

Gate 1: create a recovery branch or repository, pin the SDK to the latest .NET 8 patch without `latestMajor`, capture exact dependency sources, and obtain missing Keycloak/database/identity assets before implementing any repair.

