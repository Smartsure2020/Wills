using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Errors;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.S3;
using WillApp.Server.Shared.Errors;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Services;
using Exception = System.Exception;

namespace WillApp.Server.DataAccess.Commands;

public sealed class AddDocumentCommand : IDbCommand<DocumentAddDto, Document>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IStorageService _storageService;
    private readonly IConfiguration _config;

    public AddDocumentCommand(IApplicationDbContext context, ICurrentUserService currentUserService, IStorageService storageService, IConfiguration config)
    {
        _context = context;
        _currentUserService = currentUserService;
        _storageService = storageService;
        _config = config;
    }

    public async Task<Result<Document>> ExecuteAsync(DocumentAddDto input, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            if (input.CustomerId <= 0) return Result.Failure<Document>(ValidationError.InvalidIdParam);

            Document documentEntity = input.MapToDocument(_currentUserService.AccountId);

            if (!documentEntity.IsFolder)
            {
                documentEntity.DocumentName = input.FileInfo.FileName;
            }

            documentEntity.InternalName = $"{Guid.NewGuid()}_{documentEntity.DocumentName}";

            documentEntity.Path = FilePathHandler.GetFullPath(documentEntity.CustomerId, documentEntity.DocumentName);

            _context.Document.Add(documentEntity);
            await _context.SaveChangesAsync(cancellationToken);

            if (!documentEntity.IsFolder)
            {
                if (input.FlowItemId != 0)
                {
                    var parentId = await _context.FlowItemDocument
                        .Where(c => c.FlowItemId == input.FlowItemId
                                    && c.Document.IsFolder)
                        .Select(c => c.Document.Id)
                        .FirstOrDefaultAsync(cancellationToken);

                    documentEntity.ParentId = parentId;

                    _context.FlowItemDocument.Add(new FlowItemDocument()
                    {
                        FlowItemId = input.FlowItemId,
                        DocumentId = documentEntity.Id
                    });
                }

                await using var memStream = new MemoryStream(input.FileInfo.FileBytes);

                S3Object s3Object = new()
                {
                    Name = documentEntity.InternalName,
                    BucketName = "elevateyou",
                    InputStream = memStream
                };

                AwsCredentials awsCredentials = new()
                {
                    AWSSecretKey = _config["AwsConfiguration:AWSSecretKey"],
                    AWSAccessKey = _config["AwsConfiguration:AWSAccessKey"]
                };

                var result = await _storageService.UploadAsync(s3Object, awsCredentials);

                if (result.StatusCode != 200)
                {
                    return Result.Failure<Document>(DomainErrors.DbInsert);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new Document()
            {
                Id = documentEntity.Id,
                ParentId = documentEntity.ParentId,
                CustomerId = documentEntity.CustomerId,
                IsFolder = documentEntity.IsFolder,
                DocumentName = documentEntity.DocumentName,
                DateCreated = documentEntity.DateCreated
            };
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure<Document>(DomainErrors.DbInsert);
        }
    }
}