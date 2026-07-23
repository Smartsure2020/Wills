-- Gate 5B2AB conformance-audit remediation.
-- Additive/relaxing, idempotent migration for existing databases.
-- Fresh databases receive this shape automatically via EnsureCreatedAsync + EF model,
-- so every statement below must be safe to re-run against a database that already has it.
-- No DROP / no destructive statements.

-- ============================================================
-- customer.is_smoker must be able to represent "not answered" distinctly from "Non-Smoker".
-- Relaxing an existing NOT NULL constraint is idempotent: re-running this against a database
-- that's already nullable is a no-op.
-- ============================================================
ALTER TABLE customer ALTER COLUMN is_smoker DROP NOT NULL;

-- ============================================================
-- checklist_template.effective_from must not be invented from the seed timestamp when
-- management has not supplied an actual effective date.
-- ============================================================
ALTER TABLE checklist_template ALTER COLUMN effective_from DROP NOT NULL;

-- ============================================================
-- customer_intake_history: append-only audit trail for the will-intake status lifecycle
-- (submit/reopen) and a change summary for each post-submission edit. No update/delete path
-- is exposed anywhere in the application -- history rows are never overwritten.
-- ============================================================
CREATE TABLE IF NOT EXISTS customer_intake_history
(
    id                bigserial PRIMARY KEY,
    customer_id       integer NOT NULL REFERENCES customer (id),
    previous_status   integer NULL,
    new_status        integer NOT NULL,
    actor_account_id  text NOT NULL REFERENCES account (id),
    occurred_at       timestamp without time zone NOT NULL,
    change_summary    text NULL
);

CREATE INDEX IF NOT EXISTS ix_customer_intake_history_customer_id ON customer_intake_history (customer_id);
