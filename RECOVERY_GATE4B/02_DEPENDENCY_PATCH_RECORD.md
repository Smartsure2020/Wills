# Dependency Patch Record

Applied compatible .NET 8 patches:

| Package | Previous | Gate 4B | Result |
|---|---:|---:|---|
| MailKit | 4.1.0 | 4.16.0 | Direct advisory cleared; MimeKit/BouncyCastle transitive advisories cleared. |
| Npgsql | 8.0.1 | 8.0.3 | Direct advisory cleared. |
| Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.0 | 8.0.2 | Required compatible provider floor. |
| Microsoft.EntityFrameworkCore | 8.0.1 | 8.0.2 | Required by provider floor. |
| Microsoft.EntityFrameworkCore.Relational | 8.0.1 | 8.0.2 | Required by provider floor. |
| Microsoft.Extensions.Caching.Memory | 8.0.0 transitive | 8.0.1 direct | Advisory cleared. |
| Refit packages | 7.0.0 | 7.2.22 | Direct critical advisory cleared. |
| System.Text.Json | 8.0.0 transitive | 8.0.5 direct | Client advisory cleared. |
| System.Net.Http | 4.3.0 transitive in tests | 4.3.4 direct | Test-project advisory cleared. |
| System.Text.RegularExpressions | 4.3.0 transitive in tests | 4.3.1 direct | Test-project advisory cleared. |
| Ojave.Core | server 1.1.7, client 1.1.5 | 1.1.11 | Latest compatible patch applied. |

Remaining advisory:

| Package | Version | Source | Disposition |
|---|---:|---|---|
| AutoMapper | 12.0.1 | Transitive via `Ojave.Core` and exact `AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1` | Accepted for isolated private staging only. It remains a required remediation item before public staging or production. Direct override to AutoMapper `15.1.1` was tested and rejected because restore reported an exact dependency constraint violation and pulled a different IdentityModel line. Resolve by replacing/updating Ojave dependency in a dedicated gate. |

npm result:

- Before Gate 4B: `nanoid` and `postcss` moderate findings remained.
- Action: `npm audit fix`.
- After Gate 4B: `npm audit --audit-level=moderate` reports zero vulnerabilities.

Container dependency note:

- Docker Scout container findings remain separate from application package advisories.
- No package or base-image changes were made during final closure.
- Reported fixed-version families include Debian `openssl` / `gnutls28`, Alpine `expat` / `openssl` / `libxml2` / `curl`, and Go `stdlib` / `golang.org/x/crypto`, depending on image.
- Any base-image or third-party image replacement must be proposed with compatibility risk before implementation.
