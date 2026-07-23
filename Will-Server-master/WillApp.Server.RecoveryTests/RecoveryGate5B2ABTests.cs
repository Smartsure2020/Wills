using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Dtos;

namespace WillApp.Server.RecoveryTests;

// Covers the six items raised in the Gate 5B2AB conformance-audit remediation pass: the audit
// found the static review too lenient on these and asked for either a fix or a verified
// confirmation that the existing behavior was already correct.
public sealed class RecoveryGate5B2ABTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    // ------------------------------------------------------------------
    // Item 1: AllCustomers list must not leak ID number, DOB, income, donor data
    // ------------------------------------------------------------------

    [Fact]
    public void CustomerListItemDtoContainsOnlyTheApprovedMinimalFields()
    {
        var properties = typeof(CustomerListItemDto).GetProperties().Select(p => p.Name).ToHashSet();

        Assert.Equal(
            new HashSet<string> { "Id", "FirstName", "LastName", "Broker", "Country", "IntakeStatus", "DateCreated" },
            properties);
    }

    [Fact]
    public void AllCustomersEndpointUsesTheMinimalListDtoNotTheFullCustomerDto()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "Customers", "Queries", "AllCustomers", "AllCustomerController.cs");
        var query = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Queries", "CustomersPagedQuery.cs");

        Assert.Contains("IDbQuery<CustomerSearchRequest, PaginatedList<CustomerListItemDto>>", controller);
        Assert.Contains("IDbQuery<CustomerSearchRequest, PaginatedList<CustomerListItemDto>>", query);
        Assert.Contains("MapToCustomerListItemDto()", query);
        Assert.DoesNotContain("MapToCustomerDto()", query);
    }

    // ------------------------------------------------------------------
    // Item 2: legacy /customer/add page must not be a second functional creation workflow
    // ------------------------------------------------------------------

    [Fact]
    public void CustomerListPageAddButtonsGoToWillIntakeCreateNotTheLegacyPage()
    {
        var markup = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerListPage.razor");

        Assert.DoesNotContain("GoToCustomerCreate()", markup);
        Assert.Contains("GoToWillIntakeCreate()", markup);
    }

    // ------------------------------------------------------------------
    // Item 3: smoker status must be a genuine tri-state (not answered / non-smoker / smoker)
    // ------------------------------------------------------------------

    [Fact]
    public void IsSmokerIsNullableEverywhereInTheWillIntakeVerticalSlice()
    {
        Assert.True(Nullable.GetUnderlyingType(typeof(Customer).GetProperty("IsSmoker")!.PropertyType) == typeof(bool));

        var request = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeCreateRequest.cs");
        var response = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Dtos", "WillIntakeResponse.cs");

        Assert.Contains("public bool? IsSmoker { get; set; }", request);
        Assert.Contains("public bool? IsSmoker { get; set; }", response);
    }

    [Fact]
    public void SmokerFieldIsARadioGroupNotAForcedTwoOptionSelect()
    {
        // A <select> with only two <option>s cannot represent "not answered" -- it always
        // resolves to one of them on render. A radio pair where neither is checked can.
        var markup = Read("willapp-client-master", "WillApp.Client", "Pages", "WillIntakePage.razor");

        Assert.DoesNotContain("id=\"smoker\" class=\"form-control\"", markup);
        Assert.Contains("Request.IsSmoker == true", markup);
        Assert.Contains("Request.IsSmoker == false", markup);
    }

    // ------------------------------------------------------------------
    // Item 4: checklist_template.effective_from must not be invented from the seed timestamp
    // ------------------------------------------------------------------

    [Fact]
    public void EffectiveFromIsNullableAndSeededAsNullNotTheSeedTimestamp()
    {
        Assert.True(Nullable.GetUnderlyingType(typeof(ChecklistTemplate).GetProperty("EffectiveFrom")!.PropertyType) == typeof(DateTime));

        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");
        Assert.Contains("EffectiveFrom = null,", bootstrap);
        Assert.DoesNotContain("EffectiveFrom = DateTime.UtcNow", bootstrap);
    }

    // ------------------------------------------------------------------
    // Item 5: other-executor name/relationship must clear when nomination is toggled off,
    // enforced server-side (not just by a well-behaved client)
    // ------------------------------------------------------------------

    [Fact]
    public void ServerClearsOtherExecutorDetailsWheneverNominationIsNotExplicitlyYes()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var methodStart = controller.IndexOf("private static void ApplyRequestToCustomer(", StringComparison.Ordinal);
        var methodEnd = controller.IndexOf("\n    }", methodStart, StringComparison.Ordinal);
        var method = controller[methodStart..methodEnd];

        Assert.Contains("if (request.OtherExecutorNominated == true)", method);
        Assert.Contains("customer.OtherExecutorName = null;", method);
        Assert.Contains("customer.OtherExecutorRelationship = null;", method);
    }

    // ------------------------------------------------------------------
    // Item 6: Ready for Review must be a persisted status, not just a validation result
    // ------------------------------------------------------------------

    [Fact]
    public void ValidateForReviewPersistsReadyForReviewOnSuccessRatherThanOnlyValidating()
    {
        // Confirmed already correct on inspection (not a new fix): ValidateForReview writes
        // customer.IntakeStatus and calls SaveChangesAsync when validation passes.
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var methodStart = controller.IndexOf("public async Task<IActionResult> ValidateForReview(", StringComparison.Ordinal);
        var methodEnd = controller.IndexOf("[HttpPost(EndpointProvider.WillIntake.Submit)]", StringComparison.Ordinal);
        var method = controller[methodStart..methodEnd];

        Assert.Contains("customer.IntakeStatus = IntakeStatusReadyForReview;", method);
        Assert.Contains("await _context.SaveChangesAsync(cancellationToken);", method);
    }

    // ------------------------------------------------------------------
    // Item 7: post-submission edits need an audit trail (submitted/reopened/fields changed/
    // actor/timestamp), not just an UpdatedAt bump
    // ------------------------------------------------------------------

    [Fact]
    public void SubmitAndReopenBothWriteAnInsertOnlyHistoryRow()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var submitStart = controller.IndexOf("public async Task<IActionResult> Submit(", StringComparison.Ordinal);
        var submitEnd = controller.IndexOf("[HttpPost(EndpointProvider.WillIntake.Reopen)]", StringComparison.Ordinal);
        var submitMethod = controller[submitStart..submitEnd];

        Assert.Contains("_context.CustomerIntakeHistory.Add(new CustomerIntakeHistory", submitMethod);
        Assert.Contains("ActorAccountId = accountId", submitMethod);

        var reopenStart = controller.IndexOf("public async Task<IActionResult> Reopen(", StringComparison.Ordinal);
        var reopenEnd = controller.IndexOf("[HttpGet(EndpointProvider.WillIntake.History)]", StringComparison.Ordinal);
        var reopenMethod = controller[reopenStart..reopenEnd];

        Assert.Contains("_context.CustomerIntakeHistory.Add(new CustomerIntakeHistory", reopenMethod);
        Assert.Contains("ActorAccountId = accountId", reopenMethod);
    }

    [Fact]
    public void PostSubmissionEditsRecordAChangeSummaryOfWhatWasEdited()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var updateStart = controller.IndexOf("public async Task<IActionResult> UpdateDraft(", StringComparison.Ordinal);
        var updateEnd = controller.IndexOf("[HttpPost(EndpointProvider.WillIntake.ValidateForReview)]", StringComparison.Ordinal);
        var updateMethod = controller[updateStart..updateEnd];

        // Must check history existence, not customer.SubmittedAt -- Reopen() clears SubmittedAt
        // back to null, so that flag can't tell "never submitted" apart from "submitted, then
        // reopened, now being edited again" by the time UpdateDraft runs.
        Assert.Contains("hasEverBeenSubmitted", updateMethod);
        Assert.Contains(".AnyAsync(h => h.CustomerId == customer.Id", updateMethod);
        Assert.DoesNotContain("customer.SubmittedAt.HasValue", updateMethod);
        Assert.Contains("DiffIntakeSnapshot(beforeSnapshot, customer)", updateMethod);
        Assert.Contains("ChangeSummary = changedFields.Count == 0", updateMethod);
    }

    [Fact]
    public void CustomerIntakeHistoryIsInsertOnlyWithNoUpdateOrDeletePath()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.DoesNotContain("_context.CustomerIntakeHistory.Update(", controller);
        Assert.DoesNotContain("_context.CustomerIntakeHistory.Remove(", controller);
    }

    [Fact]
    public void HistoryEndpointIsAuthorizedPerRecordLikeEveryOtherIntakeEndpoint()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var historyStart = controller.IndexOf("public async Task<IActionResult> History(", StringComparison.Ordinal);
        var historyEnd = controller.IndexOf("private async Task<(bool IsValid", StringComparison.Ordinal);
        var historyMethod = controller[historyStart..historyEnd];

        Assert.Contains("CanAccessCustomerAsync", historyMethod);
        Assert.Contains("return Forbid();", historyMethod);
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
