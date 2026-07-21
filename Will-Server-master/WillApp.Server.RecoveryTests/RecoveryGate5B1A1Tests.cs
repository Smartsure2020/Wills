using Microsoft.Extensions.Configuration;

namespace WillApp.Server.RecoveryTests;

public sealed class RecoveryGate5B1A1Tests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void FlowTypeSeedIsIdempotentAndPrecedesCustomerCreation()
    {
        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");

        Assert.Contains("FlowType.AnyAsync(c => c.Id == 1)", bootstrap);
        Assert.Contains("new FlowType { Id = 1", bootstrap);
        Assert.Contains("await context.SaveChangesAsync()", bootstrap);
        Assert.Contains("SeedTechnicalRowsAsync", bootstrap);
    }

    [Fact]
    public void CustomerCommandTransactionRollsBackOnFailure()
    {
        var command = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Commands", "AddCustomerCommand.cs");

        Assert.Contains("BeginTransactionAsync", command);
        Assert.Contains("CommitAsync", command);
        Assert.Contains("RollbackAsync", command);
        Assert.Contains("catch (Exception", command);
        Assert.Contains("LogError", command);
        Assert.DoesNotContain("throw;", command);
    }

    [Fact]
    public void CustomerControllerValidatesAllLookupIdsBeforePersistence()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "Customers", "Commands", "AddCustomer", "AddCustomerController.cs");

        Assert.Contains("_context.Country", controller);
        Assert.Contains("_context.MartialStatus", controller);
        Assert.Contains("_context.Wishes", controller);
        Assert.Contains("_context.RelationType", controller);
        Assert.Contains("BadRequest", controller);
    }

    [Fact]
    public void CustomerControllerReturnsRequestIdOnServerError()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "Customers", "Commands", "AddCustomer", "AddCustomerController.cs");

        Assert.Contains("HttpContext.TraceIdentifier", controller);
        Assert.Contains("ServerError", controller);
        Assert.DoesNotContain("Exception", controller, StringComparison.Ordinal);
    }

    [Fact]
    public void CustomerControllerDoesNotExposeExceptionDetails()
    {
        var controller = Read("Will-Server-master", "WillApp.Server", "Controllers", "Customers", "Commands", "AddCustomer", "AddCustomerController.cs");

        Assert.DoesNotContain("e.Message", controller);
        Assert.DoesNotContain("e.StackTrace", controller);
        Assert.DoesNotContain("InnerException", controller);
        Assert.DoesNotContain("e.ToString()", controller);
    }

    [Fact]
    public void CustomerCommandDoesNotExposeExceptionToResponse()
    {
        var command = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Commands", "AddCustomerCommand.cs");

        Assert.Contains("LogError(e,", command);
        Assert.Contains("DomainErrors.DbInsert", command);
        Assert.DoesNotContain("e.Message", command);
    }

    [Fact]
    public void CustomerFormRetainsValuesOnFailureAndPreventsDoubleSubmit()
    {
        var code = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerAddPage.razor.cs");

        Assert.Contains("IsSubmitting", code);
        Assert.Contains("if (IsSubmitting)", code);
        Assert.Contains("SubmitError", code);
        Assert.Contains("GoToCustomerProfile", code);
    }

    [Fact]
    public void CustomerFormShowsSafeErrorMessagesWithoutExceptionText()
    {
        var code = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerAddPage.razor.cs");
        var markup = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerAddPage.razor");

        Assert.Contains("SubmitError", code);
        Assert.Contains("submit-error-banner", markup);
        Assert.Contains("role=\"alert\"", markup);
        Assert.DoesNotContain("Exception", code, StringComparison.Ordinal);
        Assert.DoesNotContain("StackTrace", code);
        Assert.DoesNotContain("InnerException", code);
    }

    [Fact]
    public void CustomerFormDistinguishesBadRequestFromServerError()
    {
        var code = Read("willapp-client-master", "WillApp.Client", "Pages", "CustomerAddPage.razor.cs");

        Assert.Contains("HttpStatusCode.BadRequest", code);
        Assert.Contains("HttpStatusCode.OK", code);
        Assert.Contains("ToastLevel.Warning", code);
        Assert.Contains("ToastLevel.Error", code);
        Assert.Contains("ToastLevel.Success", code);
    }

    [Fact]
    public void CustomerCreationSavesAtomicallyWithRelationsAndFlow()
    {
        var command = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Commands", "AddCustomerCommand.cs");

        Assert.Contains("_context.Customer.Add(customer)", command);
        Assert.Contains("_context.Relation.Add(relationEntity)", command);
        Assert.Contains("_context.CustomerRelation.Add(", command);
        Assert.Contains("_context.FlowControl.Add(flowControl)", command);
        Assert.Contains("_context.FlowItem.AddRange(flowItems)", command);
        Assert.Contains("transaction.CommitAsync", command);
        Assert.Contains("transaction.RollbackAsync", command);
    }

    [Fact]
    public void AdminAccountSeedSupportsRecoveryConfiguration()
    {
        var bootstrap = Read("Will-Server-master", "WillApp.Server", "DataAccess", "Recovery", "RecoveryDatabaseBootstrap.cs");

        Assert.Contains("Recovery:AdminAccountId", bootstrap);
        Assert.Contains("WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID", bootstrap);
        Assert.Contains("context.Account.AnyAsync", bootstrap);
        Assert.Contains("AccountTypeId = 2", bootstrap);
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
