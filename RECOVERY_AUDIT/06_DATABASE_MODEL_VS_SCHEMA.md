# Database Model Vs Schema

## Summary

The supplied SQL is incomplete compared with the EF Core model. A clean database cannot be safely recreated from the supplied source alone without either recovering the real schema/seed data or explicitly reconstructing a reviewed baseline migration.

## Machine-Readable Comparison

```json
{
  "ef_model_tables": [
    "account",
    "account_type",
    "calculation_item",
    "calculation_item_type",
    "country",
    "customer",
    "customer_relation",
    "document",
    "document_template",
    "document_version",
    "flow",
    "flow_control",
    "flow_control_item",
    "flow_item",
    "flow_item_document",
    "flow_type",
    "mail",
    "marital_status",
    "relation",
    "relation_type",
    "wishes"
  ],
  "sql_tables": [
    "account_type",
    "account",
    "marital_status",
    "customer",
    "document_template",
    "document",
    "document_version",
    "relation_type",
    "relation",
    "customer_relation",
    "flow_type",
    "flow",
    "flow_control",
    "flow_control_item",
    "flow_item"
  ],
  "missing_from_sql": [
    "calculation_item",
    "calculation_item_type",
    "country",
    "flow_item_document",
    "mail",
    "wishes"
  ],
  "known_mismatches": [
    "EF maps customer.country_id and customer.wishes_id, but country and wishes tables are absent from SQL.",
    "EF maps document.password, document.content_type, document.active and document.path; SQL must be verified for all mapped columns.",
    "EF maps mail queue table used by Quartz; SQL does not create mail.",
    "EF maps calculation tables used by customer calculations; SQL does not create them.",
    "EF maps flow_item_document join table; SQL does not create it."
  ],
  "migrations_found": false,
  "seed_scripts_found": false,
  "clean_recreate_from_source_alone": false
}
```

## Required Lookup/Seed Data

Do not invent production seed data. Obtain or reconstruct with business review:

- Account types.
- Countries.
- Marital statuses.
- Wishes.
- Relation types.
- Flow types.
- Flow control items.
- Flow item document/template mappings.
- Document templates.
- Calculation item types.

## Recommendation

Preferred: recover schema and seed data from an existing database backup.

Fallback: generate an initial EF migration from the verified model and compare against the real production schema before any deployment.

Last resort: reconstruct a baseline SQL migration with explicit column, key, index, nullable, default, and seed-data review.

