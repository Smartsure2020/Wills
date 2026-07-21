using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Errors;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Mail;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.DataAccess.Commands;

public sealed class AddCustomerCommand : IDbCommand<CustomerAddDto, CustomerDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IDbCommand<CreateFlowRequestDto, bool> _createFlowCommand;
    private readonly ICurrentUserService _currentUserService;
    private readonly Microsoft.Extensions.Logging.ILogger<AddCustomerCommand> _logger;

    public AddCustomerCommand(IApplicationDbContext context, ICurrentUserService currentUserService, IDbCommand<CreateFlowRequestDto, bool> createFlowCommand, Microsoft.Extensions.Logging.ILogger<AddCustomerCommand> logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _createFlowCommand = createFlowCommand;
        _logger = logger;
    }

    public async Task<Result<CustomerDto>> ExecuteAsync(CustomerAddDto input, CancellationToken cancellationToken)
    {
        if (!await LookupValuesExistAsync(input, cancellationToken))
        {
            return Result.Failure<CustomerDto>(DomainErrors.InvalidLookup);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            List<Relation> relations = [];

            input.CreatedById = _currentUserService.AccountId;

            Customer customer = input.MapToCustomer();

            _context.Customer.Add(customer);

            foreach (var relation in input.Relations)
            {
                if (string.IsNullOrWhiteSpace(relation.FirstName) || string.IsNullOrWhiteSpace(relation.LastName))
                {
                    continue;
                }

                Relation relationEntity = relation.MapToRelation();
                relationEntity.DateCreated = DateTime.Now;
                relationEntity.CreatedBy = _currentUserService.AccountId;
                _context.Relation.Add(relationEntity);

                relations.Add(relationEntity);
            }

            await _context.SaveChangesAsync(cancellationToken);

            foreach (var item in relations)
            {
                _context.CustomerRelation.Add(new CustomerRelation()
                {
                    CustomerId = customer.Id,
                    RelationId = item.Id
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            List<FlowControlItem> flowControlItems = await _context.FlowControlItem
                .Where(c => c.FlowTypeId == 1)
                .OrderBy(c => c.OrderBy)
                .ToListAsync(cancellationToken);

            FlowControl flowControl = new()
            {
                AssignedTo = _currentUserService.AccountId,
                CustomerId = customer.Id,
                FlowTypeId = 1,
                DateCreated = DateTime.Now,
                CreatedBy = _currentUserService.AccountId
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

            var documentTemplates = await _context.DocumentTemplate.ToListAsync(cancellationToken);

            foreach (var template in documentTemplates)
            {
                _context.Document.Add(new Document()
                {
                    ParentId = template.ParentId,
                    CustomerId = customer.Id,
                    IsFolder = true,
                    InVault = false,
                    Path = FilePathHandler.GetFullPath(customer.Id, template.DocumentName),
                    DocumentName = template.DocumentName,
                    ContentType = template.ContentType,
                    CreatedBy = _currentUserService.AccountId,
                    DateCreated = DateTime.Now
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new CustomerDto() { Id = customer.Id };
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Customer creation failed for account {AccountId}; transaction will be rolled back", _currentUserService.AccountId);
            await transaction.RollbackAsync(CancellationToken.None);
            return Result.Failure<CustomerDto>(DomainErrors.DbInsert);
        }
    }

    private async Task<bool> LookupValuesExistAsync(CustomerAddDto input, CancellationToken cancellationToken)
    {
        var countryExists = await _context.Country.AnyAsync(c => c.Id == input.CountryId, cancellationToken);
        var maritalStatusExists = await _context.MartialStatus.AnyAsync(c => c.Id == input.MartialStatusId, cancellationToken);
        var wishesExists = await _context.Wishes.AnyAsync(c => c.Id == input.WishesId, cancellationToken);

        if (!countryExists || !maritalStatusExists || !wishesExists)
        {
            return false;
        }

        var relationTypeIds = input.Relations
            .Where(relation => !string.IsNullOrWhiteSpace(relation.FirstName) || !string.IsNullOrWhiteSpace(relation.LastName))
            .Select(relation => relation.RelationTypeId)
            .Distinct()
            .ToList();

        if (relationTypeIds.Count > 0)
        {
            var knownCount = await _context.RelationType.CountAsync(type => relationTypeIds.Contains(type.Id), cancellationToken);
            if (knownCount != relationTypeIds.Count) return false;
        }

        return true;
    }
}
