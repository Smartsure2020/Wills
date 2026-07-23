# Gate 5B2C Cowork → Claude Code Handoff

## What this folder is

A static-analysis bundle prepared in Cowork against the authoritative workbook
`Estate Fees Calculator - Presenting Tool.xlsx`. It is **not** the Gate 5B2C deliverable
itself — it is the source-of-truth reference material the Claude Code (PowerShell) session
should treat as authoritative when doing the actual gate work (branch cut, engine implementation,
migrations, tests, Docker validation, browser acceptance, commit).

The split, and why:
- **Cowork** has read/write file access + Python/openpyxl but **no** `dotnet`, `docker`, `psql`,
  Excel COM, or browser. It cannot verify anything it writes actually runs. Two prior gates
  showed that runbooks written blind here contain factual errors (`WILLAPP_APP_DB_CONNECTION`,
  invented `--run-bootstrap-only` flag, wrong endpoint paths, `netstat` in an image that has no
  `netstat`).
- **Claude Code in PowerShell on your host** has all of that tooling. It can cut the branch,
  build, migrate a disposable Postgres, drive Excel COM for real parity, spin the Docker stack,
  and commit — no fabrication needed.

## Workbook facts (locked)

- Path used for extraction: uploaded copy at `/uploads/Estate Fees Calculator - Presenting Tool.xlsx`
  (identical bytes to the authoritative external copy — Cowork read-only, never modified).
- SHA-256: `daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df`
- Sheets: `Calculator` (visible), `Data` (hidden), `Sheet1` (hidden).
- Named ranges: `ChoiceName = Data!$B$1`, `PlanType = Data!$C$5:$C$12`,
  `Conveyance = Data!$F$82:$I$86`.
- Total formulas: **134** — matches the expected count in the gate prompt exactly.

## What's in this folder

| File | Contents | Purpose |
| --- | --- | --- |
| `00_HANDOFF_README.md` | this file | orientation for the PS session |
| `01_WORKBOOK_FINGERPRINT.md` | SHA, structure, validations, visibility | fingerprint / drift check |
| `02_FORMULA_MANIFEST_134.md` | all 134 formulas with class, cached value, deps | the raw truth |
| `03_VISIBLE_CALCULATION_PATH.md` | dependency graph rooted at visible outputs + the seven critical parity decisions | resolves the "which formula wins" questions |
| `04_INPUT_OUTPUT_CONTRACT.md` | every visible input cell (type/validation/default) + every visible output cell (formula/deps) | server DTO + client field driver |
| `05_QUIRKS_AND_HAZARDS.md` | hidden alternatives, DIV/0 helper rows, Unlimited overflow, negative discount rate, E14/E16 duplication, contiguous-SUM-with-gaps semantics | prevents surprises during implementation |
| `06_SUGGESTED_IMPLEMENTATION_MAP.md` | recommended C# module layout with decimal/double boundaries and formula-to-method mapping | reduces PS-session ambiguity |

## How the PS session should use this

1. Read `00` and `03` first — they answer the seven parity questions the gate prompt asks
   explicitly.
2. Cut the actual Gate 5B2C branch from `18e7511`. Use `05_INPUT_OUTPUT_CONTRACT.md` as the
   input DTO and `04` for the output DTO.
3. Implement the calculator following `06`'s module map. Every formula method must reference the
   workbook cell (comment) and the manifest row in `02`.
4. Test parity against Excel via COM. Use the classification in `02` to skip helper/test/orphan
   cells and hidden alternatives — only test visible outputs and their required hidden deps.
5. Fill in the real `RECOVERY_GATE5B2C/` gate documentation as its own bundle. This handoff
   folder can stay committed alongside as the "source materials" for that gate, or be moved
   under `RECOVERY_GATE5B2C/_handoff/`, whichever fits the closure convention.

## Classification counts (from `02`)

| Class | Count | Meaning |
| --- | --- | --- |
| `VISIBLE_OUTPUT` | 56 | Cells inside the visible print area `Calculator!B2:M63`. These are the parity-target set. |
| `HIDDEN_DEP_OF_VISIBLE` | 9 | Non-visible cells that any visible output actually depends on (Data!D6, D16, D17, D23, D28–D30, D32, D33, D36–D40, D42, D44–D50, D53, D54, D55, I50, I51, I52, I53, F51, E51, plus the Conveyance table F82:I86). The application must reproduce these; they are the workbook's real production path. |
| `HIDDEN_ALTERNATIVE` | 62 | Hidden formulas that no visible output depends on. Inventoried but **not** implemented. Includes Data!D52 (alternative trust formula), all of Sheet1 (alternative iterative trust table using +10% rate), and adjacent-cell alternatives that are informational only. |
| `HELPER_TEST_ORPHAN` | 4 | Data!F77–I77 conveyancing lookup demonstrations — helper/test scaffolding for a manual `E77` input, unused by any visible output. |
| `HELPER_ERROR_TEST` | 3 | Data!J77, K77, K78 — same helper block, produces `#DIV/0!` on the workbook because the demo input divides by zero. Do not surface these. |
| **Total** | **134** | ✓ matches expected count. |

## Boundary reminders (from gate prompt, restated here for the PS session)

- Estate-fee calculator is the **only** new business capability in this gate. Do not extend
  will intake or estate matter.
- Server-side authoritative. Client is presentation only.
- `decimal` for persisted money. `double` only inside the isolated PV compatibility function.
- The workbook is authority: do **not** "improve" formulas. Preserve quirks with documentation
  rather than silent fixes.
- Do not implement statutory deadlines. Do not calculate Estate Duty or CGT — they are manual
  inputs.
- Do not display ILB (Data column 3 in the plan VLOOKUP target). The visible workbook does not
  read that column — `Calculator!J4/K4/L4` use column indexes `C6`/`C7`/`C8` = 2/4/5 (MIB, EOP,
  GAP), never 3 (ILB).
- Do not commit the workbook or a copy of it. Excel-COM parity harness must copy to a temp path.
- Container egress hardening remains a separate pre-staging gate — do not claim it in this gate.

## What Cowork did **not** do

- Did not cut the Gate 5B2C branch (the sandbox's stale `.git/index.lock` blocks writes; also
  the branch cut belongs on the host).
- Did not write the calculation engine, migrations, tests, UI, or the 24-file
  `RECOVERY_GATE5B2C/` documentation set — the PS session is the right tool for those.
- Did not modify the workbook (opened via a temp-directory copy in Python; source is read-only
  in the sandbox mount).
- Did not run Excel oracle parity. Cached values in the manifest are Excel's last saved
  recalculation on the workbook file — all inputs default to blank/zero so most cached results
  are zero. The PS session should drive Excel COM with real synthetic scenarios.
