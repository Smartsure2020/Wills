# Security And Privacy Risk Register

| ID | Risk | Severity | Evidence | Minimum safe remedy |
| --- | --- | --- | --- | --- |
| R1 | Universal default password for new Keycloak users | Critical | `IdentityService.cs` sends `Password@123` | Replace with invite/password setup or one-time credential flow |
| R2 | Missing identity-manager source | Critical | Client calls external service not supplied | Obtain source or replace with server-side admin adapter |
| R3 | JWT validation uses hardcoded public key and no audience validation | Critical | `Program.cs`, `RSASecurityKey.cs` | Use OIDC discovery/JWKS, validate issuer and audience |
| R4 | CORS allows any origin with credentials | Critical | `SetIsOriginAllowed(origin => true).AllowCredentials()` | Exact allowlist per environment |
| R5 | Record-level authorization not visible | Critical | Controllers accept customer/document IDs with only `[Authorize]` | Add policy and ownership checks |
| R6 | Document passwords stored as plaintext fields | High | `Document.Password` and upload request | Avoid storing passwords or protect with approved secret handling |
| R7 | S3 bucket hardcoded and explicit AWS keys passed to service | High | bucket `elevateyou`, `BasicAWSCredentials` | Use env config plus workload identity/provider chain |
| R8 | SQL schema incomplete | High | EF tables missing from `Tables.sql` | Recover real schema or reviewed baseline migration |
| R9 | Mail routine may delete failed sends | High | Routine removes mail after `SendAsync`; `SendAsync` swallows exceptions | Return send result, retry, dead-letter, idempotency |
| R10 | Sensitive PII broadly returned by endpoints | High | customer DTOs include ID number, income, DOB, relation data | Minimize DTOs and enforce role-specific views |
| R11 | No tests | High | `dotnet test` ran no test projects | Add unit/integration/security tests |
| R12 | Vulnerable packages | High | npm and .NET audit results | Patch within .NET 8 baseline first |
| R13 | Empty catch blocks and swallowed exceptions | Medium | multiple commands/routines | Structured logging and observable failures |

## POPIA Note

This audit does not claim POPIA compliance. Technical gaps requiring later legal/privacy review include South African ID numbers, date of birth, income, family/relation details, donor/smoking information, uploaded wills/legal documents, document passwords, email addresses, and phone numbers.

