using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.Security;
using WillApp.Server.S3;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Commands.UploadDocument;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class UploadDocumentController : ControllerBase
{
    private readonly IDbCommand<DocumentAddDto, Document> _uploadDocumentCommand;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public UploadDocumentController(IDbCommand<DocumentAddDto, Document> uploadDocumentCommand, IRecordAuthorizationService recordAuthorization)
    {
        _uploadDocumentCommand = uploadDocumentCommand;
        _recordAuthorization = recordAuthorization;
    }

    [HttpPost(EndpointProvider.Document.Upload)]
    public async Task<IActionResult> UploadDocument(UploadDocumentRequest request, CancellationToken cancellationToken)
    {
        if (request.CustomerId <= 0)
            return BadRequest("Invalid request parameters");

        if (!await _recordAuthorization.CanAccessCustomerAsync(request.CustomerId, cancellationToken))
            return Forbid();

        if (request.FlowItemId > 0 && !await _recordAuthorization.CanAttachDocumentToFlowItemAsync(request.CustomerId, request.FlowItemId, cancellationToken))
            return Forbid();


        if (!request.IsFolder && request.FileInfo.FileBytes == Array.Empty<byte>())
            return BadRequest("Invalid request parameters");

        DocumentAddDto documentAddDto = new(
            request.ParentId,
            request.CustomerId,
            request.FlowItemId,
            request.IsFolder,
            request.InVault,
            request.DocumentName,
            request.Password,
            request.FileInfo);

        Result<Document> documentResult =
            await _uploadDocumentCommand.ExecuteAsync(documentAddDto, cancellationToken);

        return documentResult.IsFailure
            ? ApiResponseHandler.ServerError("Failed to upload")
            : Ok(documentResult.Value);
    }
}
