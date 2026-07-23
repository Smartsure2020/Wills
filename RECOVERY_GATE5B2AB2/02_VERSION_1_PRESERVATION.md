# Version 1 Preservation

## Inspection at the start of this gate (Task 3)

Queried directly against the live shared recovery database before making any changes:

```sql
SELECT id, code, version, title, retired_at IS NOT NULL AS retired FROM checklist_template;
```
```
 id |    code     | version |                 title                  | retired
----+-------------+---------+----------------------------------------+---------
  1 | EXECUTOR_28 |       1 | Executor Administration Checklist (v1) | f
```

- **ID:** 1
- **RetiredAt (before this gate):** `NULL` — not retired yet.
- **Item count:** 28 (`SELECT COUNT(*) FROM checklist_template_item WHERE template_id = 1;` → 28).
- **Stale note (item 5):** `"In deceased's name"` — confirmed via
  `SELECT note FROM checklist_template_item WHERE template_id = 1 AND sequence_number = 5;`.
- **ChecklistInstance rows referencing it:** 2
  (`SELECT template_id, COUNT(*) FROM checklist_instance GROUP BY template_id;` → `1 | 2`).
- **Estate Matters using it:** matter id 1 (no `MatterReference` set — an older smoke-test record)
  and matter id 2 (`MatterReference = "AUDIT-SMOKE-001"`, created during the Gate 5B2AB audit
  per `RECOVERY_GATE5B2AB_AUDIT/13_COMMANDS_RUN.md`).

Because at least one Estate Matter already referenced version 1, it was treated as immutable per
Task 3's instruction, and no template-item wording was corrected in place.

## What was (and was not) changed

The only write made to the version-1 `checklist_template` row in this gate was:

```csharp
v1Template.RetiredAt = DateTime.UtcNow;
```

No `checklist_template_item` row belonging to version 1 was inserted, updated, or removed. No
`checklist_instance` or `checklist_instance_item` row was touched.

## Verification after the fix was deployed

Re-queried against the same live shared database after rebuilding and restarting the API with the
version-2 seeder:

```
 id |    code     | version |                 title                  | retired
----+-------------+---------+----------------------------------------+---------
  1 | EXECUTOR_28 |       1 | Executor Administration Checklist (v1) | t
  2 | EXECUTOR_28 |       2 | Executor Administration Checklist (v2) | f
```

```
 template_id | count
-------------+-------
           1 |    28
           2 |    28
```

```
 version |          note
---------+------------------------
       1 | In deceased's name        <- unchanged, exactly as before
       2 | In the deceased's name    <- corrected, new version only
```

```
 ci.template_id | count
-----------------+-------
               1 |     2   <- both pre-existing Estate Matters still linked to version 1
```

`GET /api/EstateMatter/Get?estateMatterId=1` was called live after the rebuild and returned
`templateVersion: 1`, 28 items, and the original stale item-5 note — the record opens exactly as
it did before this gate, unaffected.

## Conclusion

Version 1 is preserved byte-for-byte, including its historically stale wording, and remains fully
functional for the two Estate Matters that already reference it. It is now marked retired so it
is no longer offered to new Estate Matters, without any of its rows being mutated. Any future
wording correction (should one ever be needed again) requires a version 3, per the same pattern.
