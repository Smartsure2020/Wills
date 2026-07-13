# Repository Inventory

## Source Folders

| Expected | Found | Status |
| --- | --- | --- |
| `legacy-client/` | `willapp-client-master/` | Present, renamed from brief |
| `legacy-server/` | `Will-Server-master/` | Present, renamed from brief |
| `App Documentation.docx` | `App Documentation.docx` | Present |

## Git Status

Confirmed: `C:\Users\renault\Documents\AI\WILLAPP` is not a Git repository. No publishing or repository initialization was performed.

## Source Archives

No `.zip`, `.7z`, `.tar`, `.gz`, or `.rar` source archives were found under the workspace, so archive SHA-256 hashes could not be recorded.

## Main Files

| Area | Files found |
| --- | --- |
| Solutions | `willapp-client-master/WillApp.Client.sln`, `Will-Server-master/WillApp.Server.sln` |
| Projects | `WillApp.Client/WillApp.Client.csproj`, `WillApp.Server/WillApp.Server.csproj` |
| Global SDK files | `willapp-client-master/global.json`, `Will-Server-master/global.json` |
| npm files | root and project `package.json`/`package-lock.json` in client folder |
| Dockerfiles | `willapp-client-master/Dockerfile`, `willapp-client-master/DockerfilePrePublished`, `Will-Server-master/Dockerfile` |
| Nginx | `willapp-client-master/docker/nginx.conf` |
| SQL | `WillApp.Server/DataAccess/Schema/Tables.sql` |
| App settings | `WillApp.Server/appsettings.json`, `WillApp.Server/appsettings.Development.json` |
| Launch settings | client and server `Properties/launchSettings.json` |
| Mail templates | `AccountCreated.htm`, `BrokerAccountCreated.htm`, `UpdateRequest.htm` |
| JavaScript | `wwwroot/js/functions.js`, `loading.js`, `pdf_generation.js` |

## Projects And Dependencies

### Client

Project: `WillApp.Client`, SDK `Microsoft.NET.Sdk.BlazorWebAssembly`, target `net8.0`.

Top-level NuGet dependencies:

- `Blazored.LocalStorage` 4.4.0
- `Blazored.Toast` 4.1.0
- `Microsoft.AspNetCore.*` 8.0.1 Blazor/auth packages
- `Ojave.Core` 1.1.5
- `Refit` 7.0.0 and Refit extensions

npm dependencies include Tailwind, DaisyUI, PostCSS, cssnano, ESLint, and cross-env.

### Server

Project: `WillApp.Server`, SDK `Microsoft.NET.Sdk.Web`, target `net8.0`.

Top-level NuGet dependencies:

- `AWSSDK.S3` 3.7.305.24
- `MailKit` 4.1.0
- ASP.NET JWT bearer 8.0.1
- EF Core 8.0.1
- `Npgsql` 8.0.1 and EF provider 8.0.0
- `Ojave.Core` 1.1.7
- Quartz 3.8.0 packages

## Missing Assets

Confirmed absent from supplied folders:

- EF Core migrations.
- Seed scripts.
- Test projects.
- Docker Compose file.
- Keycloak realm export.
- `identity-manager` source.
- Broker tool source referenced by `App Documentation.docx`.
- `NuGet.config` or private feed configuration.
- Git submodules.

