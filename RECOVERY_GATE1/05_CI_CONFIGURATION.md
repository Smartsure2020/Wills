# CI Configuration

File added:

- `.github/workflows/recovery-build.yml`

## Behavior

The workflow:

- runs on pull requests and manual dispatch;
- uses .NET SDK 8.0.422;
- uses Node.js 22;
- restores client and server in locked mode;
- runs `npm ci`;
- builds Tailwind release CSS;
- builds client and API in Release;
- runs `dotnet test` for both solutions;
- reports NuGet and npm vulnerabilities without changing dependencies;
- does not deploy;
- does not require production secrets.

## External Access

CI will contact package registries for dependency restore and vulnerability metadata. It does not contact historical application services or databases.

