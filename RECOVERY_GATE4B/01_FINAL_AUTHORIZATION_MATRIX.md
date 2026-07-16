# Final Authorization Matrix

| Route area | Decision | Gate 4B result |
|---|---|---|
| `/api/Account/current` | authenticated self-read | Current token subject only. |
| `/api/Account/GetList` | manage-all only | Hardened with `CanManageAllAsync`. Ordinary users cannot enumerate accounts. |
| `/api/Account/create` | manage-all only | Hardened with `CanManageAllAsync`. Ordinary users cannot create elevated accounts or set `ManageAll`. |
| `/api/Account/update` | self or manage-all | Hardened with `CanAccessAccountAsync`; ordinary self-update cannot change `ManageAll`; final active manage-all account cannot be demoted. |
| `/api/Customer/AdvancedSearch` | owner/assigned or manage-all | Existing database-side filter retained. |
| `/api/Customer/search` | owner/assigned or manage-all | Hardened with `FilterByAdmin` before DTO materialization. |
| Customer detail/documents/calculations | owner/assigned or manage-all | Gate 4A guards retained. |
| Customer assign broker | manage-all only | Gate 4A guard retained. |
| Template read | authenticated shared configuration | Read retained for legitimate workflows. |
| Template create/delete | manage-all only | Hardened with `CanManageAllAsync`. |
| Document upload | owner/assigned or manage-all | Gate 4A customer guard retained; Gate 4B adds customer-to-flow-item chain validation. |
| Document download/delete/move | owner/assigned or manage-all | Gate 4A document guards retained. |
| Flow item documents | owner/assigned or manage-all | Gate 4B validates flow item access and document/customer chain. |
| Flow list/detail/create/update | owner/assigned or manage-all | Gate 4A flow guards retained. |
| Data manager lookup routes | authenticated shared reference | No record ownership model in source. |

No sensitive route remains classified as unknown in this recovery matrix.
