using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Errors;

namespace WillApp.Server.DataAccess.Commands;

public sealed class AddFlowCommand : IDbCommand<CreateFlowRequestDto, bool>
{
    private readonly IApplicationDbContext _context;

    public AddFlowCommand(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> ExecuteAsync(CreateFlowRequestDto request, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var openFlow = await _context.FlowControl
                .Where(c => c.FlowTypeId == request.FlowTypeId
                            && c.CustomerId == request.CustomerId
                            && c.Completed == false)
                .AnyAsync(cancellationToken);

            if (openFlow) return Result.Failure<bool>(DomainErrors.AlreadyExists);

            List<FlowControlItem> flowControlItems = await _context.FlowControlItem
                .Where(c => c.FlowTypeId == request.FlowTypeId)
                .OrderBy(c => c.OrderBy)
                .ToListAsync(cancellationToken);

            FlowControl flowControl = new()
            {
                AssignedTo = request.AssignedTo,
                CustomerId = request.CustomerId,
                FlowTypeId = request.FlowTypeId,
                DateCreated = DateTime.Now,
                CreatedBy = request.CreatedBy
            };

            _context.FlowControl.Add(flowControl);
            await _context.SaveChangesAsync(cancellationToken);

            List<FlowItem> flowItems = [];

            foreach (var item in flowControlItems)
            {
                flowItems.Add(new FlowItem()
                {
                    FlowControlId = flowControl.Id,
                    FlowControlItemId = item.Id,
                    CheckedBy = null,
                    CheckedDate = null,
                    Applicable = true,
                    OrderBy = item.OrderBy
                });
            }

            _context.FlowItem.AddRange(flowItems);

            if (request.FlowTypeId == 3) // Executor
            {
                Document headDocument = new()
                {
                    ParentId = 0,
                    CustomerId = request.CustomerId,
                    DocumentName = "Executor Flow Documents",
                    IsFolder = true,
                    Password = string.Empty,
                    DateCreated = DateTime.Now,
                    CreatedBy = request.CreatedBy
                };

                _context.Document.Add(headDocument);
                await _context.SaveChangesAsync(cancellationToken);

                List<Document> documents = [];

                int count = 1;
                foreach (var item in flowItems)
                {
                    documents.Add(new Document()
                    {
                        ParentId = headDocument.Id,
                        CustomerId = request.CustomerId,
                        DocumentName = $"{count}. {item.FlowControlItem.Description}",
                        IsFolder = true,
                        Password = string.Empty,
                        DateCreated = DateTime.Now,
                        CreatedBy = request.CreatedBy
                    });

                    count++;
                }

                _context.Document.AddRange(documents);
                await _context.SaveChangesAsync(cancellationToken);

                List<FlowItemDocument> flowItemDocuments = [];

                for (int i = 0; i < flowItems.Count; i++)
                {
                    flowItemDocuments.Add(new FlowItemDocument()
                    {
                        FlowItemId = flowItems[i].Id,
                        DocumentId = documents[i].Id
                    });
                }

                _context.FlowItemDocument.AddRange(flowItemDocuments);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure<bool>(DomainErrors.DbInsert);
        }

        return true;
    }
}

public sealed class CreateFlowRequestDto
{
    public CreateFlowRequestDto(string createdBy, string assignedTo, int customerId, int flowTypeId)
    {
        CreatedBy = createdBy;
        AssignedTo = assignedTo;
        CustomerId = customerId;
        FlowTypeId = flowTypeId;
    }

    public string CreatedBy { get; private init; }
    public string AssignedTo { get; private init; }
    public int CustomerId { get; private init; }
    public int FlowTypeId { get; private init; }
}