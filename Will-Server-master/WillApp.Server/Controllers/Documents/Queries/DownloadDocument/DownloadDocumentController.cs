using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.S3;
using WillApp.Server.Shared.Primitives;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Queries.DownloadDocument;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class DownloadDocumentController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IStorageService _storageService;
    private readonly IConfiguration _config;

    public DownloadDocumentController(IApplicationDbContext context, IStorageService storageService, IConfiguration config)
    {
        _context = context;
        _storageService = storageService;
        _config = config;
    }

    //[HttpGet(EndpointProvider.Document.Download)]
    public async Task<IActionResult> Download(long documentId, CancellationToken cancellationToken)
    {
        var document = await _context.Document
            .Where(c => c.Id == documentId)
            .FirstOrDefaultAsync(cancellationToken);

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

        return Ok(new CommonFileItem()
        {
            FileBytes = file.FileBytes,
            FileName = document.DocumentName,
            ContentType = file.FileExt
        });

        //return File(file.FileBytes, "application/octet-stream", file.FileExt);
    }
}