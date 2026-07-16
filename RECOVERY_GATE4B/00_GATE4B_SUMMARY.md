# Gate 4B Summary

Branch: `recovery/gate-4b-staging-candidate`

Scope: security completion, dependency patching, and local staging-candidate verification only.

Gate 4B hardened the remaining known authorization gaps from Gate 4A:

- account list/create/update routes now require explicit manage-all or self-scope decisions;
- ordinary users cannot enumerate accounts;
- ordinary users cannot set or change `ManageAll`;
- administrator demotion is blocked when it would remove the final active manage-all account;
- customer free-text search now uses server-side ownership filtering before materialization;
- global template create/delete now require manage-all;
- flow-item document listing and upload linkage validate the flow item to customer ownership chain.

Dependency patching was partially completed:

- direct MailKit, Npgsql, Refit, npm, and Microsoft transitive advisories were patched within .NET 8;
- `Ojave.Core` was patched to `1.1.11`;
- the remaining NuGet advisory is `AutoMapper 12.0.1`, pinned by `Ojave.Core` and `AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1`;
- a direct AutoMapper `15.1.1` override was tested and rejected because it violated an exact dependency constraint and pulled in a different IdentityModel line.

Reproducibility improvement:

- added `global.json` pinning local SDK selection to .NET `8.0.422`;
- regenerated lock files under .NET 8 so Docker locked-mode restore matches the recovery build environment.

Verification status:

- recovery/security tests pass 21/21;
- server build passes;
- client `RECOVERY_LOCAL` build passes;
- npm audit reports zero vulnerabilities;
- API and frontend images rebuild from source;
- recreated containers use rebuilt images;
- all six recovery containers are healthy;
- authenticated API smoke passes;
- unauthenticated protected API returns 401;
- CORS allow/deny smoke passes;
- frontend security headers are present;
- no real external production/historical endpoint contact was observed.

Not complete for staging:

- Docker Scout CVE scans timed out and must be completed with a working scanner;
- visible human browser regression after Gate 4B still requires human acceptance;
- cross-user smoke could not be fully exercised against the fresh database because only the local administrator exists.
