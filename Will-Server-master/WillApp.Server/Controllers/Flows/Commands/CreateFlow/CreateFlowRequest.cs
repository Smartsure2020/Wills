using Microsoft.AspNetCore.Mvc;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Flows.Commands.CreateFlow;


public sealed class CreateFlowRequest
{
    public int CustomerId { get; init; }
    public int FlowTypeId { get; init; }
}