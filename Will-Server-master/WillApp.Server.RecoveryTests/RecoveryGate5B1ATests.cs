using Microsoft.Extensions.Configuration;

namespace WillApp.Server.RecoveryTests;

public sealed class RecoveryGate5B1ATests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void DemoLookupCatalogUsesStableDistinctLocalValues()
    {
        var catalog = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDemoLookupCatalog.cs");

        Assert.Contains("9001, \"South Africa (Recovery demo only)\"", catalog);
        Assert.Contains("9011, \"Single\"", catalog);
        Assert.Contains("9012, \"Married\"", catalog);
        Assert.Contains("9013, \"Divorced\"", catalog);
        Assert.Contains("9014, \"Widowed\"", catalog);
        Assert.Contains("Not specified - pending management decision", catalog);
        Assert.DoesNotContain("Executor", catalog, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DemoLookupSeedingIsExplicitlyOptInAndIdempotent()
    {
        var enabled = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Recovery:EnableDemoLookups"] = "true"
            })
            .Build();
        var disabled = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Recovery:EnableDemoLookups"] = "false"
            })
            .Build();
        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");

        Assert.True(WillApp.Server.DataAccess.Recovery.RecoveryDemoLookupCatalog.IsEnabled(enabled));
        Assert.False(WillApp.Server.DataAccess.Recovery.RecoveryDemoLookupCatalog.IsEnabled(disabled));
        Assert.Contains("RecoveryDemoLookupCatalog.IsEnabled(configuration)", bootstrap);
        Assert.Contains("environment.IsEnvironment(\"Recovery\")", bootstrap);
        Assert.Contains("c.Id == item.Id || c.Description == item.Description", bootstrap);
        Assert.Contains("await context.SaveChangesAsync();", bootstrap);
    }

    [Fact]
    public void CustomerCreationRejectsUnknownLookupIdsBeforePersistence()
    {
        var command = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Commands", "AddCustomerCommand.cs");

        Assert.Contains("LookupValuesExistAsync", command);
        Assert.Contains("_context.Country.AnyAsync", command);
        Assert.Contains("_context.MartialStatus.AnyAsync", command);
        Assert.Contains("_context.Wishes.AnyAsync", command);
        Assert.Contains("_context.RelationType.CountAsync", command);
        Assert.Contains("DomainErrors.InvalidLookup", command);
    }

    [Fact]
    public void LegacyCustomerAddPageNoLongerHostsItsOwnScopedStyles()
    {
        // Gate 5B2AB conformance-audit remediation: the legacy customer-creation form (with its
        // temporary single-Wishes dropdown) was retired; its scoped CSS is orphaned dead weight
        // and was deleted along with the form markup/code.
        Assert.False(File.Exists(Path.Combine(RepositoryRoot, "willapp-client-master", "WillApp.Client", "Pages", "CustomerAddPage.razor.css")));
    }

    [Fact]
    public void RecoveryDemoConfigurationDoesNotEnableStagingOrExternalServices()
    {
        var compose = Read("docker-compose.recovery.yml");
        var example = Read(".env.recovery.example");

        Assert.Contains("Recovery__EnableDemoLookups", compose);
        Assert.Contains("WILLAPP_RECOVERY_DEMO_LOOKUPS=false", example);
        Assert.DoesNotContain("amazonaws.com", compose, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("identity-manager", compose, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("elevateprotector.online", compose, StringComparison.OrdinalIgnoreCase);
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
