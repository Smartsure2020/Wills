-- Gate 5B2A: Will Intake schema migration
-- Additive, idempotent migration for existing databases.
-- Fresh databases receive this shape automatically via EnsureCreatedAsync + EF model,
-- so every statement below must be safe to re-run against a database that already has it.

-- ============================================================
-- customer: new intake / personal / executor columns
-- ============================================================
ALTER TABLE customer ADD COLUMN IF NOT EXISTS initial text NOT NULL DEFAULT '';
ALTER TABLE customer ADD COLUMN IF NOT EXISTS maiden_name text NOT NULL DEFAULT '';
ALTER TABLE customer ADD COLUMN IF NOT EXISTS language text NOT NULL DEFAULT '';
ALTER TABLE customer ADD COLUMN IF NOT EXISTS intake_status integer NOT NULL DEFAULT 0;
ALTER TABLE customer ADD COLUMN IF NOT EXISTS submitted_at timestamp without time zone NULL;
ALTER TABLE customer ADD COLUMN IF NOT EXISTS submitted_by text NULL;
ALTER TABLE customer ADD COLUMN IF NOT EXISTS updated_at timestamp without time zone NULL;
ALTER TABLE customer ADD COLUMN IF NOT EXISTS row_version integer NOT NULL DEFAULT 1;
ALTER TABLE customer ADD COLUMN IF NOT EXISTS elevate_executor_nominated boolean NULL;
ALTER TABLE customer ADD COLUMN IF NOT EXISTS other_executor_nominated boolean NULL;
ALTER TABLE customer ADD COLUMN IF NOT EXISTS other_executor_name text NULL;
ALTER TABLE customer ADD COLUMN IF NOT EXISTS other_executor_relationship text NULL;

-- wishes_id becomes optional: existing customers keep their lookup wish, new intakes use customer_wishes
ALTER TABLE customer ALTER COLUMN wishes_id DROP NOT NULL;

-- marital_status_id becomes optional: draft intakes may not have a marital status yet
ALTER TABLE customer ALTER COLUMN marital_status_id DROP NOT NULL;

-- country_id becomes optional: draft intakes may not have a country selected yet
ALTER TABLE customer ALTER COLUMN country_id DROP NOT NULL;

-- ============================================================
-- relation: new personal-detail columns
-- ============================================================
ALTER TABLE relation ADD COLUMN IF NOT EXISTS initial text NOT NULL DEFAULT '';
ALTER TABLE relation ADD COLUMN IF NOT EXISTS maiden_name text NOT NULL DEFAULT '';
ALTER TABLE relation ADD COLUMN IF NOT EXISTS date_of_birth timestamp without time zone NULL;
ALTER TABLE relation ADD COLUMN IF NOT EXISTS id_number text NOT NULL DEFAULT '';

-- ============================================================
-- next_of_kin: new table, 1:1 with customer
-- ============================================================
CREATE TABLE IF NOT EXISTS next_of_kin
(
    id              serial PRIMARY KEY,
    customer_id     integer NOT NULL REFERENCES customer (id),
    name            text NOT NULL DEFAULT '',
    cell_number     text NOT NULL DEFAULT '',
    email_address   text NOT NULL DEFAULT '',
    relationship    text NOT NULL DEFAULT ''
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_next_of_kin_customer_id ON next_of_kin (customer_id);

-- ============================================================
-- customer_wishes: new table, 1:1 with customer
-- ============================================================
CREATE TABLE IF NOT EXISTS customer_wishes
(
    id              serial PRIMARY KEY,
    customer_id     integer NOT NULL REFERENCES customer (id),
    funeral_method  text NOT NULL DEFAULT '',
    living_will     boolean NOT NULL DEFAULT false,
    memorial        boolean NOT NULL DEFAULT false
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_customer_wishes_customer_id ON customer_wishes (customer_id);
