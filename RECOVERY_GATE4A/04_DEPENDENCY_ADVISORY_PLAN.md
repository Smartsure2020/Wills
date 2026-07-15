# Dependency Advisory Plan

NuGet scan command:

- `dotnet list Will-Server-master\WillApp.Server\WillApp.Server.csproj package --vulnerable --include-transitive`
- `dotnet list willapp-client-master\WillApp.Client\WillApp.Client.csproj package --vulnerable --include-transitive`

Server NuGet findings:

- `MailKit 4.1.0`, moderate, top-level.
- `Npgsql 8.0.1`, high, top-level.
- `AutoMapper 12.0.1`, high, transitive through `Ojave.Core`.
- `BouncyCastle.Cryptography 2.2.1`, moderate, transitive.
- `Microsoft.Extensions.Caching.Memory 8.0.0`, high, transitive.
- `MimeKit 4.1.0`, high/moderate, transitive.
- `System.Formats.Asn1 7.0.0`, high, transitive.

Client NuGet findings:

- `Refit 7.0.0`, critical, top-level.
- `AutoMapper 12.0.1`, high, transitive.
- `Microsoft.Extensions.Caching.Memory 8.0.0`, high, transitive.
- `System.Text.Json 8.0.0`, high, transitive.

npm audit findings:

- `npm audit --json` returned 14 vulnerabilities: 7 moderate, 7 high.
- Findings are in the frontend build/tooling chain, including `postcss`, `braces`, `cross-spawn`, `flatted`, `glob`, `minimatch`, `picomatch`, `svgo`, and related transitive packages.

Container scan:

- `docker scout version` timed out in this environment. Container advisory classification remains pending on a machine with working Docker Scout or equivalent scanner.

Classification:

- Exploitable in current recovery runtime: `Npgsql` and `MailKit/MimeKit` may be runtime-reachable in API code, but production email is disabled and recovery DB is local-only.
- Development/build-chain: npm findings appear tied to frontend build tooling and static asset processing.
- Transitive: `AutoMapper`, caching, ASN.1, BouncyCastle, and several npm packages are transitive.
- Blocked by framework upgrade: none confirmed yet.
- Safely patchable within .NET 8: likely some Microsoft 8.x package patches, but this should be done in a separate compatibility pass with lockfile review.
- Requires separate compatibility work: `Refit`, `Ojave.Core` transitive findings, and broader npm build chain.

Gate 4A decision:

- No package upgrades were performed in this gate.
- The advisories are recorded for Gate 4B or a dedicated dependency patch gate.
- .NET 8 baseline remains unchanged.
