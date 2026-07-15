# Docker Image Static Review

Method:

- Images were pulled from Docker Hub.
- Temporary stopped containers were created only to copy static files out for inspection.
- No application container was started.
- The temporary containers were removed after file extraction.
- Extracted files were stored outside Git under `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\metadata\image-files`.

Frontend image: `juanpaulvdmerwe/elevate-protector-web:prod`

- Runs nginx and serves `/usr/share/nginx/html`.
- Contains a Blazor WebAssembly build.
- `blazor.boot.json` is present.
- `WillApp.Client.wasm` is present.
- `index.html` references external browser-loaded resources such as CDN/fonts.
- Static scan found authentication support files from `Microsoft.AspNetCore.Components.WebAssembly.Authentication`.
- Static scan did not identify a standalone `appsettings.json` in the web root.
- The frontend image runs as the default nginx image user, effectively root unless overridden by runtime configuration.

API image: `juanpaulvdmerwe/elevate-protector-coreapi:prod`

- Runs `dotnet WillApp.Server.dll`.
- Runs as user `app`.
- Uses .NET / ASP.NET runtime `8.0.8`.
- Exposes `8080/tcp`.
- Contains `appsettings.json`, `appsettings.Development.json`, and `web.config`.
- Configuration sections found: `Logging`, `AllowedHosts`, `AwsConfiguration`, `MailSettings`, `AWS`.
- Package evidence includes:
  - `Microsoft.EntityFrameworkCore`
  - `Npgsql.EntityFrameworkCore.PostgreSQL`
  - `Npgsql`
  - `Microsoft.AspNetCore.Authentication.JwtBearer`
  - `AWSSDK.S3`
  - `MailKit`
  - `Quartz`
- AWS S3 and mail/SMTP capability are present by package and configuration section evidence.
- Npgsql and EF Core are present, so PostgreSQL is the expected database layer.
- Static strings include Keycloak/user-id naming markers and JWT signing-key configuration code paths, but no signing-key value is reproduced here.
- No SQL scripts or migration files were found in the copied API app folder.
- No `Database.Migrate` execution was confirmed from this static pass.
- The image could contact external services if started and configured, including PostgreSQL, S3, SMTP, and identity/JWT endpoints. It was not started during Gate 2.5.

Identity-manager image: `juanpaulvdmerwe/identity-manager:prod`

- Runs nginx and exposes `80/tcp`.
- Copied static web root contained only:
  - `index.html`
  - `50x.html`
- The copied `index.html` is the default nginx page.
- No application bundle, Keycloak Admin API client, default-password UI, or user-management implementation was identified in the static web root.
- This image does not appear sufficient for temporary user-management recovery based on the static contents inspected.
- It should eventually be replaced by the approved server-side adapter rather than relied on as a recovery path.

Secrets handling:

- Secret-like keys and strings were not reproduced.
- Static scans counted possible secret/config markers but reports do not include secret values.
- No image archive or extracted image file is committed to Git.
