using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Components;

public sealed partial class ExecutorCardItem
{
    [Inject] public INavigatorService Navigator { get; set; }

    [Parameter] public FlowDto FlowInfo { get; set; } = new();
}