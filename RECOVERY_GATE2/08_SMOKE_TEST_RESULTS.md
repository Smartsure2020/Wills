# Smoke Test Results

Only non-business smoke tests were performed.

| Test | Result |
| --- | --- |
| Frontend static root | `http://localhost:5080/ -> 200 OK` |
| API health | `http://localhost:5081/readyz -> 200 OK` |
| Keycloak realm endpoint | `http://localhost:8081/realms/master -> 200 OK` |
| Mailpit UI | `http://localhost:8025/ -> 200 OK` |
| App PostgreSQL health | healthy |
| Keycloak PostgreSQL health | healthy |
| Database host-port exposure | app/keycloak PostgreSQL expose no host ports |
| Runtime logs contain old production hostnames | No |
| Outbound email sent | No evidence; Mailpit only |
| S3 call occurred | No evidence |
| Historical identity-manager call occurred | No evidence |

## Not Tested

- Customer creation.
- Document upload/download.
- Account creation.
- Keycloak application user creation.
- Will workflows.
- Calculations.
- Real ID numbers or real customer data.
