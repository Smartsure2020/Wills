# Dependency Baseline

## NuGet

Source used:

- `https://api.nuget.org/v3/index.json`

Lock files created:

- `willapp-client-master/WillApp.Client/packages.lock.json`
- `Will-Server-master/WillApp.Server/packages.lock.json`

Confirmed inherited `Ojave.Core` versions:

- Client: `Ojave.Core` 1.1.5
- Server: `Ojave.Core` 1.1.7

No package versions were intentionally changed.

## npm

Frontend package lock preserved:

- `willapp-client-master/WillApp.Client/package-lock.json`

Install command used by scripts:

- `npm ci --cache .\.npm-cache`

No `npm audit fix`, force upgrade, or broad package upgrade was run.

## Known Vulnerabilities

.NET:

- Client: `Refit` 7.0.0 critical vulnerability.
- Client transitive: `AutoMapper`, `Microsoft.Extensions.Caching.Memory`, `System.Text.Json` high vulnerabilities.
- Server: `MailKit` moderate and `Npgsql` high vulnerabilities.
- Server transitive: `AutoMapper`, `BouncyCastle.Cryptography`, `Microsoft.Extensions.Caching.Memory`, `MimeKit`, `System.Formats.Asn1`.

npm:

- 14 vulnerabilities reported: 7 moderate, 7 high.

## Open Licensing Question

`Ojave.Core` restores from NuGet.org, but the right to use, modify, and redistribute it remains unconfirmed. Obtain package ownership/license confirmation before production recovery.

