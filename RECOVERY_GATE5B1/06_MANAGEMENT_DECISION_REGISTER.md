# Management Decision Register

These decisions are blocking safe business implementation. The entries preserve workbook contradictions instead of silently selecting a formula or rule.

| ID | Topic | Evidence | Decision required | Gate impact |
|---|---|---|---|---|
| MDR-01 | Medical Aid in total cash | `Calculator!H44` calculates R8,000 when selected; `H63` sums `H41:H43` and `H52:H60`, omitting `H44` | Should Medical Aid be included in `H63`? | Calculator parity blocker |
| MDR-02 | Medical Aid in life-cover need | `Calculator!J17` omits `H44` | Should Medical Aid be included in `J17`? | Calculator parity blocker |
| MDR-03 | Trust calculation approach | `Data!D52`, `Data!I53`/`I55`, and hidden `Sheet1!F1` use three different approaches | Select one authoritative formula, inputs, term handling and output | Calculator parity blocker |
| MDR-04 | Discount rate | `Data!I50` is approximately `-2.114360416884%`; hidden `Sheet1!F2` is `10%` | Confirm authoritative sign, rate, source and effective date | Calculator parity blocker |
| MDR-05 | EOP Classic amount | `Data!D54` is `107724`; `Data!E54` is `107726` | Select authoritative value and explain the other cell | Plan seed blocker |
| MDR-06 | Hidden conveyancing tests | `Data!J77:K78` contain formulas capable of division-by-zero based on test setup | Decide whether these are retained test cells, corrected, or removed from authoritative logic | Formula QA blocker |
| MDR-07 | Estate Duty and CGT | `Calculator!E59:E60` are manual inputs and `H59:H60` merely mirror them | Confirm whether manual entry is intended or formulas/rules are required | Tax scope blocker |
| MDR-08 | Tariff/plan authority | Workbook amounts have no effective dates | Confirm current/authoritative plan and tariff set, owner, effective date and supersession policy | Production-use blocker |
| MDR-09 | Plan values | Hidden `Data` values are not dated and visible tool skips ILB | Confirm whether ILB is intentionally excluded and whether all plan values remain current | Plan presentation blocker |
| MDR-10 | Burial/cremation choices | Database workbook lists both without exclusivity rule | Confirm whether Burial and Cremation are mutually exclusive; confirm Living Will and Memorial independence | Data-model blocker |
| MDR-11 | Executor choices | Elevate and Other yes/no both appear | Confirm mutual exclusion, multiple executor support, and required name/relationship rules | Data-model blocker |
| MDR-12 | Wishes representation | Current app has one `wishes_id`/description; workbook lists four concepts | Choose one multi-select/boolean/structured representation and retention semantics | Data-model blocker |
| MDR-13 | Relation roles | Current app has generic `RelationTypeId` and no seeded values | Confirm role taxonomy and cardinality for spouse, child, next of kin and executor | Data-model/form blocker |
| MDR-14 | In-progress status | Summary lists only N/A, To do, Done, Date, By Who | Decide whether operational `InProgress` is required; do not add it by assumption | Checklist blocker |

## Management-supplied timing and thresholds requiring confirmation

The following are recorded as management requirements, not independently legally verified facts:

- Register deceased estate within 14 days.
- Section 29 creditor waiting period: 30 days.
- L&D lodge/advertising waiting note: 15 days.
- Section 35 inspection period: 21 days.
- Open estate bank account when cash exceeds R1,000.
- Estate value threshold: R250,000.
- Executor fee maximum: 3.5% excluding VAT.
- Income/rent/dividend fee: 6%.

Management/legal owners must confirm applicability, jurisdiction, effective date, calculation base, exceptions, and whether these are product rules or explanatory guidance before implementation.
