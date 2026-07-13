using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Services;

public interface ICurrentIdentityService
{
    Task<AccountDto> ManageIdentityAsync();
}