# Reproducible Build Results

Added:

- `global.json` pinning SDK `8.0.422` with `latestFeature` roll-forward.

Build results:

- server restore: passed;
- server build: passed;
- recovery/security tests: passed 21/21;
- client restore: passed;
- client `RECOVERY_LOCAL` build: passed;
- API Docker image rebuild: passed;
- frontend Docker image rebuild: completed, although the controlling shell command timed out after image creation.

Rebuilt image IDs:

- API: `sha256:9467ec79e8066493f2df415c5c78164d632667c473640fd9179979cd3301eedb`
- Frontend: `sha256:620578521a92df1bfcf3f490ba6787e31d152e297b1e1e73184d4e45909729a1`

Container image match:

- API container uses rebuilt API image ID.
- Frontend container uses rebuilt frontend image ID.

Health:

- all six recovery containers healthy after recreate.
