namespace WillApp.Server.RecoveryTests;

public sealed class RecoveryGate4BSecurityTests
{
    private static readonly string RepositoryRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void AccountRoutesRequireManageAllForEnumerationCreationAndPrivilegeChanges()
    {
        var listController = Read("Will-Server-master", "WillApp.Server", "Controllers", "Accounts", "Queries", "GetBrokers", "GetBrokersController.cs");
        var createController = Read("Will-Server-master", "WillApp.Server", "Controllers", "Accounts", "Commands", "Create", "CreateAccountController.cs");
        var updateController = Read("Will-Server-master", "WillApp.Server", "Controllers", "Accounts", "Commands", "Update", "UpdateController.cs");
        var recordAuthorization = Read("Will-Server-master", "WillApp.Server", "Security", "RecordAuthorizationService.cs");

        Assert.Contains("CanManageAllAsync", listController);
        Assert.Contains("return Forbid();", listController);
        Assert.Contains("CanManageAllAsync", createController);
        Assert.Contains("return Forbid();", createController);
        Assert.Contains("CanAccessAccountAsync", updateController);
        Assert.Contains("request.ManageAll != account.ManageAll", updateController);
        Assert.Contains("At least one active administrator must remain.", updateController);
        Assert.Contains("c.Id == currentAccountId && c.Active", recordAuthorization);
    }

    [Fact]
    public void CustomerSearchIsScopedBeforeResultsAreMaterialized()
    {
        var searchController = Read("Will-Server-master", "WillApp.Server", "Controllers", "Customers", "Queries", "SearchCustomer", "SearchCustomerController.cs");

        Assert.Contains("FilterByAdmin(manageAll, accountId)", searchController);
        Assert.Contains("FilterBySearchText(searchText)", searchController);
        Assert.DoesNotContain("ToListAsync(cancellationToken).Where", searchController);
    }

    [Fact]
    public void TemplateWritesRequireManageAllWhileTemplateReadsRemainAuthenticated()
    {
        var addTemplate = Read("Will-Server-master", "WillApp.Server", "Controllers", "Documents", "Commands", "AddTemplate", "AddTemplateItemController.cs");
        var removeTemplate = Read("Will-Server-master", "WillApp.Server", "Controllers", "Documents", "Commands", "RemoveTemplateItem", "RemoveTemplateItemController.cs");
        var templateRead = Read("Will-Server-master", "WillApp.Server", "Controllers", "Documents", "Queries", "Templates", "TemplatesController.cs");

        Assert.Contains("CanManageAllAsync", addTemplate);
        Assert.Contains("return Forbid();", addTemplate);
        Assert.Contains("CanManageAllAsync", removeTemplate);
        Assert.Contains("return Forbid();", removeTemplate);
        Assert.Contains("[Authorize]", templateRead);
    }

    [Fact]
    public void FlowItemDocumentRoutesValidateFlowCustomerDocumentChain()
    {
        var service = Read("Will-Server-master", "WillApp.Server", "Security", "RecordAuthorizationService.cs");
        var flowItemDocuments = Read("Will-Server-master", "WillApp.Server", "Controllers", "Documents", "Queries", "FlowItemDocuments", "FlowItemDocumentsController.cs");
        var upload = Read("Will-Server-master", "WillApp.Server", "Controllers", "Documents", "Commands", "UploadDocument", "UploadDocumentController.cs");

        Assert.Contains("CanAttachDocumentToFlowItemAsync", service);
        Assert.Contains("c.FlowControl.CustomerId == customerId", service);
        Assert.Contains("CanAccessFlowItemDocumentAsync", service);
        Assert.Contains("c.Document.CustomerId == c.FlowItem.FlowControl.CustomerId", service);
        Assert.Contains("CanAccessFlowItemAsync(flowItemId", flowItemDocuments);
        Assert.Contains("c.Document.CustomerId == c.FlowItem.FlowControl.CustomerId", flowItemDocuments);
        Assert.Contains("CanAttachDocumentToFlowItemAsync(request.CustomerId, request.FlowItemId", upload);
    }

    [Fact]
    public void Gate4BDependencyPatchesStayOnDotNet8AndUseDocumentedSecurityFloors()
    {
        var serverProject = Read("Will-Server-master", "WillApp.Server", "WillApp.Server.csproj");
        var testProject = Read("Will-Server-master", "WillApp.Server.RecoveryTests", "WillApp.Server.RecoveryTests.csproj");
        var clientProject = Read("willapp-client-master", "WillApp.Client", "WillApp.Client.csproj");

        Assert.Contains("<TargetFramework>net8.0</TargetFramework>", serverProject);
        Assert.Contains("Include=\"MailKit\" Version=\"4.16.0\"", serverProject);
        Assert.Contains("Include=\"Npgsql\" Version=\"8.0.3\"", serverProject);
        Assert.Contains("Include=\"Npgsql.EntityFrameworkCore.PostgreSQL\" Version=\"8.0.2\"", serverProject);
        Assert.Contains("Include=\"Microsoft.EntityFrameworkCore\" Version=\"8.0.2\"", serverProject);
        Assert.Contains("Include=\"Microsoft.Extensions.Caching.Memory\" Version=\"8.0.1\"", serverProject);
        Assert.Contains("Include=\"Ojave.Core\" Version=\"1.1.11\"", serverProject);
        Assert.Contains("Include=\"Microsoft.EntityFrameworkCore\" Version=\"8.0.2\"", testProject);
        Assert.Contains("Include=\"Microsoft.Extensions.Caching.Memory\" Version=\"8.0.1\"", testProject);
        Assert.Contains("Include=\"System.Net.Http\" Version=\"4.3.4\"", testProject);
        Assert.Contains("Include=\"System.Text.RegularExpressions\" Version=\"4.3.1\"", testProject);
        Assert.Contains("Include=\"Microsoft.Extensions.Caching.Memory\" Version=\"8.0.1\"", clientProject);
        Assert.Contains("Include=\"Ojave.Core\" Version=\"1.1.11\"", clientProject);
        Assert.Contains("Include=\"Refit\" Version=\"7.2.22\"", clientProject);
        Assert.Contains("Include=\"Refit.HttpClientFactory\" Version=\"7.2.22\"", clientProject);
        Assert.Contains("Include=\"Refit.Newtonsoft.Json\" Version=\"7.2.22\"", clientProject);
        Assert.Contains("Include=\"System.Text.Json\" Version=\"8.0.5\"", clientProject);
    }

    private static string Read(params string[] path)
        => File.ReadAllText(Path.Combine([RepositoryRoot, .. path]));
}
