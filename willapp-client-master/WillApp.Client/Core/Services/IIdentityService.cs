using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Services;

public interface IIdentityService
{
    Task<AccountDto?> CreateIdentity(CreateInternalIdentityRequest identityRequest);
}