# Database Backup Validation

Status:

Not completed in this Codex session.

Reason:

The historical database identity check could not be completed safely because PostgreSQL client tools were not available in PATH and credentials must remain outside the prompt, command arguments, Git, and reports.

Backups expected after successful database identity confirmation:

- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\database\elevate-protector-full.dump`
- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\database\elevate-protector-schema.sql`

Required backup constraints:

- Use `pg_dump`.
- Use interactive password prompting.
- Use `--no-owner`.
- Use `--no-acl`.
- Do not use destructive options.
- Do not print credentials.
- Do not print customer row values.

Required validation after backup:

```powershell
pg_restore --list "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\database\elevate-protector-full.dump"
```

Fields still pending:

- PostgreSQL server version.
- Full dump size.
- Full dump SHA-256.
- Schema export SHA-256.
- Table count.
- Sequence count.
- Function count.
- Extensions.
- Confirmation that schema and data are included.
- Confirmation whether these tables exist in the historical database:
  - `calculation_item`
  - `calculation_item_type`
  - `country`
  - `flow_item_document`
  - `mail`
  - `wishes`

No database backup file is committed to Git.
