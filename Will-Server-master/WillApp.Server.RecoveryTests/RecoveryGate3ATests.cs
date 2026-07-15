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
            "wishes"
        };

        Assert.Equal(21, tables.Count);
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

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
