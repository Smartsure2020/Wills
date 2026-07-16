# Container CVE Results

Docker Scout reports were completed outside Git under:

`C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\container-scans\gate4b`

The external report directory was reviewed but not copied into Git.

## Unique Image Results

| Image | Immutable image ID / digest | Critical | High | Base-image portion | Non-base or image-layer portion | Fixable critical/high reported |
|---|---|---:|---:|---|---|---|
| `willapp-recovery-api:latest` | `sha256:9467ec79e8066493f2df415c5c78164d632667c473640fd9179979cd3301eedb` | 1 | 30 | `debian:12-slim`: 1C / 15H | 0C / 15H inferred outside base image | 0C / 28H |
| `willapp-recovery-frontend:latest` | `sha256:620578521a92df1bfcf3f490ba6787e31d152e297b1e1e73184d4e45909729a1` | 4 | 32 | `nginx:1-alpine`: 4C / 32H | 0C / 0H inferred outside base image | 3C / 20H |
| `postgres:16.9-alpine3.22` | `sha256:7c688148e5e156d0e86df7ba8ae5a05a2386aaec1e2ad8e6d11bdf10504b1fb7` | 9 | 72 | `alpine:3`: 2C / 15H | 7C / 57H inferred outside base image | 9C / 72H |
| `quay.io/keycloak/keycloak:26.3.1` | `sha256:d9b4b8ff1627e43472cee278bab2da8dafeb082144addd2bfb0faa56a9be47d6` | 1 | 44 | `redhat/ubi9-micro:9.6`: 0C / 4H | 1C / 40H inferred outside base image | 1C / 38H |
| `axllent/mailpit:v1.27.8` | `sha256:6abc8e633df15eaf785cfcf38bae48e66f64beecdc03121e249d0f9ec15f0707` | 11 | 44 | `alpine:3`: 2C / 15H | 9C / 29H inferred outside base image | 11C / 43H |

## Critical And High Findings

- Critical container CVEs remain in every unique runtime image.
- High runtime CVEs remain in every unique runtime image.
- The frontend findings are fully attributable to the detected `nginx:1-alpine` base image in the quickview.
- The API has Debian base-image findings plus additional image-layer package findings; these are not treated as newly introduced application-code dependencies.
- PostgreSQL, Keycloak, and Mailpit findings are third-party image findings, split between base-image and image-layer packages.

## Fixed Versions And Update Signals

The detailed critical/high reports list fixed versions for many package families. Examples include:

- API Debian packages: `openssl` fixed in `3.0.20-1~deb12u2`, `3.0.19-1~deb12u2`, and `3.0.18-1~deb12u2`; `gnutls28` fixed in `3.7.9-2+deb12u7`; some Perl findings are marked `Not Fixed`.
- Frontend Alpine packages: `expat` fixed in `2.6.3-r0`, `2.7.0-r0`, and `2.7.2-r0`; `openssl` fixed in `3.1.6-r0`, `3.1.7-r0`, and `3.1.8-r1`; `libxml2` fixed in `2.11.8-r0` / `2.11.8-r1`; some findings are marked `Not Fixed`.
- PostgreSQL image packages: Go `stdlib` fixed versions include `1.24.13`, `1.21.11`, `1.19.9`, `1.19.8`, `1.25.11`, `1.25.10`, and `1.25.9`.
- Mailpit image packages: `golang.org/x/crypto` fixed versions include `0.52.0` and `0.43.0`; Alpine `openssl` fixed versions include `3.5.5-r0`, `3.5.6-r0`, and `3.5.7-r0`.
- Scout quickview reported a refreshed `nginx:1-alpine` base image with 0C / 0H and `nginx:1-alpine-slim` with 0C / 0H for the frontend image, but that is a base-image change and was not applied in this closure.

## Decision

- No package, base-image, or third-party image changes were made during final Gate 4B closure.
- Container CVEs are accepted only for isolated private staging.
- These CVEs remain blockers for public staging or production until a dedicated compatibility-reviewed remediation gate is approved.
