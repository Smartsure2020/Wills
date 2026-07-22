# Gate 5B2A — Human Browser Acceptance Test Scenario

## Prerequisites

1. Run `docker compose -f docker-compose.recovery.yml up --build -d`
2. Wait for all 6 containers to report healthy
3. Open the frontend at `http://localhost:5173` (or configured port)
4. Log in via Keycloak with the recovery demo user

---

## Synthetic End-to-End Scenario

Use **only synthetic/demo data** — no real personal information.

### Step 1 — Navigate to Will Intake List

- Click **Will Intake** in the left navigation menu
- **Verify:** the list page loads at `/intake/list`
- **Verify:** the page title reads "Will Intakes"
- **Verify:** the "New Will Intake" button is visible

### Step 2 — Create a New Will Intake

- Click **New Will Intake**
- **Verify:** the form loads at `/intake/create`
- **Verify:** the section progress bar shows 8 sections, with "Personal Details" active

### Step 3 — Fill Personal Details (Section 1)

- Title: `Mr`
- Initial: `J`
- First name: `Jordan`
- Surname: `Testington`
- Maiden name: _(leave blank)_
- ID number: `8001015800081`
- Date of birth: `1980-01-01`
- Contact number: `0820000000`
- Email: `jordan@example.test`
- Country: select the recovery demo country
- Language: `English`
- Click **Next**

### Step 4 — Fill Other Details (Section 2)

- Marital status: select any option
- Smoker: `Non-smoker`
- Highest education: `Tertiary`
- Occupation: `Engineer`
- Monthly income: `50000`
- Click **Next**

### Step 5 — Fill Next of Kin (Section 3)

- Full name: `Alex Testington`
- Cell number: `0821111111`
- Email address: `alex@example.test`
- Relationship: `Sibling`
- Click **Next**

### Step 6 — Fill Family (Section 4)

- Click **Add Spouse**
- Spouse Title: `Mrs`, Initial: `A`, First name: `Alex`, Surname: `Testington`
- ID number: `8202025800080`, Date of birth: `1982-02-02`
- Contact number: `0823333333`, Email: `alex.spouse@example.test`
- Click **Add Child**
- Child Title: `Miss`, Initial: `C`, First name: `Casey`, Surname: `Testington`
- Date of birth: `2010-05-05`
- **Verify:** child card renders with a Remove button
- Click **Next**

### Step 7 — Fill Wishes (Section 5)

- Select **Burial** (radio)
- **Verify:** "Cremation" is deselected
- Check **Living Will**
- Leave Memorial unchecked
- Click **Next**

### Step 8 — Fill Organ Donation (Section 6)

- Registered donor: **Yes**
- Willing to donate: **No**
- Click **Next**

### Step 9 — Fill Executor Nomination (Section 7)

- Nominate Elevate as executor: **Yes**
- Nominate another executor: **Yes**
- **Verify:** executor name and relationship fields appear
- Executor name: `Morgan Trustee`
- Relationship: `Family Friend`
- Click **Next**

### Step 10 — Review & Submit (Section 8)

- **Verify:** all 8 review groups display the entered data
- **Verify:** ID number is masked (e.g., `*********0081`)
- **Verify:** validation result shows "All validations passed"
- **Verify:** the Submit button is enabled

### Step 11 — Save Draft First

- Navigate back to Section 1 using the progress bar
- Click **Save Draft**
- **Verify:** toast shows "Draft saved"
- Navigate back to the list page
- **Verify:** the new intake appears with status badge "Draft"

### Step 12 — Reopen and Continue

- Click **Open** on the draft row
- **Verify:** the form loads with all previously saved data
- Navigate to Section 8 (Review & Submit)

### Step 13 — Submit

- Click **Submit Will Intake**
- **Verify:** confirmation dialog appears: "Submit this will intake?"
- Click OK
- **Verify:** toast shows "Will intake submitted successfully"
- **Verify:** you are redirected to the detail page at `/intake/detail/{id}`

### Step 14 — Verify Detail Page

- **Verify:** status badge shows "Submitted"
- **Verify:** submitted timestamp is displayed
- **Verify:** all sections display correctly (personal, next of kin, spouse, child, wishes, organ donation, executor)
- **Verify:** the "Reopen as Draft" button is visible

### Step 15 — Reopen Submitted Intake

- Click **Reopen as Draft**
- **Verify:** you are redirected to the edit form at `/intake/{id}`
- **Verify:** status is now Draft (check list page)

### Step 16 — Verify List Page Status

- Navigate to **Will Intake** list
- **Verify:** the intake now shows "Draft" status badge

### Step 17 — Verify Authorization

- **Verify:** accessing `/intake/999999` returns an error or redirect (non-existent record)
- **Verify:** the API does not expose raw exception details in any error response

### Step 18 — Verify Navigation

- **Verify:** all nav links work: list → create → edit → detail → list
- **Verify:** "Back to intakes" button on form and detail pages navigates to the list
- **Verify:** clicking a submitted intake from the list goes to detail (not edit)
- **Verify:** clicking a draft intake from the list goes to edit (not detail)

---

## Pass Criteria

All 18 steps must pass. No real personal data may be used. No raw database errors or exception stack traces should be visible in the browser.
