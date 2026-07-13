# Configuration Matrix

## Hardcoded Configuration Findings

| Purpose | File | Lines | Status | Remediation |
| --- | --- | ---: | --- | --- |
| Client API base URL | `WillApp.Client/Core/Providers/StringProvider.cs` | 5-6 | Hardcoded to localhost; production URL commented | Move to runtime config or build-time env, document rebuild requirement |
| Client identity-manager URL | `WillApp.Client/Core/Providers/StringProvider.cs` | 7 | Hardcoded old production service | Replace with company-controlled server-side provisioning endpoint |
| Keycloak authority | `WillApp.Client/Program.cs` | 28, 38 | Hardcoded old realm | Use environment-specific config |
| OIDC redirect URIs | `WillApp.Client/Program.cs` | 29, 39 | Hardcoded dev/prod URLs | Configure per environment |
| OIDC client ID | `WillApp.Client/Program.cs` | 30, 40 | Hardcoded `elevate-web` | Confirm realm/client and externalize |
| CORS origins and wildcard allowance | `WillApp.Server/Program.cs` | 36-48 | Any origin accepted with credentials | Replace with explicit origins per environment |
| JWT issuer and key | `WillApp.Server/Program.cs`, `Core/Configs/RSASecurityKey.cs` | 18, 55-67; 8-25 | Hardcoded issuer/public key | Use Authority/MetadataAddress and JWKS |
| PostgreSQL connection | `Shared/Providers/ConnectionStringProvider.cs` | 5-7 | Local always selected | Use configuration/env secrets |
| S3 bucket | `AddDocumentCommand.cs`, `DownloadController.cs` | 78; 35 | Hardcoded bucket name | Configure per environment |
| AWS credentials | `appsettings.json`, S3 callers | 7-10; 82-86; 39-43 | Explicit key/secret config | Use credential provider chain/workload identity |
| SMTP host/port | `appsettings.json` | 13-19 | SES SMTP host hardcoded in config file | Use env-bound config and sender verification |
| Default password | `IdentityService.cs` | 22-29 | Universal default password | Replace with invite/reset flow |

Secret values are not reproduced here. Historical secrets should be treated as compromised and rotated.

## Required Environment Variables

| Area | Variable | Purpose |
| --- | --- | --- |
| Frontend build/runtime | `WILLAPP_PUBLIC_API_BASE_URL` | API base URL |
| Frontend build/runtime | `WILLAPP_OIDC_AUTHORITY` | Keycloak realm URL |
| Frontend build/runtime | `WILLAPP_OIDC_CLIENT_ID` | Browser client ID |
| Frontend build/runtime | `WILLAPP_OIDC_REDIRECT_URI` | Login callback |
| Frontend build/runtime | `WILLAPP_OIDC_LOGOUT_REDIRECT_URI` | Logout callback |
| API | `ASPNETCORE_ENVIRONMENT` | Environment selection |
| API | `WILLAPP_PUBLIC_API_URL` | External API URL |
| API | `WILLAPP_PUBLIC_CLIENT_URL` | External client URL |
| API | `WILLAPP_CORS_ALLOWED_ORIGINS` | Comma-separated exact origins |
| PostgreSQL | `WILLAPP_DB_CONNECTION` | App database connection string |
| Keycloak | `WILLAPP_AUTHORITY` | OIDC authority/metadata |
| Keycloak | `WILLAPP_AUDIENCE` | Expected API audience |
| Identity | `WILLAPP_KEYCLOAK_ADMIN_BASE_URL` | Server-side admin API base |
| Identity | `WILLAPP_KEYCLOAK_ADMIN_CLIENT_ID` | Admin client |
| Identity | `WILLAPP_KEYCLOAK_ADMIN_CLIENT_SECRET` | Admin secret |
| AWS S3 | `AWS_REGION` | S3 region |
| AWS S3 | `WILLAPP_S3_BUCKET` | Document bucket |
| Email | `WILLAPP_SMTP_HOST` | SMTP host |
| Email | `WILLAPP_SMTP_PORT` | SMTP port |
| Email | `WILLAPP_SMTP_USERNAME` | SMTP username |
| Email | `WILLAPP_SMTP_PASSWORD` | SMTP password |
| Email | `WILLAPP_MAIL_FROM` | Verified sender |

## WASM Rebuild Requirement

Confirmed: current frontend settings in `Program.cs` and `StringProvider.cs` are compiled into the Blazor WASM bundle. Changing them requires rebuilding and redeploying the frontend unless a runtime configuration loader is added later.

