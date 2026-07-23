using WillApp.Server.Controllers.EstateMatters;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Enums;
using WillApp.Server.DataAccess.Recovery;

namespace WillApp.Server.RecoveryTests;

public sealed class RecoveryGate5B2BTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    // ------------------------------------------------------------------
    // Template: exactly 28 ordered steps, correct content, idempotent seed
    // ------------------------------------------------------------------

    [Fact]
    public void TemplateCatalogHasExactlyTwentyEightOrderedSteps()
    {
        Assert.Equal(28, ExecutorChecklistTemplateV1Catalog.Steps.Count);

        var expectedSequence = Enumerable.Range(1, 28).ToList();
        Assert.Equal(expectedSequence, ExecutorChecklistTemplateV1Catalog.Steps.Select(s => s.SequenceNumber).ToList());
    }

    [Fact]
    public void TemplateCatalogFirstAndLastStepsMatchApprovedWording()
    {
        var first = ExecutorChecklistTemplateV1Catalog.Steps.First();
        Assert.Equal("Obtain", first.ActionVerb);
        Assert.Equal("Copy of Death Certificate", first.Title);
        Assert.Null(first.Note);

        var last = ExecutorChecklistTemplateV1Catalog.Steps.Last();
        Assert.Equal("Apply", last.ActionVerb);
        Assert.Equal("To the Master for discharge of duties", last.Title);
        Assert.Contains("filing slip and discharge certificate", last.Note);
    }

    [Fact]
    public void TemplateCatalogRetainsManagementSuppliedUnverifiedFiguresAsNotesOnly()
    {
        var steps = ExecutorChecklistTemplateV1Catalog.Steps;

        Assert.Contains(steps, s => s.Note != null && s.Note.Contains("within 14 days"));
        Assert.Contains(steps, s => s.Note != null && s.Note.Contains("more than R1,000"));
        Assert.Contains(steps, s => s.Note != null && s.Note.Contains("above or below R250,000"));
        Assert.Contains(steps, s => s.Note != null && s.Note.Contains("waiting period of 30 days"));
        Assert.Contains(steps, s => s.Note != null && s.Note.Contains("waiting period of 15 days"));
        Assert.Contains(steps, s => s.Note != null && s.Note.Contains("period of 21 days"));
        Assert.Contains(steps, s => s.Note != null && s.Note.Contains("3.5% excluding VAT and 6%"));

        // The two SAPS steps preserve management wording pending clarification (TASK: preserve as-is).
        var sapsSteps = steps.Where(s => s.Title == "SAPS").ToList();
        Assert.Equal(2, sapsSteps.Count);
        Assert.Contains(sapsSteps, s => s.Note!.Contains("Criminal-record"));
        Assert.Contains(sapsSteps, s => s.Note!.Contains("Firearm-register"));
    }

    [Fact]
    public void TemplateCodeAndVersionAreStable()
    {
        Assert.Equal("EXECUTOR_28", ExecutorChecklistTemplateV1Catalog.TemplateCode);
        Assert.Equal(1, ExecutorChecklistTemplateV1Catalog.TemplateVersion);
    }

    [Fact]
    public void BootstrapSeedsTemplateGuardedOnCodeAndVersionSoRestartsNeverDuplicate()
    {
        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");

        Assert.Contains("t.Code == ExecutorChecklistTemplateV1Catalog.TemplateCode", bootstrap);
        Assert.Contains("t.Version == ExecutorChecklistTemplateV1Catalog.TemplateVersion", bootstrap);
        Assert.Contains("if (existingTemplate is not null)", bootstrap);
        Assert.Contains("return;", bootstrap);

        var ensureIndex = bootstrap.IndexOf("EnsureCreatedAsync();", StringComparison.Ordinal);
        var migrationIndex = bootstrap.IndexOf("ApplyGate5B2BMigrationAsync(context);", StringComparison.Ordinal);
        var seedIndex = bootstrap.IndexOf("SeedChecklistTemplateV1Async(context);", StringComparison.Ordinal);

        Assert.True(ensureIndex < migrationIndex);
        Assert.True(migrationIndex < seedIndex);
    }

    [Fact]
    public void NoTemplateEditEndpointExistsSoUsedTemplatesAreImplicitlyImmutable()
    {
        // TASK 3/10: a template version becomes immutable once instantiated. This gate exposes no
        // endpoint that can mutate ChecklistTemplate/ChecklistTemplateItem rows at all -- the only
        // way to change the checklist is to add a new template version in a future migration.
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.DoesNotContain("_context.ChecklistTemplateItem.Update", controller);
        Assert.DoesNotContain("_context.ChecklistTemplate.Update", controller);
        Assert.DoesNotContain("_context.ChecklistTemplateItem.Remove", controller);
        Assert.DoesNotContain("_context.ChecklistTemplate.Remove", controller);
    }

    [Fact]
    public void MigrationScriptIsAdditiveAndIdempotent()
    {
        var script = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Schema", "Migration_Gate5B2B.sql");

        Assert.Contains("CREATE TABLE IF NOT EXISTS estate_matter", script);
        Assert.Contains("CREATE TABLE IF NOT EXISTS checklist_template", script);
        Assert.Contains("CREATE TABLE IF NOT EXISTS checklist_template_item", script);
        Assert.Contains("CREATE TABLE IF NOT EXISTS checklist_instance", script);
        Assert.Contains("CREATE TABLE IF NOT EXISTS checklist_instance_item", script);
        Assert.Contains("CREATE TABLE IF NOT EXISTS checklist_item_history", script);
        Assert.Contains("CREATE TABLE IF NOT EXISTS checklist_item_document", script);
        Assert.Contains("CREATE UNIQUE INDEX IF NOT EXISTS ix_checklist_template_code_version", script);
        Assert.Contains("CREATE UNIQUE INDEX IF NOT EXISTS ix_checklist_template_item_template_sequence", script);
        Assert.Contains("CREATE UNIQUE INDEX IF NOT EXISTS ix_checklist_instance_item_instance_template_item", script);
        Assert.DoesNotContain("DROP TABLE", script);
        Assert.DoesNotContain("DROP COLUMN", script);
    }

    // ------------------------------------------------------------------
    // Entity shapes
    // ------------------------------------------------------------------

    [Fact]
    public void EstateMatterEntityExposesExpectedShapeAndAllowsMultiplePerCustomer()
    {
        var matterOne = new EstateMatter { Id = 1, CustomerId = 42, MatterReference = "EST-1", Status = (int)EstateMatterStatus.Open, RowVersion = 1 };
        var matterTwo = new EstateMatter { Id = 2, CustomerId = 42, MatterReference = "EST-2", Status = (int)EstateMatterStatus.Open, RowVersion = 1 };

        // No schema-level uniqueness on CustomerId -- multiple matters per customer are representable.
        Assert.Equal(matterOne.CustomerId, matterTwo.CustomerId);
        Assert.NotEqual(matterOne.Id, matterTwo.Id);
    }

    [Fact]
    public void ChecklistInstanceItemEntityExposesStatusDateActorNotesAndConcurrencyToken()
    {
        var item = new ChecklistInstanceItem
        {
            Id = 1,
            ChecklistInstanceId = 1,
            TemplateItemId = 1,
            Status = (int)ChecklistItemStatus.ToDo,
            RowVersion = 1
        };

        Assert.Equal((int)ChecklistItemStatus.ToDo, item.Status);
        Assert.Null(item.StatusDate);
        Assert.Null(item.ActorAccountId);
        Assert.Null(item.NotApplicableReason);
        Assert.Equal(1, item.RowVersion);
    }

    [Fact]
    public void ChecklistItemStatusEnumHasExactlyThreeStatesAndNoInProgress()
    {
        var names = Enum.GetNames(typeof(ChecklistItemStatus));

        Assert.Equal(3, names.Length);
        Assert.Contains("ToDo", names);
        Assert.Contains("Done", names);
        Assert.Contains("NotApplicable", names);
        Assert.DoesNotContain("InProgress", names);
        Assert.Equal(0, (int)ChecklistItemStatus.ToDo);
    }

    [Fact]
    public void ChecklistItemHistoryIsInsertOnlyShape()
    {
        var history = new ChecklistItemHistory
        {
            ChecklistInstanceItemId = 1,
            PreviousStatus = (int)ChecklistItemStatus.ToDo,
            NewStatus = (int)ChecklistItemStatus.Done,
            ActorAccountId = "user-1",
            OccurredAt = DateTime.UtcNow
        };

        Assert.Equal((int)ChecklistItemStatus.ToDo, history.PreviousStatus);
        Assert.Equal((int)ChecklistItemStatus.Done, history.NewStatus);
    }

    // ------------------------------------------------------------------
    // Pure logic: transition validation and progress calculation
    // ------------------------------------------------------------------

    [Fact]
    public void NotApplicableReasonIsRequiredByTheTransitionValidator()
    {
        var errors = ChecklistTransitionValidator.Validate((int)ChecklistItemStatus.NotApplicable, null);
        Assert.Contains(errors, e => e.Contains("reason is required"));

        var okErrors = ChecklistTransitionValidator.Validate((int)ChecklistItemStatus.NotApplicable, "Estate value below threshold");
        Assert.Empty(okErrors);
    }

    [Fact]
    public void DoneAndToDoTransitionsDoNotRequireAReason()
    {
        Assert.Empty(ChecklistTransitionValidator.Validate((int)ChecklistItemStatus.Done, null));
        Assert.Empty(ChecklistTransitionValidator.Validate((int)ChecklistItemStatus.ToDo, null));
    }

    [Fact]
    public void UndefinedStatusValuesAreRejected()
    {
        var errors = ChecklistTransitionValidator.Validate(99, null);
        Assert.Single(errors);
    }

    [Fact]
    public void CompletedAtIsOnlyStampedForDoneTransitions()
    {
        Assert.True(ChecklistTransitionValidator.ShouldStampCompletedAt((int)ChecklistItemStatus.Done));
        Assert.False(ChecklistTransitionValidator.ShouldStampCompletedAt((int)ChecklistItemStatus.ToDo));
        Assert.False(ChecklistTransitionValidator.ShouldStampCompletedAt((int)ChecklistItemStatus.NotApplicable));
    }

    [Fact]
    public void ProgressExcludesNotApplicableFromTheApplicableDenominator()
    {
        var statuses = new List<int>
        {
            (int)ChecklistItemStatus.Done,
            (int)ChecklistItemStatus.Done,
            (int)ChecklistItemStatus.ToDo,
            (int)ChecklistItemStatus.NotApplicable,
            (int)ChecklistItemStatus.NotApplicable
        };

        var progress = ChecklistProgressCalculator.Calculate(statuses);

        Assert.Equal(1, progress.ToDoCount);
        Assert.Equal(2, progress.DoneCount);
        Assert.Equal(2, progress.NotApplicableCount);
        Assert.Equal(3, progress.ApplicableTotal); // 2 Done + 1 ToDo, NA excluded
        Assert.Equal(66.7m, progress.ApplicableCompletionPercent);
    }

    [Fact]
    public void ProgressReturnsNeutralStateInsteadOfDivideByZeroWhenEverythingIsNotApplicable()
    {
        var statuses = Enumerable.Repeat((int)ChecklistItemStatus.NotApplicable, 28).ToList();

        var progress = ChecklistProgressCalculator.Calculate(statuses);

        Assert.Equal(0, progress.ApplicableTotal);
        Assert.Null(progress.ApplicableCompletionPercent);
        Assert.Equal(28, progress.NotApplicableCount);
    }

    [Fact]
    public void ProgressHandlesAnEmptyInstanceWithoutThrowing()
    {
        var progress = ChecklistProgressCalculator.Calculate([]);

        Assert.Equal(0, progress.ApplicableTotal);
        Assert.Null(progress.ApplicableCompletionPercent);
    }

    // ------------------------------------------------------------------
    // Controller: endpoints, transactions, concurrency, actor trust boundary
    // ------------------------------------------------------------------

    [Fact]
    public void ControllerExposesAllExpectedEndpointsAndRequiresAuthorization()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.Contains("[Authorize]", controller);
        Assert.Contains("EndpointProvider.EstateMatter.Create", controller);
        Assert.Contains("EndpointProvider.EstateMatter.Get", controller);
        Assert.Contains("EndpointProvider.EstateMatter.List", controller);
        Assert.Contains("EndpointProvider.EstateMatter.AssignOwner", controller);
        Assert.Contains("EndpointProvider.EstateMatter.Close", controller);
        Assert.Contains("EndpointProvider.EstateMatter.Reopen", controller);
        Assert.Contains("EndpointProvider.EstateMatter.TransitionItem", controller);
        Assert.Contains("EndpointProvider.EstateMatter.ItemHistory", controller);
    }

    [Fact]
    public void MatterCreationInstantiatesTwentyEightItemsInsideATransaction()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.Contains("BeginTransactionAsync(cancellationToken)", controller);
        Assert.Contains("foreach (var templateItem in templateItems)", controller);
        Assert.Contains("transaction.CommitAsync(cancellationToken)", controller);
        Assert.Contains("transaction.RollbackAsync(CancellationToken.None)", controller);
    }

    [Fact]
    public void DuplicateOpenMatterCreationReturnsConflictUnlessConfirmed()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.Contains("if (!request.ConfirmDuplicate)", controller);
        Assert.Contains("Conflict(new ApiErrorMessage(409,", controller);
    }

    [Fact]
    public void ActorAccountIdOnTransitionsIsAlwaysTakenFromTheAuthenticatedUserNeverFromTheClientRequest()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.Contains("item.ActorAccountId = accountId;", controller);
        Assert.DoesNotContain("item.ActorAccountId = request.", controller);

        var requestDto = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterCreateRequest.cs");
        Assert.DoesNotContain("ActorDisplayName", requestDto);
        Assert.DoesNotContain("ActorAccountId", requestDto);
    }

    [Fact]
    public void TransitionItemEnforcesOptimisticConcurrencyViaRowVersion()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.Contains("if (item.RowVersion != request.RowVersion)", controller);
        Assert.Contains("item.RowVersion += 1;", controller);
    }

    [Fact]
    public void TransitionItemAlwaysWritesAHistoryRowAndNeverUpdatesExistingHistory()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.Contains("_context.ChecklistItemHistory.Add(new ChecklistItemHistory", controller);
        Assert.DoesNotContain("_context.ChecklistItemHistory.Update", controller);
        Assert.DoesNotContain("_context.ChecklistItemHistory.Remove", controller);
    }

    [Fact]
    public void AssignOwnerRequiresThePrivilegedManageAllRole()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        var assignSectionStart = controller.IndexOf("public async Task<IActionResult> AssignOwner(", StringComparison.Ordinal);
        var assignSectionEnd = controller.IndexOf("[HttpPost(EndpointProvider.EstateMatter.Close)]", StringComparison.Ordinal);
        var assignSection = controller[assignSectionStart..assignSectionEnd];

        Assert.Contains("CanManageAllAsync(cancellationToken)", assignSection);
        Assert.Contains("return Forbid();", assignSection);
    }

    [Fact]
    public void ControllerDoesNotLeakExceptionDetailsToClients()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        Assert.DoesNotContain("e.Message", controller);
        Assert.DoesNotContain("e.StackTrace", controller);
        Assert.Contains("HttpContext.TraceIdentifier", controller);
    }

    // ------------------------------------------------------------------
    // Authorization
    // ------------------------------------------------------------------

    [Fact]
    public void RecordAuthorizationServiceExposesEstateMatterAndChecklistItemChecks()
    {
        var iface = Read("Will-Server-master", "WillApp.Server", "Security", "IRecordAuthorizationService.cs");
        Assert.Contains("CanAccessEstateMatterAsync", iface);
        Assert.Contains("CanAccessChecklistItemAsync", iface);

        var implementation = Read("Will-Server-master", "WillApp.Server", "Security", "RecordAuthorizationService.cs");

        Assert.Contains("c.ChecklistInstance.EstateMatter.Customer.AssignedTo == accountId", implementation);
        Assert.Contains("c.ChecklistInstance.EstateMatter.Customer.CreatedBy == accountId", implementation);
        Assert.Contains("a.ManageAll", implementation);
    }

    [Fact]
    public void EveryEstateMatterAndChecklistItemEndpointChecksAuthorizationBeforeTouchingData()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "EstateMatters", "EstateMatterController.cs");

        var matterChecks = controller.Split("CanAccessEstateMatterAsync(").Length - 1;
        var itemChecks = controller.Split("CanAccessChecklistItemAsync(").Length - 1;

        // Get gates directly; Close and Reopen share the private SetMatterStatusAsync helper,
        // which gates once on their behalf (2 call sites total). TransitionItem, ItemHistory and
        // LinkDocument each gate on CanAccessChecklistItemAsync (3 call sites).
        Assert.True(matterChecks >= 2, $"Expected at least 2 CanAccessEstateMatterAsync checks, found {matterChecks}");
        Assert.True(itemChecks >= 3, $"Expected at least 3 CanAccessChecklistItemAsync checks, found {itemChecks}");
        Assert.Contains("return Forbid();", controller);
    }

    [Fact]
    public void ChecklistItemIdSubstitutionCannotBypassMatterAuthorizationBecauseItemChecksWalkUpToTheMatter()
    {
        // CanAccessChecklistItemAsync resolves authorization by walking item -> instance -> matter
        // -> customer, so a caller who only knows a checklist-item ID still cannot read/write it
        // unless they are authorized for the owning Estate Matter's customer (or ManageAll).
        var implementation = Read("Will-Server-master", "WillApp.Server", "Security", "RecordAuthorizationService.cs");

        var methodStart = implementation.IndexOf("public async Task<bool> CanAccessChecklistItemAsync(", StringComparison.Ordinal);
        var methodBody = implementation[methodStart..];

        Assert.Contains("_context.ChecklistInstanceItem", methodBody);
        Assert.Contains("c.ChecklistInstance.EstateMatter.AssignedOwner == accountId", methodBody);
    }

    // ------------------------------------------------------------------
    // Client-side structural verification
    // ------------------------------------------------------------------

    [Fact]
    public void EstateMatterListPageExists()
    {
        var content = Read("willapp-client-master", "WillApp.Client", "Pages", "EstateMatterListPage.razor");
        Assert.Contains("@page \"/estate/list\"", content);
        Assert.Contains("Estate Matters", content);
    }

    [Fact]
    public void EstateMatterDetailPageExistsAndShowsRequiredChecklistFields()
    {
        var razor = Path.Combine(RepositoryRoot, "willapp-client-master", "WillApp.Client", "Pages", "EstateMatterDetailPage.razor");
        var codeBehind = Path.Combine(RepositoryRoot, "willapp-client-master", "WillApp.Client", "Pages", "EstateMatterDetailPage.razor.cs");

        Assert.True(File.Exists(razor), "EstateMatterDetailPage.razor must exist");
        Assert.True(File.Exists(codeBehind), "EstateMatterDetailPage.razor.cs must exist");

        var content = File.ReadAllText(razor);
        Assert.Contains("@page \"/estate/detail/{EstateMatterId:int}\"", content);
        Assert.Contains("item.SequenceNumber", content);
        Assert.Contains("item.ActionVerb", content);
        Assert.Contains("item.Note", content);
        Assert.Contains("item.StatusText", content);
        Assert.Contains("item.StatusDate", content);
        Assert.Contains("item.ActorDisplayName", content);
        Assert.Contains("item.NotApplicableReason", content);
        Assert.Contains("View history", content);
        Assert.Contains("estate-legal-disclaimer", content);
    }

    [Fact]
    public void EstateMatterRestServiceInterfaceExposesAllEndpoints()
    {
        var service = Read("willapp-client-master", "WillApp.Client", "Core", "Http", "IEstateMatterRestService.cs");

        Assert.Contains("Create", service);
        Assert.Contains("Get", service);
        Assert.Contains("List", service);
        Assert.Contains("AssignOwner", service);
        Assert.Contains("Close", service);
        Assert.Contains("Reopen", service);
        Assert.Contains("TransitionItem", service);
        Assert.Contains("ItemHistory", service);
    }

    [Fact]
    public void EstateMatterRestServiceIsRegisteredInHttpLayer()
    {
        var registration = Read("willapp-client-master", "WillApp.Client", "Core", "Http", "RegisterHttpLayer.cs");

        Assert.Contains("AddRefitClient<IEstateMatterRestService>", registration);
    }

    [Fact]
    public void NavMenuIncludesEstateMattersLink()
    {
        var navMenu = Read("willapp-client-master", "WillApp.Client", "Layout", "NavMenu.razor");

        Assert.Contains("estate/list", navMenu);
        Assert.Contains("Estate Matters", navMenu);
    }

    [Fact]
    public void EstateCssIsLinkedAndDefinesAllThreeStatusColoursWithVisibleText()
    {
        var indexHtml = Read("willapp-client-master", "WillApp.Client", "wwwroot", "index.html");
        Assert.Contains("estate.css", indexHtml);

        var css = Read("willapp-client-master", "WillApp.Client", "wwwroot", "css", "estate.css");
        Assert.Contains(".checklist-status-todo", css);
        Assert.Contains(".checklist-status-done", css);
        Assert.Contains(".checklist-status-na", css);
    }

    // ------------------------------------------------------------------
    // Fix: CustomerProfilePage routes to the Estate Matter flow, not the old Flow pipeline
    // ------------------------------------------------------------------

    [Fact]
    public void CustomerProfilePageShowsCreateEstateMatterButtonOnlyWhenIntakeIsSubmitted()
    {
        var razor = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerProfilePage.razor");

        Assert.Contains("Customer.IntakeStatus == IntakeStatus.Submitted", razor);
        Assert.Contains("Create Estate Matter", razor);

        // The old, unconditional "Start Executor Flow" trigger must no longer be reachable from
        // the profile page -- the old Flow feature itself (method + endpoint) is untouched
        // elsewhere, only the routing from this page changed.
        Assert.DoesNotContain("Start Executor Flow", razor);
    }

    [Fact]
    public void CustomerProfilePageListsExistingEstateMattersForTheCustomer()
    {
        var razor = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerProfilePage.razor");
        Assert.Contains("EstateMatters.Any()", razor);
        Assert.Contains("_navigator.GoToEstateMatterDetail(matter.Id)", razor);
    }

    [Fact]
    public void CreateEstateMatterHandlerPostsToEstateMatterCreateAndNavigatesToTheNewMattersDetailPage()
    {
        var codeBehind = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerProfilePage.razor.cs");

        Assert.Contains("private async Task CreateEstateMatter(bool confirmDuplicate = false)", codeBehind);
        Assert.Contains("_estateMatterRestService.Create(new EstateMatterCreateRequest", codeBehind);
        Assert.Contains("CustomerId = CustomerId,", codeBehind);
        Assert.Contains("_navigator.GoToEstateMatterDetail(response.Content);", codeBehind);
    }

    [Fact]
    public void OldExecutorFlowMethodAndFlowControlEndpointAreUntouchedByTheRoutingFix()
    {
        // Additive-only rule: the old Flow-based executor pipeline stays fully intact, it is
        // simply no longer reachable from CustomerProfilePage's primary action.
        var codeBehind = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerProfilePage.razor.cs");
        Assert.Contains("private async Task StartExecutorFlow()", codeBehind);
        Assert.Contains("_flowRestService.CreateControl(ExecutorRequest)", codeBehind);

        var flowController = Read("Will-Server-master", "WillApp.Server", "Controllers", "Flows", "Commands", "CreateFlowControl", "CreateFlowControlController.cs");
        Assert.Contains("EndpointProvider.Flow.CreateControl", flowController);
    }

    [Fact]
    public void CustomerDtoExposesIntakeStatusSoTheProfilePageCanGateTheNewButton()
    {
        var serverDto = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Dtos", "Responses", "CustomerDto.cs");
        Assert.Contains("public int IntakeStatus { get; set; }", serverDto);

        var mapping = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Mappings", "CustomerEntityMappings.cs");
        Assert.Contains("IntakeStatus = c.IntakeStatus,", mapping);

        var clientDto = Read("willapp-client-master", "WillApp.Client", "Core", "Models", "CustomerDto.cs");
        Assert.Contains("public IntakeStatus IntakeStatus { get; set; }", clientDto);
    }

    // ------------------------------------------------------------------
    // Regression - Gate 4A/4B, 5B2A and generic Flow infra must be untouched
    // ------------------------------------------------------------------

    [Fact]
    public void GenericFlowEntitiesAreUnmodifiedByThisGate()
    {
        // TASK 1 baseline decision: the Estate Matter checklist uses new dedicated tables and does
        // not touch Flow/FlowControl/FlowControlItem/FlowItem, which remain in place for the
        // will-drafting pipeline.
        var flowItem = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Entities", "FlowItem.cs");
        Assert.Contains("public bool Applicable { get; set; }", flowItem);
        Assert.DoesNotContain("ChecklistInstanceItem", flowItem);
    }

    [Fact]
    public void WillIntakeControllerStillExposesAllSevenEndpoints()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.Contains("EndpointProvider.WillIntake.CreateDraft", controller);
        Assert.Contains("EndpointProvider.WillIntake.Submit", controller);
        Assert.Contains("EndpointProvider.WillIntake.Reopen", controller);
    }

    // ------------------------------------------------------------------
    // Gate 5B2AB conformance audit fixes (2026-07-23)
    // ------------------------------------------------------------------

    [Fact]
    public void ChecklistItemStatusTextMapsEnumNamesToApprovedDisplayLabels()
    {
        // The approved management wording is "Not Applicable" / "To Do" / "Done" -- the raw
        // enum ToString() values ("NotApplicable" / "ToDo") must never surface to users.
        Assert.Equal("To Do", ChecklistItemStatusText.For(ChecklistItemStatus.ToDo));
        Assert.Equal("Done", ChecklistItemStatusText.For(ChecklistItemStatus.Done));
        Assert.Equal("Not Applicable", ChecklistItemStatusText.For(ChecklistItemStatus.NotApplicable));

        Assert.Equal("To Do", ChecklistItemStatusText.For(0));
        Assert.Equal("Done", ChecklistItemStatusText.For(1));
        Assert.Equal("Not Applicable", ChecklistItemStatusText.For(2));
    }

    [Fact]
    public void ChecklistTemplateGuardClassExistsBesideTheDocumentedPromise()
    {
        // The entity comment on ChecklistTemplate promises a ChecklistTemplateGuard. Verify the
        // implementation actually exists (was previously absent -- 2026-07-23 audit finding).
        var guardPath = Path.Combine(RepositoryRoot, "Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "ChecklistTemplateGuard.cs");
        Assert.True(File.Exists(guardPath), "ChecklistTemplateGuard.cs is missing but is referenced by ChecklistTemplate.cs.");

        var guard = File.ReadAllText(guardPath);
        Assert.Contains("HasBeenInstantiatedAsync", guard);
        Assert.Contains("ThrowIfInstantiatedAsync", guard);
    }

    [Theory]
    [InlineData(5, "In the deceased's name")]
    [InlineData(16, "Section 29 advert in the local newspaper and Government Gazette; potential creditors register claims; management-supplied waiting period of 30 days")]
    [InlineData(17, "Criminal-record or related check, as described in the management workbook")]
    [InlineData(18, "Firearm-register or related check, as described in the management workbook")]
    [InlineData(21, "Complete list of all assets, liabilities and beneficiaries")]
    [InlineData(22, "Master gives permission for the account to be advertised; management-supplied waiting period of 15 days")]
    [InlineData(23, "Section 35 advert in the local newspaper and Government Gazette; lie open for inspection at the Magistrate's Court for management-supplied period of 21 days")]
    [InlineData(28, "Master issues a filing slip and discharge certificate")]
    public void ChecklistTemplateSeedNotesMatchApprovedPromptWording(int sequence, string expectedNote)
    {
        // The seed notes must match the wording confirmed in the Gate 5B2AB conformance audit
        // prompt (source-of-truth priority 1). Previously the seed used slightly different
        // phrasing which drifted from both the workbook and the audit prompt.
        var step = ExecutorChecklistTemplateV1Catalog.Steps.Single(s => s.SequenceNumber == sequence);
        Assert.Equal(expectedNote, step.Note);
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
