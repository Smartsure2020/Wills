using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.Security;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Customers.Queries.CustomerDocumentsController;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public class CustomerDocumentsController : ControllerBase
{
    private readonly IDbQuery<CustomerDocumentListRequest, ParentDocumentDto> _getCustomerDocumentsQuery;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public CustomerDocumentsController(IDbQuery<CustomerDocumentListRequest, ParentDocumentDto> getCustomerDocumentsQuery, IRecordAuthorizationService recordAuthorization)
    {
        _getCustomerDocumentsQuery = getCustomerDocumentsQuery;
        _recordAuthorization = recordAuthorization;
    }

    [HttpGet(EndpointProvider.Customer.Documents)]
    public async Task<IActionResult> GetDocuments([FromQuery] CustomerDocumentRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(request.CustomerId, cancellationToken))
            return Forbid();

        CustomerDocumentListRequest dbRequest = new(request.CustomerId, request.ParentId);
        Result<ParentDocumentDto> documentResult =
            await _getCustomerDocumentsQuery.GetAsync(dbRequest, cancellationToken);

        return documentResult.IsFailure
            ? ApiResponseHandler.ServerError("An error occurred while fetching customer documents")
            : Ok(documentResult.Value);
    }
}
