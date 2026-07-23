using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.RecoveryTests;

public sealed class RecoveryGate3ATests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void EfModelContainsCompleteRecoveryTableSet()
    {
        using var context = new ApplicationDbContext();

        var tables = context.Model.GetEntityTypes()
            .Select(entity => entity.GetTableName())
            .Where(table => !string.IsNullOrWhiteSpace(table))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var expected = new[]
        {
            "account",
            "account_type",
            "calculation_item",
            "calculation_item_type",
            "country",
            "customer",
            "customer_relation",
            "document",
            "document_template",
            "document_version",
            "flow",
            "flow_control",
            "flow_control_item",
            "flow_item",
            "flow_item_document",
            "flow_type",
            "mail",
            "marital_status",
            "relation",
            "relation_type",
            "wishes",
            "next_of_kin",
            "customer_wishes",
            "estate_matter",
            "checklist_template",
            "checklist_template_item",
            "checklist_instance",
            "checklist_instance_item",
            "checklist_item_history",
            "checklist_item_document",
            "customer_intake_history",
            "estate_calculator_ruleset",
            "estate_calculator_ruleset_tariff",
            "estate_calculator_ruleset_plan",
            "estate_calculator_ruleset_conveyance_band",
            "estate_calculation_snapshot"
        };

        // Gate 5B2B adds 7 new tables (estate_matter, checklist_template, checklist_template_item,
        // checklist_instance, checklist_instance_item, checklist_item_history,
        // checklist_item_document) on top of the 23 tables Gate 5B2A left behind. The Gate 5B2AB
        // conformance-audit remediation adds one more (customer_intake_history). Gate 5B2C adds 5
        // more (estate_calculator_ruleset, _tariff, _plan, _conveyance_band, estate_calculation_snapshot).
        Assert.Equal(36, tables.Count);
        Assert.All(expected, table => Assert.Contains(table, tables));
    }

    [Fact]
    public void PreviouslyMissingTablesArePresentInEfModel()
    {
        using var context = new ApplicationDbContext();
        var tables = context.Model.GetEntityTypes()
            .Select(entity => entity.GetTableName())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Contains("calculation_item", tables);
        Assert.Contains("calculation_item_type", tables);
        Assert.Contains("country", tables);
        Assert.Contains("flow_item_document", tables);
        Assert.Contains("mail", tables);
        Assert.Contains("wishes", tables);
    }

    [Fact]
    public void CurrentUserFallsBackToKeycloakSubjectClaim()
    {
        const string expectedSubject = "11111111-2222-3333-4444-555555555555";
        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    [new Claim("sub", expectedSubject)],
                    "Bearer"))
            }
        };

        var service = new CurrentUserService(accessor);

        Assert.Equal(expectedSubject, service.AccountId);
    }

    [Fact]
    public void RecoveryConfigurationUsesLocalKeycloakAndLocalApi()
    {
        var frontendProgram = Read("willapp-client-master", "WillApp.Client", "Program.cs");
        var compose = Read("docker-compose.recovery.yml");

        Assert.Contains("http://localhost:8081/realms/elevate-protector", frontendProgram);
        Assert.Contains("http://localhost:5081", Read("willapp-client-master", "WillApp.Client", "Core", "Providers", "StringProvider.cs"));
        Assert.Contains("WILLAPP_KEYCLOAK_METADATA_ADDRESS", compose);
        Assert.Contains("WILLAPP_KEYCLOAK_INTERNAL_AUTHORITY", compose);
        Assert.Contains("http://keycloak:8080/realms/elevate-protector/.well-known/openid-configuration", compose);
    }

    [Fact]
    public void RecoverySourceDoesNotUseHistoricalIdentityManagerOrDefaultPassword()
    {
        var recoveryFiles = new[]
        {
            Read("willapp-client-master", "WillApp.Client", "Core", "Services", "IdentityService.cs"),
            Read("Will-Server-master", "WillApp.Server", "MailTemplates", "AccountCreated.htm"),
            Read("Will-Server-master", "WillApp.Server", "MailTemplates", "BrokerAccountCreated.htm")
        };

        Assert.All(recoveryFiles, content => Assert.DoesNotContain("Password@123", content));
        var stringProvider = Read("willapp-client-master", "WillApp.Client", "Core", "Providers", "StringProvider.cs");
        Assert.Contains("http://localhost:5999/unavailable-identity-manager", stringProvider);
    }

    [Fact]
    public void RecoveryStorageServicePreventsAwsS3Use()
    {
        var program = Read("Will-Server-master", "WillApp.Server", "Program.cs");
        var recoveryStorage = Read("Will-Server-master", "WillApp.Server", "S3", "RecoveryStorageService.cs");
        var recoveryBackchannel = Read("Will-Server-master", "WillApp.Server", "Security", "RecoveryKeycloakBackchannelHandler.cs");

        Assert.Contains("RecoveryStorageService", program);
        Assert.Contains("RecoveryKeycloakBackchannelHandler", program);
        Assert.Contains("Document storage is disabled in local recovery mode.", recoveryStorage);
        Assert.DoesNotContain("AmazonS3Client", recoveryStorage);
        Assert.Contains("_internalBase", recoveryBackchannel);
    }

    [Fact]
    public void LoadingPanelOnlyRendersWhileLoading()
    {
        var loadingPanel = Read("willapp-client-master", "WillApp.Client", "Shared", "Loading", "LoadingPanel.razor");

        Assert.Contains("@if (IsLoading)", loadingPanel);
        Assert.DoesNotContain("CssShowLoadingPanel", loadingPanel);
    }

    [Fact]
    public void RecoveryPagesClearLoadingAndRenderEmptyOrErrorStates()
    {
        var pages = new[]
        {
            Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerListPage.razor.cs"),
            Read("willapp-client-master", "WillApp.Client", "Pages", "UserListPage.razor.cs"),
            Read("willapp-client-master", "WillApp.Client", "Pages", "Templates.razor.cs"),
            Read("willapp-client-master", "WillApp.Client", "Pages", "OpenFlows.razor.cs"),
            Read("willapp-client-master", "WillApp.Client", "Pages", "ExecutorFlow.razor.cs")
        };

        Assert.All(pages, content =>
        {
            Assert.Contains("_hasLoaded = true;", content);
            Assert.Contains("LoadingHandler.StopLoading();", content);
            Assert.Contains("_loadError", content);
        });

        Assert.Contains("No customers exist in this fresh local recovery database.", Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerListPage.razor"));
        Assert.Contains("No template folders exist in this fresh local recovery database.", Read("willapp-client-master", "WillApp.Client", "Pages", "Templates.razor"));
        Assert.Contains("No open flows exist in this fresh local recovery database.", Read("willapp-client-master", "WillApp.Client", "Pages", "OpenFlows.razor"));
        Assert.Contains("No executor flows exist in this fresh local recovery database.", Read("willapp-client-master", "WillApp.Client", "Pages", "ExecutorFlow.razor"));
    }

    [Fact]
    public void CalculatorExplainsBlankRecoveryRowsWithoutSeedingBusinessLookups()
    {
        var calculator = Read("willapp-client-master", "WillApp.Client", "Components", "Calculator.razor");
        var recoveryBootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");

        Assert.Contains("blank calculator rows below are working inputs, not recovered lookup data", calculator);
        Assert.DoesNotContain("CalculationItemType", recoveryBootstrap);
        Assert.DoesNotContain("DocumentTemplate", recoveryBootstrap);
        // FlowType ID 1 is a required technical row for customer creation (Gate 5B1A.1), not a business lookup seed.
    }

    [Fact]
    public void ActiveRecoveryFilesDoNotReferenceHistoricalServices()
    {
        var activeRecoveryFiles = new[]
        {
            Read(".env.recovery.example"),
            Read("docker-compose.recovery.yml"),
            Read("Will-Server-master", "WillApp.Server", "S3", "RecoveryStorageService.cs"),
            Read("willapp-client-master", "WillApp.Client", "Core", "Services", "IdentityService.cs"),
            Read("Will-Server-master", "WillApp.Server", "MailTemplates", "AccountCreated.htm"),
            Read("Will-Server-master", "WillApp.Server", "MailTemplates", "BrokerAccountCreated.htm"),
            Read("Will-Server-master", "WillApp.Server", "MailTemplates", "UpdateRequest.htm")
        };

        var forbidden = new[]
        {
            "elevateprotector.online",
            "coreapi.elevateprotector.online",
            "identity-manager.elevateprotector.online",
            "auth.simplydevops.co.za",
            "prod.db.elevateprotector.online",
            "prod.db.elevate-risk.co.za",
            "amazonaws.com",
            "elevateyou"
        };

        foreach (var content in activeRecoveryFiles)
        {
            Assert.All(forbidden, value => Assert.DoesNotContain(value, content, StringComparison.OrdinalIgnoreCase));
        }
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
