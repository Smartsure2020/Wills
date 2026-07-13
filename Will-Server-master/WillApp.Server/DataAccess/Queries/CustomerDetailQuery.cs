using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Errors;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Shared.Errors;

namespace WillApp.Server.DataAccess.Queries;

public sealed class CustomerDetailQuery : IDbQuery<int, CustomerDto>
{
    private readonly IApplicationDbContext _context;

    public CustomerDetailQuery(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CustomerDto>> GetAsync(int id, CancellationToken cancellationToken)
    {
        if (id <= 0) return Result.Failure<CustomerDto>(ValidationError.InvalidIdParam);

        CustomerDto? customer = await _context.Customer
            .Where(c => c.Id == id)
            .MapToDetailedCustomerDto()
            .FirstOrDefaultAsync(cancellationToken);

        if (customer is null) return Result.Failure<CustomerDto>(DomainErrors.EntityNotFound);

        return Result.Success(customer);
    }
}