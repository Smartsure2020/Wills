using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;
namespace WillApp.Client.Components;

public sealed partial class CustomerCard
{
    [Inject] public INavigatorService _navigator { get; set; }

    [Parameter] public CustomerListItemDto CustomerData { get; set; }
}
