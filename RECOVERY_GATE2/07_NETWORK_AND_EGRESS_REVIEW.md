# Network And Egress Review

## Startup Behavior

- API starts without contacting S3.
- API starts without contacting SES.
- API starts without contacting historical Keycloak.
- API starts without contacting identity-manager.
- Frontend static hosting starts without contacting historical services.
- Keycloak starts in local `start-dev` mode and creates its own local master/bootstrap state.

## Quartz Mail Routine

The Quartz `SendMailsRoutine` starts automatically and queries the missing local `mail` table every two minutes. Because no schema exists, PostgreSQL logs:

```text
relation "mail" does not exist
```

No email is sent because the query fails before SMTP send.

## Log Scan

Container logs were scanned for:

- `auth.ojave.com`
- `identity-manager.elevateprotector.online`
- `elevateprotector.online`
- `coreapi.elevateprotector.online`
- `db.elevateprotector.online`
- `email-smtp.eu-north-1.amazonaws.com`
- S3 bucket references

No matches were found in runtime logs.

## Frontend Bundle Scan

The running frontend bundle was scanned for historical production hostnames. No matches were found.
