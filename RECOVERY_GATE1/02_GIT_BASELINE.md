# Git Baseline

## Repository

Git was initialized at:

`C:\Users\renault\Documents\AI\WILLAPP`

This common parent contains both inherited solutions:

- `willapp-client-master/`
- `Will-Server-master/`

No remote is configured.

## Included In Baseline

- Client source and project files.
- Server source and project files.
- Existing documentation: `App Documentation.docx`.
- Recovery audit documents.
- Gate 1 documents.
- Build scripts.
- GitHub Actions workflow.
- NuGet `packages.lock.json` files.
- Existing npm `package-lock.json` files.

## Excluded By `.gitignore`

- `bin/`
- `obj/`
- `node_modules/`
- `.npm-cache/`
- `.dotnet-home/`
- `.vs/`
- local `.vscode` state except common project config files
- `*.user`
- `*.suo`
- `appsettings.Local.json`
- `appsettings.Production.json`
- `.env`
- `.env.*`
- user secrets
- certificates and private keys
- database backups and dumps
- publish output
- local logs
- temporary uploads

## Notes

The `.gitignore` is intentionally conservative around secrets and generated outputs while preserving real source files, documentation, lock files, and audit artifacts.

