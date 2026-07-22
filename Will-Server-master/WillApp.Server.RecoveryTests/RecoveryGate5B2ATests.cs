using WillApp.Server.Controllers.WillIntake;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Enums;

namespace WillApp.Server.RecoveryTests;

public sealed class RecoveryGate5B2ATests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    // ------------------------------------------------------------------
    // Schema
    // ------------------------------------------------------------------

    [Fact]
    public void IntakeStatusEnumHasExpectedOrdinalValues()
    {
        Assert.Equal(0, (int)IntakeStatus.Draft);
        Assert.Equal(1, (int)IntakeStatus.ReadyForReview);
        Assert.Equal(2, (int)IntakeStatus.Submitted);
    }

    [Fact]
    public void NextOfKinAndCustomerWishesEntitiesExposeExpectedShape()
    {
        var nextOfKin = new NextOfKin
        {
            Id = 1,
            CustomerId = 42,
            Name = "Test Person",
            CellNumber = "0820000000",
            EmailAddress = "test@example.test",
            Relationship = "Sibling"
        };

        Assert.Equal(42, nextOfKin.CustomerId);

        var wishes = new CustomerWishes
        {
            Id = 1,
            CustomerId = 42,
            FuneralMethod = "Burial",
            LivingWill = true,
            Memorial = false
        };

        Assert.Equal("Burial", wishes.FuneralMethod);
    }

    [Fact]
    public void CustomerEntityWishesIdIsOptionalAndSupportsNewIntakeFields()
    {
        var customer = new Customer
        {
            WishesId = null,
            IntakeStatus = (int)IntakeStatus.Draft,
            RowVersion = 1,
            Initial = "",
            MaidenName = "",
            Language = ""
        };

        Assert.Null(customer.WishesId);
        Assert.Equal(1, customer.RowVersion);
    }

    [Fact]
    public void MigrationScriptIsAdditiveAndIdempotent()
    {
        var script = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Schema", "Migration_Gate5B2A.sql");

        Assert.Contains("ADD COLUMN IF NOT EXISTS", script);
        Assert.Contains("CREATE TABLE IF NOT EXISTS next_of_kin", script);
        Assert.Contains("CREATE TABLE IF NOT EXISTS customer_wishes", script);
        Assert.Contains("CREATE UNIQUE INDEX IF NOT EXISTS ix_next_of_kin_customer_id ON next_of_kin (customer_id);", script);
        Assert.Contains("CREATE UNIQUE INDEX IF NOT EXISTS ix_customer_wishes_customer_id ON customer_wishes (customer_id);", script);
        Assert.Contains("ALTER TABLE customer ALTER COLUMN wishes_id DROP NOT NULL;", script);
        Assert.DoesNotContain("DROP TABLE", script);
        Assert.DoesNotContain("DROP COLUMN", script);
    }

    [Fact]
    public void RecoveryBootstrapAppliesMigrationBeforeSeeding()
    {
        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");

        Assert.Contains("await context.Database.EnsureCreatedAsync();", bootstrap);
        Assert.Contains("await ApplyGate5B2AMigrationAsync(context);", bootstrap);
        Assert.Contains("Migration_Gate5B2A.sql", bootstrap);
        Assert.Contains("ExecuteSqlRawAsync(script)", bootstrap);

        var ensureIndex = bootstrap.IndexOf("EnsureCreatedAsync();", StringComparison.Ordinal);
        var migrationIndex = bootstrap.IndexOf("ApplyGate5B2AMigrationAsync(context);", StringComparison.Ordinal);
        var seedIndex = bootstrap.IndexOf("SeedTechnicalRowsAsync(context, configuration);", StringComparison.Ordinal);

        Assert.True(ensureIndex < migrationIndex);
        Assert.True(migrationIndex < seedIndex);
    }

    // ------------------------------------------------------------------
    // Validation - customer / next of kin / wishes / organ donor / executor
    // ------------------------------------------------------------------

    private static WillIntakeCreateRequest ValidRequest() => new()
    {
        Title = "Mr",
        Initial = "J",
        FirstName = "Jordan",
        LastName = "Smith",
        IDNumber = "8001015800081",
        ContactNumber = "0820000000",
        Email = "jordan@example.test",
        CountryId = 9001,
        DateOfBirth = new DateTime(1980, 1, 1),
        Language = "English",
        NextOfKin = new NextOfKinRequest
        {
            Name = "Alex Smith",
            CellNumber = "0821111111",
            EmailAddress = "alex@example.test",
            Relationship = "Sibling"
        },
        Wishes = new CustomerWishesRequest
        {
            FuneralMethod = "Burial",
            LivingWill = true,
            Memorial = false
        },
        RegisteredDonor = true,
        WillDonate = false,
        ElevateExecutorNominated = true,
        OtherExecutorNominated = false
    };

    [Fact]
    public void MissingMandatoryCustomerFieldsAreRejectedOnSubmit()
    {
        var request = ValidRequest();
        request.IDNumber = "";
        request.Title = "";
        request.Initial = "";
        request.Email = "";

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.Contains("IDNumber is required.", errors);
        Assert.Contains("Title is required.", errors);
        Assert.Contains("Initial is required.", errors);
        Assert.Contains("Email is required.", errors);
    }

    [Fact]
    public void ValidDraftSaveWithIncompleteDataSucceeds()
    {
        var request = new WillIntakeCreateRequest { CountryId = 0 };
        var errors = WillIntakeValidator.ValidateDraft(request);

        Assert.Empty(errors);
    }

    [Fact]
    public void DraftRejectsNegativeCountryId()
    {
        var request = new WillIntakeCreateRequest { CountryId = -1 };
        var errors = WillIntakeValidator.ValidateDraft(request);

        Assert.Single(errors);
    }

    [Fact]
    public void CompleteRequestPassesSubmissionValidation()
    {
        var errors = WillIntakeValidator.ValidateForSubmission(ValidRequest());

        Assert.Empty(errors);
    }

    [Fact]
    public void BurialCremationExclusivityIsEnforced()
    {
        var neither = ValidRequest();
        neither.Wishes!.FuneralMethod = "Neither";
        Assert.Contains(WillIntakeValidator.ValidateForSubmission(neither), e => e.Contains("Burial' or 'Cremation'"));

        var both = ValidRequest();
        both.Wishes!.FuneralMethod = "Burial,Cremation";
        Assert.Contains(WillIntakeValidator.ValidateForSubmission(both), e => e.Contains("Burial' or 'Cremation'"));

        var burialOnly = ValidRequest();
        burialOnly.Wishes!.FuneralMethod = "Burial";
        Assert.DoesNotContain(WillIntakeValidator.ValidateForSubmission(burialOnly), e => e.Contains("FuneralMethod"));

        var cremationOnly = ValidRequest();
        cremationOnly.Wishes!.FuneralMethod = "Cremation";
        Assert.DoesNotContain(WillIntakeValidator.ValidateForSubmission(cremationOnly), e => e.Contains("FuneralMethod"));
    }

    [Fact]
    public void LivingWillAndMemorialAreIndependentOfEachOther()
    {
        foreach (var livingWill in new[] { true, false })
        {
            foreach (var memorial in new[] { true, false })
            {
                var request = ValidRequest();
                request.Wishes!.LivingWill = livingWill;
                request.Wishes!.Memorial = memorial;

                var errors = WillIntakeValidator.ValidateForSubmission(request);

                Assert.DoesNotContain(errors, e => e.Contains("LivingWill") || e.Contains("Memorial"));
            }
        }
    }

    [Fact]
    public void OrganDonorFieldsMustBeExplicitlySetWithNoInference()
    {
        var request = ValidRequest();
        request.RegisteredDonor = null;
        request.WillDonate = null;

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.Contains("RegisteredDonor must be explicitly set (true or false).", errors);
        Assert.Contains("WillDonate must be explicitly set (true or false).", errors);
    }

    [Fact]
    public void ConditionalExecutorFieldsAreMandatoryWhenOtherExecutorNominated()
    {
        var request = ValidRequest();
        request.OtherExecutorNominated = true;
        request.OtherExecutorName = null;
        request.OtherExecutorRelationship = null;

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.Contains("OtherExecutorName is required when OtherExecutorNominated is true.", errors);
        Assert.Contains("OtherExecutorRelationship is required when OtherExecutorNominated is true.", errors);
    }

    [Fact]
    public void ExecutorFieldsNotRequiredWhenOtherExecutorNotNominated()
    {
        var request = ValidRequest();
        request.OtherExecutorNominated = false;
        request.OtherExecutorName = null;
        request.OtherExecutorRelationship = null;

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.DoesNotContain(errors, e => e.Contains("OtherExecutorName") || e.Contains("OtherExecutorRelationship"));
    }

    [Fact]
    public void EmptySpouseShellIsRejected()
    {
        var request = ValidRequest();
        request.Spouse = new SpouseRequest();

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.Contains(errors, e => e.Contains("Spouse cannot be an empty shell"));
    }

    [Fact]
    public void CompleteSpousePassesValidation()
    {
        var request = ValidRequest();
        request.Spouse = new SpouseRequest
        {
            Title = "Mrs",
            Initial = "A",
            FirstName = "Alex",
            LastName = "Smith",
            ContactNumber = "0823333333",
            Email = "alex.spouse@example.test",
            DateOfBirth = new DateTime(1982, 2, 2),
            IDNumber = "8202025800080"
        };

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.DoesNotContain(errors, e => e.StartsWith("Spouse"));
    }

    [Fact]
    public void EmptyChildShellIsRejected()
    {
        var request = ValidRequest();
        request.Children.Add(new ChildRequest());

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.Contains(errors, e => e.Contains("Children[0] cannot be an empty shell"));
    }

    [Fact]
    public void CompleteChildPassesValidationAndMaidenNameIsOptional()
    {
        var request = ValidRequest();
        request.Children.Add(new ChildRequest
        {
            Title = "Miss",
            Initial = "C",
            FirstName = "Casey",
            LastName = "Smith",
            DateOfBirth = new DateTime(2010, 5, 5)
        });

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.DoesNotContain(errors, e => e.StartsWith("Children[0]"));
    }

    [Fact]
    public void OnlyOneSpouseIsRepresentableOnTheRequestShape()
    {
        // The request contract only exposes a single Spouse property of type SpouseRequest (not a
        // list), so more than one spouse per intake cannot be represented at all - this is a
        // structural, compile-time guarantee rather than a runtime rule.
        var spouseProperty = typeof(WillIntakeCreateRequest).GetProperty(nameof(WillIntakeCreateRequest.Spouse));

        Assert.NotNull(spouseProperty);
        Assert.Equal(typeof(SpouseRequest), spouseProperty!.PropertyType);
    }

    [Fact]
    public void MaidenNameIsNeverMandatoryForSpouseOrChildren()
    {
        var request = ValidRequest();
        request.Spouse = new SpouseRequest
        {
            Title = "Mrs",
            Initial = "A",
            FirstName = "Alex",
            LastName = "Smith",
            MaidenName = "",
            ContactNumber = "0823333333",
            Email = "alex.spouse@example.test",
            DateOfBirth = new DateTime(1982, 2, 2),
            IDNumber = "8202025800080"
        };
        request.Children.Add(new ChildRequest
        {
            Title = "Miss",
            Initial = "C",
            FirstName = "Casey",
            LastName = "Smith",
            MaidenName = "",
            DateOfBirth = new DateTime(2010, 5, 5)
        });

        var errors = WillIntakeValidator.ValidateForSubmission(request);

        Assert.DoesNotContain(errors, e => e.Contains("MaidenName"));
    }

    // ------------------------------------------------------------------
    // Controller shape / workflow / security / transactions
    // ------------------------------------------------------------------

    [Fact]
    public void ControllerExposesAllSixWorkflowEndpointsAndRequiresAuthorization()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.Contains("[Authorize]", controller);
        Assert.Contains("EndpointProvider.WillIntake.CreateDraft", controller);
        Assert.Contains("EndpointProvider.WillIntake.Get", controller);
        Assert.Contains("EndpointProvider.WillIntake.UpdateDraft", controller);
        Assert.Contains("EndpointProvider.WillIntake.ValidateForReview", controller);
        Assert.Contains("EndpointProvider.WillIntake.Submit", controller);
        Assert.Contains("EndpointProvider.WillIntake.Reopen", controller);
        Assert.Contains("EndpointProvider.WillIntake.List", controller);
    }

    [Fact]
    public void ControllerEnforcesRecordLevelAuthorizationOnEveryIntakeSpecificEndpoint()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var occurrences = controller.Split("_recordAuthorization.CanAccessCustomerAsync(intakeId, cancellationToken)").Length - 1;

        // Get, UpdateDraft, ValidateForReview, Submit, Reopen all gate on CanAccessCustomerAsync.
        Assert.True(occurrences >= 5, $"Expected at least 5 CanAccessCustomerAsync checks, found {occurrences}");
        Assert.Contains("return Forbid();", controller);
    }

    [Fact]
    public void UpdateDraftEnforcesOptimisticConcurrencyViaRowVersion()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.Contains("request.RowVersion is not null && request.RowVersion.Value != customer.RowVersion", controller);
        Assert.Contains("Conflict(", controller);
        Assert.Contains("customer.RowVersion += 1;", controller);
    }

    [Fact]
    public void DraftAndUpdateAndSubmitAndReopenTransitionsAreImplemented()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.Contains("IntakeStatus = IntakeStatusDraft", controller);
        Assert.Contains("customer.IntakeStatus = IntakeStatusReadyForReview;", controller);
        Assert.Contains("customer.IntakeStatus = IntakeStatusSubmitted;", controller);
        Assert.Contains("customer.SubmittedAt = DateTime.Now;", controller);
        Assert.Contains("customer.SubmittedBy = accountId;", controller);
        Assert.Contains("Only submitted will intakes can be reopened.", controller);
        Assert.Contains("customer.SubmittedAt = null;", controller);
    }

    [Fact]
    public void RelatedRecordsSaveAtomicallyUnderATransactionForCreateAndUpdate()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.Contains("BeginTransactionAsync(cancellationToken)", controller);
        Assert.Contains("transaction.CommitAsync(cancellationToken)", controller);
        Assert.Contains("transaction.RollbackAsync(CancellationToken.None)", controller);
        Assert.Contains("catch (Exception e)", controller);
        Assert.Contains("_logger.LogError(e,", controller);
    }

    [Fact]
    public void ControllerDoesNotLeakExceptionDetailsToClients()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        Assert.DoesNotContain("e.Message", controller);
        Assert.DoesNotContain("e.StackTrace", controller);
        Assert.DoesNotContain("InnerException", controller);
        Assert.Contains("HttpContext.TraceIdentifier", controller);
    }

    [Fact]
    public void ListEndpointExcludesSensitiveFieldsAndScopesToOwnRecordsUnlessManageAll()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        // The projection for List only selects Id/FirstName/LastName/IntakeStatus/DateCreated.
        var listSectionStart = controller.IndexOf("public async Task<IActionResult> List(", StringComparison.Ordinal);
        var listSectionEnd = controller.IndexOf("[HttpPut(EndpointProvider.WillIntake.UpdateDraft)]", StringComparison.Ordinal);
        var listSection = controller[listSectionStart..listSectionEnd];

        Assert.DoesNotContain("IDNumber", listSection);
        Assert.DoesNotContain("MonthlyIncome", listSection);
        Assert.DoesNotContain("Wishes", listSection);
        Assert.Contains("CanManageAllAsync", listSection);
        Assert.Contains("c.AssignedTo == accountId || c.CreatedBy == accountId", listSection);
    }

    [Fact]
    public void ValidateForReviewAndSubmitBothRunTheSameMandatoryFieldValidator()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");

        var occurrences = controller.Split("WillIntakeValidator.ValidateForSubmission(snapshot)").Length - 1;
        Assert.Equal(2, occurrences);
    }

    [Fact]
    public void FamilyRelationsUseSeededDemoRelationTypeIds()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "WillIntake", "WillIntakeController.cs");
        var catalog = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDemoLookupCatalog.cs");

        Assert.Contains("SpouseRelationTypeId = 9021", controller);
        Assert.Contains("ChildRelationTypeId = 9022", controller);
        Assert.Contains("9021, \"Spouse", catalog);
        Assert.Contains("9022, \"Child", catalog);
    }

    // ------------------------------------------------------------------
    // Regression - Gate 5B1A.1 customer creation must still work
    // ------------------------------------------------------------------

    [Fact]
    public void ExistingCustomerCreationCommandIsUnaffectedByWillIntakeChanges()
    {
        var command = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Commands", "AddCustomerCommand.cs");

        Assert.Contains("BeginTransactionAsync", command);
        Assert.Contains("CommitAsync", command);
        Assert.Contains("RollbackAsync", command);
        Assert.Contains("_context.Customer.Add(customer)", command);
        Assert.Contains("_context.FlowControl.Add(flowControl)", command);
    }

    [Fact]
    public void CustomerConfigStillMapsAllPreExistingLookupRelationships()
    {
        var config = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Configs", "CustomerConfig.cs");

        Assert.Contains("HasOne(c => c.CountryOfOrigin)", config);
        Assert.Contains("HasOne(c => c.MaritalStatus)", config);
        Assert.Contains("HasOne(c => c.Wishes)", config);
        Assert.Contains(".IsRequired(false);", config);
        Assert.Contains("HasOne(c => c.NextOfKin)", config);
        Assert.Contains("HasOne(c => c.CustomerWishes)", config);
    }

    [Fact]
    public void WishesLookupTableAndEnumCoexistWithNewStructuredWishes()
    {
        var catalog = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDemoLookupCatalog.cs");

        // The 9031 demo Wishes lookup row is retained for legacy customers; new intakes populate
        // the customer_wishes table instead and leave Customer.WishesId null.
        Assert.Contains("9031, \"Not specified", catalog);
    }

    // ------------------------------------------------------------------
    // Client-side structural verification
    // ------------------------------------------------------------------

    [Fact]
    public void WillIntakePageRazorMarkupExists()
    {
        var file = Path.Combine(RepositoryRoot, "willapp-client-master", "WillApp.Client", "Pages", "WillIntakePage.razor");
        Assert.True(File.Exists(file), "WillIntakePage.razor markup file must exist");

        var content = File.ReadAllText(file);
        Assert.Contains("@page \"/intake/create\"", content);
        Assert.Contains("@page \"/intake/{IntakeId:int}\"", content);
        Assert.Contains("Personal Details", content);
        Assert.Contains("Next of Kin", content);
        Assert.Contains("Wishes", content);
        Assert.Contains("Organ Donation", content);
        Assert.Contains("Executor Nomination", content);
        Assert.Contains("Review & Submit", content);
    }

    [Fact]
    public void WillIntakeDetailPageExists()
    {
        var razor = Path.Combine(RepositoryRoot, "willapp-client-master", "WillApp.Client", "Pages", "WillIntakeDetailPage.razor");
        var codeBehind = Path.Combine(RepositoryRoot, "willapp-client-master", "WillApp.Client", "Pages", "WillIntakeDetailPage.razor.cs");

        Assert.True(File.Exists(razor), "WillIntakeDetailPage.razor must exist");
        Assert.True(File.Exists(codeBehind), "WillIntakeDetailPage.razor.cs must exist");

        var content = File.ReadAllText(razor);
        Assert.Contains("@page \"/intake/detail/{IntakeId:int}\"", content);
        Assert.Contains("Reopen as Draft", content);
    }

    [Fact]
    public void WillIntakeListPageExists()
    {
        var razor = Path.Combine(RepositoryRoot, "willapp-client-master", "WillApp.Client", "Pages", "WillIntakeListPage.razor");
        Assert.True(File.Exists(razor), "WillIntakeListPage.razor must exist");

        var content = File.ReadAllText(razor);
        Assert.Contains("@page \"/intake/list\"", content);
        Assert.Contains("New Will Intake", content);
    }

    [Fact]
    public void WillIntakeRestServiceInterfaceExposesAllEndpoints()
    {
        var service = Read("willapp-client-master", "WillApp.Client", "Core", "Http", "IWillIntakeRestService.cs");

        Assert.Contains("CreateDraft", service);
        Assert.Contains("Get", service);
        Assert.Contains("List", service);
        Assert.Contains("UpdateDraft", service);
        Assert.Contains("ValidateForReview", service);
        Assert.Contains("Submit", service);
        Assert.Contains("Reopen", service);
    }

    [Fact]
    public void WillIntakeRestServiceIsRegisteredInHttpLayer()
    {
        var registration = Read("willapp-client-master", "WillApp.Client", "Core", "Http", "RegisterHttpLayer.cs");

        Assert.Contains("AddRefitClient<IWillIntakeRestService>", registration);
        Assert.Contains("AddHttpMessageHandler<OIDCTokenHandler>()", registration);
    }

    [Fact]
    public void NavigatorServiceExposesFourWillIntakeRoutes()
    {
        var nav = Read("willapp-client-master", "WillApp.Client", "Core", "Services", "NavigatorService.cs");

        Assert.Contains("GoToWillIntakeCreate", nav);
        Assert.Contains("GoToWillIntake(int id)", nav);
        Assert.Contains("GoToWillIntakeList", nav);
        Assert.Contains("GoToWillIntakeDetail(int id)", nav);
        Assert.Contains("\"/intake/create\"", nav);
        Assert.Contains("\"/intake/list\"", nav);
        Assert.Contains("\"/intake/detail/", nav);
    }

    [Fact]
    public void NavMenuIncludesWillIntakeLink()
    {
        var navMenu = Read("willapp-client-master", "WillApp.Client", "Layout", "NavMenu.razor");

        Assert.Contains("intake/list", navMenu);
        Assert.Contains("Will Intake", navMenu);
    }

    [Fact]
    public void IntakeCssIsLinkedAndContainsSectionProgressStyles()
    {
        var indexHtml = Read("willapp-client-master", "WillApp.Client", "wwwroot", "index.html");
        Assert.Contains("intake.css", indexHtml);

        var css = Read("willapp-client-master", "WillApp.Client", "wwwroot", "css", "intake.css");
        Assert.Contains(".section-progress", css);
        Assert.Contains(".section-step-active", css);
        Assert.Contains(".review-summary", css);
        Assert.Contains(".validation-pass", css);
        Assert.Contains(".validation-fail", css);
        Assert.Contains(".detail-grid", css);
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
