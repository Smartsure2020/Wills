using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;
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

    public UploadDocumentController(IDbCommand<DocumentAddDto, Document> uploadDocumentCommand)
    {
        _uploadDocumentCommand = uploadDocumentCommand;
    }

    [HttpPost(EndpointProvider.Document.Upload)]
    public async Task<IActionResult> UploadDocument(UploadDocumentRequest request, CancellationToken cancellationToken)
    {
        if (request.CustomerId <= 0)
            return BadRequest("Invalid request parameters");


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