using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Security;
using WillApp.Server.S3;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Queries.DownloadDocument;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class DownloadController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IStorageService _storageService;
    private readonly IConfiguration _config;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public DownloadController(IApplicationDbContext context, IStorageService storageService, IConfiguration config, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _storageService = storageService;
        _config = config;
        _recordAuthorization = recordAuthorization;
    }

    [HttpGet(EndpointProvider.Document.Download)]
    public async Task<IActionResult> Download(long documentId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessDocumentAsync(documentId, cancellationToken))
            return Forbid();

        var document = await _context.Document
            .Where(c => c.Id == documentId)
            .FirstOrDefaultAsync(cancellationToken);

        if (document is null) return NotFound();

        S3Object s3Object = new()
        {
            Name = document.InternalName,
            BucketName = "elevateyou",
            FileExt = Path.GetExtension(document.DocumentName)
        };

        AwsCredentials awsCredentials = new()
        {
            AWSSecretKey = _config["AwsConfiguration:AWSSecretKey"],
            AWSAccessKey = _config["AwsConfiguration:AWSAccessKey"]
        };

        var file = await _storageService.DownloadAsync(s3Object, awsCredentials);

        return File(file.Stream, "application/pdf", document.DocumentName);
    }
}
