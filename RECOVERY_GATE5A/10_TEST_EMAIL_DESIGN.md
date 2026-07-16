# Test Email Design

Use Mailpit on the private network only. Sender: `wills-staging@<approved-company-domain>` (UNRESOLVED). Recipient allowlist: staging `.invalid` addresses and explicitly approved test mailboxes only (UNRESOLVED). Block production domains and arbitrary external recipients at the SMTP/network boundary.

Mailpit UI is available only through a VPN/IP-restricted reverse-proxy location. Log message ID, recipient class, subject classification, and delivery result; never log tokens or reset links. Password-reset tests use synthetic users and verify capture in Mailpit. Production SMTP remains disabled.
