using Refit;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Http.Contracts.Responses;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;

namespace WillApp.Client.Core.Http;

public interface ICustomerRestService
{
    [Get("/Customer/Get")]
    Task<CustomerDto> GetCustomer(int customerId);

    [Get("/Customer/AdvancedSearch")]
    Task<PagedList<CustomerListItemDto>> GetCustomers([Query] CustomersListRequest request);

    [Get("/Customer/search")]
    Task<List<CustomerDto>> Search(string searchText);

    [Get("/Customer/Documents")]
    Task<ParentDocumentDto> GetDocuments([Query] CustomerDocumentRequest request);

    [Get("/Customer/calculations")]
    Task<CalculationItemResponse> GetCalculations(int customerId);

    [Post("/Customer/addcalculations")]
    Task<ApiResponse<string>> AddCalculations(List<CalculationItem> calculationItems);

    [Post("/Customer/Add")]
    Task<ApiResponse<int>> AddCustomer(CustomerAddRequest request);

    [Post("/Customer/AssignBroker")]
    Task<ApiResponse<string>> AssignBroker(AssignRequest request);
}
