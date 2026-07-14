# Existing Dockerfile Review

## `willapp-client-master/Dockerfile`

- Base/build image: `node:lts`, then installs Microsoft package feed and `dotnet-sdk-8.0`.
- Runtime image: `nginx:1.25-alpine`.
- Build context assumption: `willapp-client-master`.
- Publish process: `dotnet publish` from `WillApp.Client`.
- npm/Tailwind handling: not explicit in Dockerfile; project build invokes npm targets.
- Exposed port: `80`.
- User: nginx default/root behavior.
- Health check: none.
- Risk: floating `node:lts`, `apt-get upgrade`, and compiled frontend URLs.

## `willapp-client-master/DockerfilePrePublished`

- Runtime-only `nginx:1.25-alpine`.
- Depends on existing `bin/Release/net8.0/publish/wwwroot`.
- Build context assumption: `willapp-client-master`.
- Risk: depends on prior local/Visual Studio publish output.

## `willapp-client-master/docker/nginx.conf`

- Serves SPA fallback with `try_files $uri /index.html`.
- Exposes nginx status at `/_/nginx/basic_status`.
- Suitable for local static smoke testing.

## `Will-Server-master/Dockerfile`

- Base/runtime image: `mcr.microsoft.com/dotnet/aspnet:8.0`.
- Build image: `mcr.microsoft.com/dotnet/sdk:8.0`.
- Build context assumption: `Will-Server-master`.
- Publish process: restore, build, publish.
- Exposed port: `8080`.
- User: `app`.
- Health check: none, but app exposes `/readyz`.
- Risk: `apt-get update` without full pinning; app configuration needed to avoid production services.

## Gate 2 Choice

The inherited Dockerfiles were not rewritten. Recovery-specific Dockerfiles were added:

- `willapp-client-master/Dockerfile.recovery`
- `Will-Server-master/Dockerfile.recovery`

This keeps Gate 2 isolated from production deployment assumptions.
