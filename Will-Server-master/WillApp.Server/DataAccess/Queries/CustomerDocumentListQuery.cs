using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Errors;
using WillApp.Server.DataAccess.Mappings;

namespace WillApp.Server.DataAccess.Queries;

public sealed class CustomerDocumentListQuery : IDbQuery<CustomerDocumentListRequest, ParentDocumentDto>
{
    private readonly IApplicationDbContext _context;

    public CustomerDocumentListQuery(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ParentDocumentDto>> GetAsync(CustomerDocumentListRequest input, CancellationToken cancellationToken)
    {
        ParentDocumentDto parentDto = new();
        List<DocumentItemDto> documents = [];

        Flow openFlow  = await _context.Flow
            .Where(c => c.CustomerId == input.CustomerId
                        && c.FinalVerifiedDate == null)
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefaultAsync(cancellationToken);

        if (input.ParentId == 0)
        {
            documents = await _context.Document
                .Where(c => c.CustomerId == input.CustomerId
                            && c.ParentId == 0
                            && c.Active)
                .OrderByDescending(c => c.InVault)
                .MapToDocumentDto()
                .ToListAsync(cancellationToken);

            parentDto.Documents = documents;
            parentDto.HasOpenRequest = openFlow is not null;

            return Result.Success(parentDto);
        }

        parentDto = await _context.Document
            .Where(c => c.Id == input.ParentId
                    && c.Active)
            .MapToParentDocumentDto()
            .FirstOrDefaultAsync(cancellationToken);

        if (parentDto is null) return Result.Failure<ParentDocumentDto>(DomainErrors.EntityNotFound);

        parentDto.HasOpenRequest = openFlow is not null;

        documents = await _context.Document
            .Where(c => c.ParentId == input.ParentId
                    && c.Active)
            .OrderByDescending(c => c.InVault)
            .MapToDocumentDto()
            .ToListAsync(cancellationToken);

        parentDto.Documents = documents;

        return Result.Success(parentDto);
    }
}