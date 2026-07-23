-- Gate 5B2C: Estate Fees Calculator Exact Workbook Parity
-- Additive, idempotent migration for existing databases.
-- Fresh databases receive this shape automatically via EnsureCreatedAsync + EF model,
-- so every statement below must be safe to re-run against a database that already has it.
-- No DROP / no destructive statements. Everything from Gates 5B1A/5B1A.1/5B2A/5B2B/5B2AB/5B2AB.2
-- is untouched -- Will Intake, intake history, Estate Matter, and the 28-step checklist are not
-- modified by this migration.

-- ============================================================
-- estate_calculator_ruleset: versioned header row for one workbook-parity ruleset. Immutable
-- once seeded (enforced in application code -- see EstateCalculatorRulesetGuard); a workbook
-- correction inserts a new (code, version) row, never edits this one in place.
-- ============================================================
CREATE TABLE IF NOT EXISTS estate_calculator_ruleset
(
    id                      serial PRIMARY KEY,
    code                    text NOT NULL,
    version                 integer NOT NULL,
    title                   text NOT NULL DEFAULT '',
    workbook_filename       text NOT NULL DEFAULT '',
    workbook_sha256         text NOT NULL DEFAULT '',
    trust_admin_fee_percent numeric(10,4) NOT NULL DEFAULT 0,
    trust_discount_rate     numeric(19,18) NOT NULL DEFAULT 0,
    approval_status         integer NOT NULL DEFAULT 0,
    effective_from          timestamp without time zone NULL,
    retired_at              timestamp without time zone NULL,
    date_created            timestamp without time zone NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_estate_calculator_ruleset_code_version ON estate_calculator_ruleset (code, version);

-- ============================================================
-- estate_calculator_ruleset_tariff: one flat rate/threshold constant per row, traceable to a
-- workbook cell or formula literal via source_cell (see EstateCalculatorRulesetV1Catalog).
-- ============================================================
CREATE TABLE IF NOT EXISTS estate_calculator_ruleset_tariff
(
    id          serial PRIMARY KEY,
    ruleset_id  integer NOT NULL REFERENCES estate_calculator_ruleset (id),
    code        text NOT NULL,
    label       text NOT NULL DEFAULT '',
    source_cell text NOT NULL DEFAULT '',
    amount      numeric(28,8) NOT NULL DEFAULT 0
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_estate_calculator_ruleset_tariff_ruleset_code ON estate_calculator_ruleset_tariff (ruleset_id, code);

-- ============================================================
-- estate_calculator_ruleset_plan: MIB/ILB/EOP/GAP row per plan (Data!C5:G12). mib is NULL for
-- Feeplan Classic -- its MIB is a live formula (Calculator!J5*90%), computed at request time,
-- never stored as a static number.
-- ============================================================
CREATE TABLE IF NOT EXISTS estate_calculator_ruleset_plan
(
    id          serial PRIMARY KEY,
    ruleset_id  integer NOT NULL REFERENCES estate_calculator_ruleset (id),
    plan_code   integer NOT NULL,
    mib         numeric(29,2) NULL,
    ilb         numeric NOT NULL DEFAULT 0,
    eop         numeric NOT NULL DEFAULT 0,
    gap         numeric NOT NULL DEFAULT 0,
    source_row  text NOT NULL DEFAULT ''
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_estate_calculator_ruleset_plan_ruleset_plan_code ON estate_calculator_ruleset_plan (ruleset_id, plan_code);

-- ============================================================
-- estate_calculator_ruleset_conveyance_band: one row of the conveyancing scale
-- (Data!F82:I86, named range "Conveyance"). increment_fee/increment_value are NULL for band 0.
-- ============================================================
CREATE TABLE IF NOT EXISTS estate_calculator_ruleset_conveyance_band
(
    id              serial PRIMARY KEY,
    ruleset_id      integer NOT NULL REFERENCES estate_calculator_ruleset (id),
    band_index      integer NOT NULL,
    lower_bound     numeric NOT NULL DEFAULT 0,
    base_fee        numeric NOT NULL DEFAULT 0,
    increment_fee   numeric NULL,
    increment_value numeric NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_estate_calculator_ruleset_conveyance_band_ruleset_index ON estate_calculator_ruleset_conveyance_band (ruleset_id, band_index);

-- ============================================================
-- estate_calculation_snapshot: insert-only. No update/delete path is exposed anywhere in the
-- application (mirrors customer_intake_history). Linked to a Customer and/or an Estate Matter;
-- created_by is always the authenticated account, never a client-supplied value.
-- ============================================================
CREATE TABLE IF NOT EXISTS estate_calculation_snapshot
(
    id                    bigserial PRIMARY KEY,
    ruleset_id            integer NOT NULL REFERENCES estate_calculator_ruleset (id),
    customer_id           integer NULL REFERENCES customer (id),
    estate_matter_id      integer NULL REFERENCES estate_matter (id),
    created_by            text NULL REFERENCES account (id),
    date_created          timestamp without time zone NOT NULL,
    label                 text NULL,
    input_payload_json    text NOT NULL DEFAULT '',
    output_payload_json   text NOT NULL DEFAULT '',
    workbook_sha256       text NOT NULL DEFAULT ''
);

CREATE INDEX IF NOT EXISTS ix_estate_calculation_snapshot_customer_id ON estate_calculation_snapshot (customer_id);
CREATE INDEX IF NOT EXISTS ix_estate_calculation_snapshot_estate_matter_id ON estate_calculation_snapshot (estate_matter_id);
