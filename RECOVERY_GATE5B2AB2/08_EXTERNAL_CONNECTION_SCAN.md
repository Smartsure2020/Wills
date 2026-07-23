# External Connection Scan

Same method as the Gate 5B2AB audit (the API container's Debian-slim base image has no `netstat`
or `ss`, only `curl` and `cat`) — read the kernel's raw TCP tables directly:

```
docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local exec api sh -c \
  "cat /proc/net/tcp; cat /proc/net/tcp6"
```

## Result

IPv4:
- One `LISTEN` row on `127.0.0.11` — Docker's embedded DNS resolver (internal, expected).
- Several `TIME_WAIT` rows, local `127.0.0.1:*` → remote `127.0.0.1:8080` — the container's own
  loopback health-check traffic (`curl -fsS http://127.0.0.1:8080/readyz`).
- One `ESTABLISHED` row: local `172.19.0.5:*` → remote `172.19.0.2:5432` — the API's own
  connection to `postgres-app` on the compose-internal `recovery-internal` network. Internal,
  expected, not external egress.

IPv6:
- One `LISTEN` row on `:::8080` (`0.0.0.0`-equivalent) — the API's own listening socket.

No `ESTABLISHED` row pointed at any address outside loopback or the compose-internal Docker
network (`172.19.0.0/16` range used by this project's `recovery-internal`/`recovery-browser`
networks). No AWS, no SMTP relay beyond the local `mailpit` container, no identity-manager egress.

## Conclusion

Consistent with the Gate 5B2AB audit's finding on the same stack: no external network egress from
the API container.
