# Browser Verification

## Error Handling Improvements

1. **Visible error banner**: A `submit-error-banner` div with `role="alert"` appears above the form actions when submission fails. Persists until next submission attempt.

2. **Status-specific messages**:
   - HTTP 400 → "One or more values could not be validated. Please check your selections and try again." (Warning toast)
   - HTTP 500 or exception → "Unable to create customer at this time. Please try again or contact support if the problem continues." (Error toast)
   - HTTP 200 → "Customer created successfully" (Success toast), then navigates to customer profile

3. **Value retention**: Form values remain intact after failure. Only clears on successful creation (by navigating away).

4. **Double-click prevention**: `IsSubmitting` flag disables the submit button and shows "Saving..." text. Loading panel also shown.

5. **No exception exposure**: Client code never reads or displays raw exception text, stack traces, or database error details.

## Human Verification Checklist

- [ ] Login succeeds
- [ ] Synthetic customer can be submitted
- [ ] No HTTP 500 occurs
- [ ] Success toast displays
- [ ] Created customer appears in customer list
- [ ] Family member persists
- [ ] Opening the customer shows the saved values
- [ ] No blocking console error occurs
- [ ] Network requests remain localhost-only
