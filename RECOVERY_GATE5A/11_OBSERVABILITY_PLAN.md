# Observability Plan

Monitor `/readyz`, reverse-proxy availability/TLS, container health/restarts, PostgreSQL health and volume usage, document-volume usage, certificate expiry, backup success/checksum, and Mailpit queue growth. Alert on failed logins, repeated authorization denials, disk thresholds, database-volume thresholds, certificate expiry, and backup failure.

Use structured API logs with request/correlation IDs. Redact Authorization headers, cookies, passwords, reset links, document contents, and unnecessary personal data. Restrict log access to the staging operations group and define retention with the unresolved monitoring owner.
