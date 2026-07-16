# Template And Search Authorization

Template policy:

- source behavior indicates templates are global shared configuration;
- authenticated reads remain available for legitimate workflows;
- create/delete now require manage-all.

Search/list policy:

- paged customer search already filtered in the database query;
- free-text `/api/Customer/search` now filters by ownership/manage-all before materializing DTOs.

Remaining:

- deeper seeded cross-user integration tests are still recommended once non-admin disposable users are available.
