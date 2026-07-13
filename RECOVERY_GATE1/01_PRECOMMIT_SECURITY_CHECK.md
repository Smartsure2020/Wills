# Pre-Commit Security Check

Scan scope: source and documentation candidates, excluding generated folders such as `bin/`, `obj/`, `node_modules/`, `.npm-cache/`, `.dotnet-home/`, and Git metadata.

No secret values are printed in this report.

## Findings

| File path | Type of risk | Exclude from Git? | Recommended rotation/action |
| --- | --- | --- | --- |
| `Will-Server-master/WillApp.Server/appsettings.json` | Empty AWS/SMTP credential placeholders and SES host | No | Keep placeholders empty; rotate any historical AWS/SMTP credentials |
| `Will-Server-master/WillApp.Server/Shared/Providers/ConnectionStringProvider.cs` | Hardcoded PostgreSQL connection string shape with empty password | No | Replace later with secret-backed config; rotate any historical DB passwords |
| `Will-Server-master/WillApp.Server/Core/Configs/RSASecurityKey.cs` | Hardcoded RSA public key material | No | Replace later with OIDC discovery/JWKS; rotate Keycloak signing keys if private key exposure is suspected |
| `willapp-client-master/WillApp.Client/Core/Services/IdentityService.cs` | Universal default password in source | No, preserve for audit baseline | Critical Gate 4 repair; treat all historical accounts created this way as compromised |
| `willapp-client-master/WillApp.Client/Core/Middleware/OIDCTokenHandler.cs` | Token handling code reference | No | No active token found; review later during auth repair |
| `Will-Server-master/WillApp.Server/DataAccess/Dtos/Requests/DocumentAddDto.cs` | Document password field | No | Gate 4 data-protection review required |
| `Will-Server-master/WillApp.Server/DataAccess/Mappings/DocumentMappings.cs` | Document password mapping | No | Gate 4 data-protection review required |
| `Will-Server-master/WillApp.Server/Controllers/Documents/Queries/DownloadDocument/DownloadController.cs` | AWS credential config references and hardcoded bucket | No | Rotate any historical AWS keys; move to provider chain later |
| `Will-Server-master/WillApp.Server/Controllers/Documents/Queries/DownloadDocument/DownloadDocumentController.cs` | AWS credential config references and hardcoded bucket | No | Rotate any historical AWS keys; move to provider chain later |
| `Will-Server-master/WillApp.Server/DataAccess/Commands/AddDocumentCommand.cs` | AWS credential config references and hardcoded bucket | No | Rotate any historical AWS keys; move to provider chain later |
| `Will-Server-master/WillApp.Server/MailTemplates/AccountCreated.htm` | Password/setup wording in template | No | Replace when invite/password setup flow is approved |
| `Will-Server-master/WillApp.Server/MailTemplates/BrokerAccountCreated.htm` | Password/setup wording in template | No | Replace when invite/password setup flow is approved |
| `RECOVERY_AUDIT/required.env.example` | Example secret variable names with placeholder values | No | Safe example; keep placeholders only |

## Not Found

- No AWS access-key pattern was found.
- No RSA private key marker was found.
- No `.env` file was found.
- No production/staging database backup was found.
- No uploaded legal documents were found outside source/build output.
- No South African ID-number pattern was found in source candidate files.
- No active SMTP, Keycloak client secret, API token, or database password was identified in candidate source files.

## Commit Decision

The identified risks are inherited source-level design/configuration issues, not active credential material. They should be preserved in the baseline so future repairs are reviewable. Generated outputs and caches must remain excluded.

