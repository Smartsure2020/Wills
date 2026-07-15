# OIDC And CORS Hardening

OIDC/JWT changes:

- Recovery mode still uses local Keycloak metadata and JWKS through `RecoveryKeycloakBackchannelHandler`.
- Recovery mode keeps `RequireHttpsMetadata = false` only for local container HTTP.
- Non-recovery mode now uses `Authority`/`MetadataAddress` and `RequireHttpsMetadata = true`.
- Issuer validation remains exact through `ValidIssuer`.
- Lifetime validation remains enabled with zero clock skew.
- Signing-key validation remains enabled.
- Expected client validation checks `azp` or `aud`.
- The unused hardcoded RSA signing-key helper files were removed.

Negative JWT tests added:

- Wrong issuer rejected.
- Wrong audience rejected.
- Expired token rejected.
- Unsigned token rejected.
- Invalid signature rejected.
- Token from another realm rejected.
- Valid local token accepted by the validation fixture.

CORS changes:

- Recovery allowed origin is explicitly `http://localhost:5080`.
- Later staging origins must come from configuration.
- Wildcard origin plus credentials was removed.
- Tests assert `AllowAnyOrigin()` and `SetIsOriginAllowed(origin => true)` are absent.

Known limitation:

- Full end-to-end JWT negative tests against the running API would require a test host or controlled Keycloak realm mutation. Gate 4A uses executable token-validation tests plus source assertions.
