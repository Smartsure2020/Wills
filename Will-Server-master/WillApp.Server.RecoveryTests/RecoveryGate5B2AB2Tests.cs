using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Recovery;

namespace WillApp.Server.RecoveryTests;

// Covers Gate 5B2AB.2: the checklist-template version-2 wording correction (without mutating the
// already-instantiated version 1) and the six-event customer-intake-history lifecycle
// (DraftCreated, ReadyForReview, Submitted, Reopened, UpdatedAfterReopen, Resubmitted).
public sealed class RecoveryGate5B2AB2Tests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    // ------------------------------------------------------------------
    // Task 4 / item 2: version 2 contains exactly 28 ordered steps
    // ------------------------------------------------------------------

    [Fact]
    public void TemplateCatalogV2HasExactlyTwentyEightOrderedSteps()
    {
        Assert.Equal(28, ExecutorChecklistTemplateV2Catalog.Steps.Count);

        var expectedSequence = Enumerable.Range(1, 28).ToList();
        Assert.Equal(expectedSequence, ExecutorChecklistTemplateV2Catalog.Steps.Select(s => s.SequenceNumber).ToList());
    }

    [Fact]
    public void TemplateCatalogV2CodeVersionAndTitleAreCorrect()
    {
        Assert.Equal("EXECUTOR_28", ExecutorChecklistTemplateV2Catalog.TemplateCode);
        Assert.Equal(ExecutorChecklistTemplateV1Catalog.TemplateCode, ExecutorChecklistTemplateV2Catalog.TemplateCode);
        Assert.Equal(2, ExecutorChecklistTemplateV2Catalog.TemplateVersion);
        Assert.Equal("Executor Administration Checklist (v2)", ExecutorChecklistTemplateV2Catalog.TemplateTitle);
    }

    // ------------------------------------------------------------------
    // Task 4 / item 3: version 2 contains all exact corrected notes locked by the Gate 5B2AB audit
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(5, "In the deceased's name")]
    [InlineData(16, "Section 29 advert in the local newspaper and Government Gazette; potential creditors register claims; management-supplied waiting period of 30 days")]
    [InlineData(17, "Criminal-record or related check, as described in the management workbook")]
    [InlineData(18, "Firearm-register or related check, as described in the management workbook")]
    [InlineData(21, "Complete list of all assets, liabilities and beneficiaries")]
    [InlineData(22, "Master gives permission for the account to be advertised; management-supplied waiting period of 15 days")]
    [InlineData(23, "Section 35 advert in the local newspaper and Government Gazette; lie open for inspection at the Magistrate's Court for management-supplied period of 21 days")]
    [InlineData(28, "Master issues a filing slip and discharge certificate")]
    public void TemplateCatalogV2NotesMatchApprovedPromptWording(int sequence, string expectedNote)
    {
        var step = ExecutorChecklistTemplateV2Catalog.Steps.Single(s => s.SequenceNumber == sequence);
        Assert.Equal(expectedNote, step.Note);
    }

    [Fact]
    public void TemplateCatalogV2StepsAreIdenticalInContentToV1()
    {
        // Version 2 exists to get the already-correct wording into new checklist instances -- the
        // approved 28 steps themselves have not changed since Gate 5B2B/5B2AB, only which version
        // newly-created Estate Matters select.
        var v1 = ExecutorChecklistTemplateV1Catalog.Steps;
        var v2 = ExecutorChecklistTemplateV2Catalog.Steps;

        Assert.Equal(v1.Count, v2.Count);
        for (var i = 0; i < v1.Count; i++)
        {
            Assert.Equal(v1[i].SequenceNumber, v2[i].SequenceNumber);
            Assert.Equal(v1[i].ActionVerb, v2[i].ActionVerb);
            Assert.Equal(v1[i].Title, v2[i].Title);
            Assert.Equal(v1[i].Note, v2[i].Note);
        }
    }

    // ------------------------------------------------------------------
    // Task 4 / items 1 and 5: version 1 remains referenced by existing matters, unmodified
    // ------------------------------------------------------------------

    [Fact]
    public void TemplateCatalogV1StepsRemainUnchangedAfterV2WasIntroduced()
    {
        // Guards against a future edit accidentally "fixing" version 1's source catalog in place --
        // that would silently change already-instantiated checklist instances' displayed wording
        // (SequenceNumber/Note are read from the template item row at request time, not copied).
        Assert.Equal(28, ExecutorChecklistTemplateV1Catalog.Steps.Count);
        Assert.Equal(1, ExecutorChecklistTemplateV1Catalog.TemplateVersion);
        Assert.Equal("Executor Administration Checklist (v1)", ExecutorChecklistTemplateV1Catalog.TemplateTitle);

        var item5 = ExecutorChecklistTemplateV1Catalog.Steps.Single(s => s.SequenceNumber == 5);
        Assert.Equal("In the deceased's name", item5.Note);
    }

    [Fact]
    public void SeedV2NeverRemovesOrUpdatesVersion1TemplateOrItemRows()
    {
        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");

        var methodStart = bootstrap.IndexOf("private static async Task SeedChecklistTemplateV2Async(", StringComparison.Ordinal);
        var methodEnd = bootstrap.IndexOf("\n    private static async Task SeedTechnicalRowsAsync(", StringComparison.Ordinal);
        Assert.True(methodStart >= 0 && methodEnd > methodStart, "SeedChecklistTemplateV2Async method boundaries could not be located.");
        var method = bootstrap[methodStart..methodEnd];

        // The only write this method makes to an existing (version 1) row is the RetiredAt
        // metadata column -- it must never touch version 1's Title/Code/Version or any
        // ChecklistTemplateItem row, and must never delete anything.
        Assert.Contains("v1Template.RetiredAt = DateTime.UtcNow;", method);
        Assert.DoesNotContain("v1Template.Title", method);
        Assert.DoesNotContain("v1Template.Code", method);
        Assert.DoesNotContain("v1Template.Version", method);
        Assert.DoesNotContain("ChecklistTemplateItem.Update", method);
        Assert.DoesNotContain("ChecklistTemplateItem.Remove", method);
        Assert.DoesNotContain("ChecklistTemplate.Update", method);
        Assert.DoesNotContain("ChecklistTemplate.Remove", method);
        Assert.DoesNotContain("ChecklistInstance", method);
    }

    // ------------------------------------------------------------------
    // Task 4 / item 4: newly created Estate Matters select version 2
    // ------------------------------------------------------------------

    [Fact]
    public void EstateMatterCreationSelectsHighestNonRetiredVersionWhichBecomesV2AfterSeeding()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.Contains("t.RetiredAt == null", controller);
        Assert.Contains(".OrderByDescending(t => t.Version)", controller);

        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");
        Assert.Contains("ExecutorChecklistTemplateV2Catalog.TemplateVersion", bootstrap);
        Assert.Contains("v1Template.RetiredAt = DateTime.UtcNow;", bootstrap);
    }

    // ------------------------------------------------------------------
    // Task 4 / item 6: restart does not duplicate version 2
    // ------------------------------------------------------------------

    [Fact]
    public void BootstrapSeedsTemplateV2GuardedOnCodeAndVersionSoRestartsNeverDuplicate()
    {
        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");

        Assert.Contains("t.Code == ExecutorChecklistTemplateV2Catalog.TemplateCode", bootstrap);
        Assert.Contains("t.Version == ExecutorChecklistTemplateV2Catalog.TemplateVersion", bootstrap);
        Assert.Contains("if (existingV2 is not null)", bootstrap);

        var v1SeedIndex = bootstrap.IndexOf("SeedChecklistTemplateV1Async(context);", StringComparison.Ordinal);
        var v2SeedIndex = bootstrap.IndexOf("SeedChecklistTemplateV2Async(context);", StringComparison.Ordinal);
        Assert.True(v1SeedIndex >= 0 && v2SeedIndex > v1SeedIndex, "SeedChecklistTemplateV2Async must be called after SeedChecklistTemplateV1Async.");

        // The v1-retire step lives inside the same early-return guard as the v2 insert, so it can
        // only ever run once -- on the first creation of v2, never on a subsequent restart.
        var methodStart = bootstrap.IndexOf("private static async Task SeedChecklistTemplateV2Async(", StringComparison.Ordinal);
        var methodEnd = bootstrap.IndexOf("\n    private static async Task SeedTechnicalRowsAsync(", StringComparison.Ordinal);
        var method = bootstrap[methodStart..methodEnd];
        var guardReturnIndex = method.IndexOf("if (existingV2 is not null)", StringComparison.Ordinal);
        var retireIndex = method.IndexOf("v1Template.RetiredAt = DateTime.UtcNow;", StringComparison.Ordinal);
        Assert.True(guardReturnIndex >= 0 && retireIndex > guardReturnIndex);
    }

    // ------------------------------------------------------------------
    // Task 4 / item 7: mutation of either used template version is rejected
    // ------------------------------------------------------------------

    [Fact]
    public void NoTemplateEditEndpointExistsForEitherTemplateVersion()
    {
        // Same guarantee as Gate 5B2B (RecoveryGate5B2BTests.NoTemplateEditEndpointExistsSo...),
        // re-asserted here because it now must hold for two live template versions instead of one.
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.DoesNotContain("_context.ChecklistTemplateItem.Update", controller);
        Assert.DoesNotContain("_context.ChecklistTemplate.Update", controller);
        Assert.DoesNotContain("_context.ChecklistTemplateItem.Remove", controller);
        Assert.DoesNotContain("_context.ChecklistTemplate.Remove", controller);

        var willIntakeController = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");
        Assert.DoesNotContain("_context.ChecklistTemplateItem", willIntakeController);
        Assert.DoesNotContain("_context.ChecklistTemplate.", willIntakeController);
    }

    [Fact]
    public void ChecklistTemplateGuardRejectsMutationOfAnyInstantiatedTemplateRegardlessOfVersion()
    {
        var guardPath = Path.Combine(RepositoryRoot, "Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "ChecklistTemplateGuard.cs");
        var guard = File.ReadAllText(guardPath);

        Assert.Contains("context.ChecklistInstance", guard);
        Assert.Contains(".AnyAsync(i => i.TemplateId == templateId, cancellationToken)", guard);
        Assert.Contains("throw new InvalidOperationException", guard);
    }

    // ------------------------------------------------------------------
    // Task 5: full customer-intake-history lifecycle
    // DraftCreated / ReadyForReview / Submitted / Reopened / UpdatedAfterReopen / Resubmitted
    // ------------------------------------------------------------------

    [Fact]
    public void CreateDraftWritesADraftCreatedHistoryRow()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var start = controller.IndexOf("public async Task<IActionResult> CreateDraft(", StringComparison.Ordinal);
        var end = controller.IndexOf("[HttpGet(EndpointProvider.WillIntake.Get)]", StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start);
        var method = controller[start..end];

        Assert.Contains("_context.CustomerIntakeHistory.Add(new CustomerIntakeHistory", method);
        Assert.Contains("PreviousStatus = null,", method);
        Assert.Contains("NewStatus = IntakeStatusDraft,", method);
        Assert.Contains("ActorAccountId = accountId,", method);
        Assert.Contains("\"Draft created.\"", method);
    }

    [Fact]
    public void ValidateForReviewWritesAReadyForReviewHistoryRow()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var start = controller.IndexOf("public async Task<IActionResult> ValidateForReview(", StringComparison.Ordinal);
        var end = controller.IndexOf("[HttpPost(EndpointProvider.WillIntake.Submit)]", StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start);
        var method = controller[start..end];

        Assert.Contains("_context.CustomerIntakeHistory.Add(new CustomerIntakeHistory", method);
        Assert.Contains("NewStatus = IntakeStatusReadyForReview,", method);
        Assert.Contains("ActorAccountId = accountId,", method);
        Assert.Contains("\"Moved to Ready for Review.\"", method);

        // The write only happens on the success path (validation passed and it was actually a
        // Draft -> ReadyForReview transition), never unconditionally on every validation call.
        var guardIndex = method.IndexOf("if (errors.Count == 0 && customer.IntakeStatus == IntakeStatusDraft)", StringComparison.Ordinal);
        var historyIndex = method.IndexOf("_context.CustomerIntakeHistory.Add(new CustomerIntakeHistory", StringComparison.Ordinal);
        Assert.True(guardIndex >= 0 && historyIndex > guardIndex);
    }

    [Fact]
    public void SubmitDistinguishesFirstSubmissionFromResubmissionInTheChangeSummary()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var start = controller.IndexOf("public async Task<IActionResult> Submit(", StringComparison.Ordinal);
        var end = controller.IndexOf("[HttpPost(EndpointProvider.WillIntake.Reopen)]", StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start);
        var method = controller[start..end];

        Assert.Contains("hasBeenSubmittedBefore", method);
        Assert.Contains(".AnyAsync(h => h.CustomerId == customer.Id && h.NewStatus == IntakeStatusSubmitted, cancellationToken)", method);
        Assert.Contains("ChangeSummary = hasBeenSubmittedBefore ? \"Resubmitted.\" : \"Submitted.\"", method);

        // Both the first submission and every resubmission still insert a brand-new row -- the
        // distinguishing label must never come at the cost of overwriting the original event.
        Assert.DoesNotContain("_context.CustomerIntakeHistory.Update(", method);
    }

    [Fact]
    public void PreSubmissionDraftEditsDoNotWriteAFieldsChangedHistoryRow()
    {
        // Regression test: once CreateDraft started writing a DraftCreated history row, the old
        // "hasEverBeenSubmitted = AnyAsync(h => h.CustomerId == customer.Id)" guard in UpdateDraft
        // would incorrectly read as true immediately after draft creation (since a history row
        // now always exists) and log every ordinary pre-submission edit as a spurious
        // "post-submission edit" -- must filter specifically on a prior Submitted event.
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var start = controller.IndexOf("public async Task<IActionResult> UpdateDraft(", StringComparison.Ordinal);
        var end = controller.IndexOf("[HttpPost(EndpointProvider.WillIntake.ValidateForReview)]", StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start);
        var method = controller[start..end];

        Assert.Contains(".AnyAsync(h => h.CustomerId == customer.Id && h.NewStatus == IntakeStatusSubmitted, cancellationToken)", method);
    }

    [Fact]
    public void EveryLifecycleWriteResolvesTheActorFromTheAuthenticatedUserNeverFromTheRequestBody()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.Contains("ActorAccountId = accountId,", controller);
        Assert.DoesNotContain("ActorAccountId = request.", controller);

        var requestDto = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeCreateRequest.cs");
        Assert.DoesNotContain("ActorAccountId", requestDto);
        Assert.DoesNotContain("ActorDisplayName", requestDto);
    }

    [Fact]
    public void AllSixLifecycleEventsWriteAnAppendOnlyHistoryRowSomewhereInTheController()
    {
        // A single structural sweep confirming all six event labels required by Gate 5B2AB.2
        // Task 5 exist in the controller, each attached to a CustomerIntakeHistory insert. The
        // per-event Assert.Contains tests above pin each one to its specific method; this test
        // guards against a future refactor silently dropping one while leaving the others intact.
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.Contains("\"Draft created.\"", controller);
        Assert.Contains("\"Moved to Ready for Review.\"", controller);
        Assert.Contains("\"Submitted.\"", controller);
        Assert.Contains("\"Resubmitted.\"", controller);
        Assert.Contains("\"Reopened for editing.\"", controller);
        Assert.Contains("ChangeSummary = changedFields.Count == 0", controller); // UpdatedAfterReopen

        var historyInsertCount = CountOccurrences(controller, "_context.CustomerIntakeHistory.Add(new CustomerIntakeHistory");
        Assert.Equal(5, historyInsertCount); // CreateDraft, ValidateForReview, Submit, Reopen, UpdateDraft
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        var count = 0;
        var index = 0;
        while ((index = haystack.IndexOf(needle, index, StringComparison.Ordinal)) != -1)
        {
            count++;
            index += needle.Length;
        }

        return count;
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
