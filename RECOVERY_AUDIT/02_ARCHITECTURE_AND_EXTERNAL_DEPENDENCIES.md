# Architecture And External Dependencies

## Component Map

```mermaid
flowchart LR
  Browser["Browser"] --> Client["Blazor WASM client"]
  Client --> API["ASP.NET Core Web API"]
  Client --> Keycloak["Keycloak OIDC realm"]
  Client --> IdentityManager["identity-manager service"]
  API --> Postgres["PostgreSQL app database"]
  API --> S3["AWS S3 documents"]
  API --> SES["AWS SES SMTP"]
  API --> Quartz["Quartz mail routine"]
  Quartz --> Postgres
  Quartz --> SES
```

## Confirmed Components

- Frontend: Blazor WebAssembly, .NET 8 target, Tailwind/DaisyUI npm build.
- Backend: ASP.NET Core Web API, .NET 8 target, controllers under `/api/...`.
- Database: PostgreSQL via EF Core and Npgsql.
- Authentication: Keycloak OIDC configured in Blazor and JWT bearer validation in API.
- Storage: AWS S3 via `AWSSDK.S3`.
- Email: SMTP via MailKit, AWS SES host configured.
- Background jobs: Quartz mail routine every two minutes.
- Containers: Dockerfiles for frontend and API.

## External Dependencies

| Dependency | Evidence | Recovery status |
| --- | --- | --- |
| Keycloak realm | `auth.ojave.com/realms/elevate-protector` hardcoded | Missing realm export |
| identity-manager | frontend calls `https://identity-manager.elevateprotector.online` | Source missing |
| PostgreSQL | `ConnectionStringProvider` and EF Core model | Schema/seed incomplete |
| AWS S3 | `StorageService` and appsettings | Requires new bucket and credentials |
| AWS SES SMTP | appsettings host `email-smtp.eu-north-1.amazonaws.com` | Requires verified sender/domain and credentials |
| NuGet | packages restore from NuGet.org | Licensing for `Ojave.Core` unconfirmed |
| npm registry | npm dependencies installed | Vulnerabilities present |

## Likely Findings

- The old production domains are embedded in both client and API configuration.
- The client build embeds auth/API URLs into the WASM bundle; changes require rebuild unless code is changed to runtime config.
- The Broker tool is a separate missing project, not a feature inside the supplied folders.

