# Docker Image Inventory

Docker preflight:

- Docker client: available.
- Docker Compose: `5.3.0`.
- Docker context: `desktop-linux`.
- Docker engine: Linux container engine became available after starting Docker Desktop.
- Available C: drive free space during preflight: `150229852160` bytes.

Approved images pulled:

| Image | RepoDigest | Image ID | Created | OS/Arch | Local size from inspect | Docker images size |
| --- | --- | --- | --- | --- | ---: | ---: |
| `juanpaulvdmerwe/elevate-protector-web:prod` | `juanpaulvdmerwe/elevate-protector-web@sha256:649aed0950b631cce764ec429b905ba6ca050c477827a00caf6ad8453c2cb2cb` | `sha256:649aed0950b631cce764ec429b905ba6ca050c477827a00caf6ad8453c2cb2cb` | `2024-10-22T02:07:59.736180333Z` | `linux/amd64` | `51561043` | `156MB` |
| `juanpaulvdmerwe/elevate-protector-coreapi:prod` | `juanpaulvdmerwe/elevate-protector-coreapi@sha256:c310f3da5561d622364730badf1754ac2ae1bed8b4628a48f1cd8c544ada47ef` | `sha256:c310f3da5561d622364730badf1754ac2ae1bed8b4628a48f1cd8c544ada47ef` | `2024-10-22T02:35:30.118350448Z` | `linux/amd64` | `119497841` | `400MB` |
| `juanpaulvdmerwe/identity-manager:prod` | `juanpaulvdmerwe/identity-manager@sha256:396c6e925f28fbbed95a475d27c18886289c2bbc53231534dc86c163558b5e4b` | `sha256:396c6e925f28fbbed95a475d27c18886289c2bbc53231534dc86c163558b5e4b` | `2024-10-02T17:55:35Z` | `linux/amd64` | `72940122` | `279MB` |

Image configuration:

| Image | Exposed ports | Entrypoint | Command | Working directory | User | Health check | Labels |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `elevate-protector-web` | `80/tcp` | `/docker-entrypoint.sh` | `nginx -g daemon off;` | `/usr/share/nginx/html` | default/root | none in inspect output | `maintainer=NGINX Docker Maintainers <docker-maint@nginx.com>` |
| `elevate-protector-coreapi` | `8080/tcp` | `dotnet WillApp.Server.dll` | none | `/app` | `app` | none in inspect output | none in inspect output |
| `identity-manager` | `80/tcp` | `/docker-entrypoint.sh` | `nginx -g daemon off;` | default | default/root | none in inspect output | `maintainer=NGINX Docker Maintainers <docker-maint@nginx.com>` |

Environment variable names observed:

- `elevate-protector-web`: `PATH`, `NGINX_VERSION`, `PKG_RELEASE`, `NJS_VERSION`, `NJS_RELEASE`.
- `elevate-protector-coreapi`: `PATH`, `APP_UID`, `ASPNETCORE_HTTP_PORTS`, `DOTNET_RUNNING_IN_CONTAINER`, `DOTNET_VERSION`, `ASPNET_VERSION`, `TZ`.
- `identity-manager`: `PATH`, `NGINX_VERSION`, `NJS_VERSION`, `NJS_RELEASE`, `PKG_RELEASE`, `DYNPKG_RELEASE`.

Environment values are intentionally not used for secrets and no secrets were printed.

Offline TAR copies saved outside Git:

| File | Size bytes | SHA-256 |
| --- | ---: | --- |
| `docker\elevate-protector-web-prod.tar` | `51577344` | `4B3E8EC0AF06237B5E67359A8AB0D3BA384E94B556455249EEF90507D8D76CB8` |
| `docker\elevate-protector-coreapi-prod.tar` | `119515648` | `2FFE360373BE256605EFDF94353083D7181FB5F15F93BA8F0289DECBCB365F2E` |
| `docker\identity-manager-prod.tar` | `72952832` | `CBDA8A578B81716E5ED68390FC5B136F792740040778C09B419067015C64F040` |

The TAR files are stored under `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\docker` and are not committed.
