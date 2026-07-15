# Database Identity Check

Expected historical Wills database:

`elevate_protector`

Status:

Not completed in this Codex session.

Reason:

- PostgreSQL client tools (`psql`, `pg_dump`, and `pg_restore`) were not available in PATH.
- Historical PostgreSQL credentials are private to the user and must not be pasted into the prompt, written into Git, placed in command arguments, or printed in reports.
- This tool session does not provide a safe interactive password prompt for the historical database.

Required read-only checks still to run locally:

```sql
SELECT current_database(), current_user, version();

SELECT COUNT(*)
FROM information_schema.tables
WHERE table_schema = 'public';

SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
ORDER BY table_name;

SELECT extname
FROM pg_extension
ORDER BY extname;
```

Rules for the local run:

- Use an interactive password prompt.
- Do not put the password in the command line.
- Do not write credentials into Git.
- Do not query customer rows.
- Do not run destructive commands.
- Do not execute `Tables.sql`.
- Do not run EF migrations.

Recovered source model evidence:

The recovered source expects EF Core `DbSet` mappings for the relevant Wills tables, including:

- `calculation_item`
- `calculation_item_type`
- `country`
- `flow_item_document`
- `mail`
- `wishes`

Historical database result:

Pending. The connected database has not yet been confirmed as `elevate_protector` in this gate.
