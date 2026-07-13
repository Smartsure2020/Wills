using Refit;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;

namespace WillApp.Client.Core.Http;

public interface IAccountRestService
{
    [Get("/Account/current")]
    Task<AccountDto> GetCurrent();

    [Get("/Account/GetList")]
    Task<PagedList<AccountDto>> GetByTypeId([Query] BrokerRequest request);

    [Post("/Account/Create")]
    Task<ApiResponse<AccountDto>> Create(CreateInternalIdentityRequest request);

    [Post("/Account/update")]
    Task<ApiResponse<string>> UpdateAccount(UpdateAccountRequest request);
}