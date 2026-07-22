-- Gate 5B2B: Estate Matter and Executor Administration Workflow
-- Additive, idempotent migration for existing databases.
-- Fresh databases receive this shape automatically via EnsureCreatedAsync + EF model,
-- so every statement below must be safe to re-run against a database that already has it.
-- No DROP / no destructive statements. New tables only -- Flow/FlowControl/FlowItem/Customer
-- and everything from Gate 5B2A are untouched.

-- ============================================================
-- estate_matter: one per Estate Matter opened for a Customer.
-- Schema deliberately does not enforce "one matter per customer" -- multiple matters are
-- allowed; accidental duplicate creation is prevented in the application layer instead.
-- ============================================================
CREATE TABLE IF NOT EXISTS estate_matter
(
    id              serial PRIMARY KEY,
    customer_id     integer NOT NULL REFERENCES customer (id),
    matter_reference text NOT NULL DEFAULT '',
    status          integer NOT NULL DEFAULT 0,
    opened_date     timestamp without time zone NOT NULL,
    closed_date     timestamp without time zone NULL,
    assigned_owner  text NULL REFERENCES account (id),
    created_by      text NULL REFERENCES account (id),
    date_created    timestamp without time zone NOT NULL,
    updated_at      timestamp without time zone NULL,
    row_version     integer NOT NULL DEFAULT 1
);

CREATE INDEX IF NOT EXISTS ix_estate_matter_customer_id ON estate_matter (customer_id);

-- ============================================================
-- checklist_template / checklist_template_item: versioned management-supplied template.
-- A template version becomes immutable once any checklist_instance references it (enforced in
-- application code -- see ChecklistTemplateGuard); later changes require a new version row.
-- ============================================================
CREATE TABLE IF NOT EXISTS checklist_template
(
    id              serial PRIMARY KEY,
    code            text NOT NULL,
    version         integer NOT NULL,
    title           text NOT NULL DEFAULT '',
    effective_from  timestamp without time zone NOT NULL,
    retired_at      timestamp without time zone NULL,
    approval_status integer NOT NULL DEFAULT 0,
    date_created    timestamp without time zone NOT NULL,
    created_by      text NULL REFERENCES account (id)
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_checklist_template_code_version ON checklist_template (code, version);

CREATE TABLE IF NOT EXISTS checklist_template_item
(
    id                  serial PRIMARY KEY,
    template_id         integer NOT NULL REFERENCES checklist_template (id),
    sequence_number     integer NOT NULL,
    action_verb         text NOT NULL DEFAULT '',
    title               text NOT NULL DEFAULT '',
    note                text NULL,
    legal_review_status integer NOT NULL DEFAULT 0,
    rule_metadata_json  text NULL,
    active              boolean NOT NULL DEFAULT true
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_checklist_template_item_template_sequence ON checklist_template_item (template_id, sequence_number);

-- ============================================================
-- checklist_instance / checklist_instance_item: instantiated 28-step checklist for one Estate
-- Matter. checklist_instance intentionally has no persisted progress-summary column -- progress
-- is always computed from checklist_instance_item rows at read time.
-- ============================================================
CREATE TABLE IF NOT EXISTS checklist_instance
(
    id              serial PRIMARY KEY,
    estate_matter_id integer NOT NULL REFERENCES estate_matter (id),
    template_id     integer NOT NULL REFERENCES checklist_template (id),
    date_created    timestamp without time zone NOT NULL,
    created_by      text NULL REFERENCES account (id)
);

CREATE INDEX IF NOT EXISTS ix_checklist_instance_estate_matter_id ON checklist_instance (estate_matter_id);

CREATE TABLE IF NOT EXISTS checklist_instance_item
(
    id                      serial PRIMARY KEY,
    checklist_instance_id   integer NOT NULL REFERENCES checklist_instance (id),
    template_item_id        integer NOT NULL REFERENCES checklist_template_item (id),
    status                  integer NOT NULL DEFAULT 0,
    status_date             timestamp without time zone NULL,
    assigned_to             text NULL REFERENCES account (id),
    actor_account_id        text NULL REFERENCES account (id),
    notes                   text NULL,
    na_reason               text NULL,
    completed_at            timestamp without time zone NULL,
    row_version             integer NOT NULL DEFAULT 1
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_checklist_instance_item_instance_template_item ON checklist_instance_item (checklist_instance_id, template_item_id);

-- ============================================================
-- checklist_item_history: append-only audit trail. No update/delete path is exposed anywhere
-- in the application -- history rows are never overwritten when status changes.
-- ============================================================
CREATE TABLE IF NOT EXISTS checklist_item_history
(
    id                          bigserial PRIMARY KEY,
    checklist_instance_item_id  integer NOT NULL REFERENCES checklist_instance_item (id),
    previous_status             integer NULL,
    new_status                  integer NOT NULL,
    actor_account_id            text NOT NULL REFERENCES account (id),
    occurred_at                 timestamp without time zone NOT NULL,
    notes                       text NULL,
    correlation_id              text NULL
);

CREATE INDEX IF NOT EXISTS ix_checklist_item_history_instance_item_id ON checklist_item_history (checklist_instance_item_id);

-- ============================================================
-- checklist_item_document: optional link to an existing, already-authorized Document row.
-- Not an upload endpoint -- no file paths are stored here.
-- ============================================================
CREATE TABLE IF NOT EXISTS checklist_item_document
(
    checklist_instance_item_id integer NOT NULL REFERENCES checklist_instance_item (id),
    document_id                 bigint NOT NULL REFERENCES document (id),
    PRIMARY KEY (checklist_instance_item_id, document_id)
);
