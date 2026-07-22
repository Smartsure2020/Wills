using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Enums;
using WillApp.Server.Security;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.WillIntake;

[Authorize]
[ApiController]
[Route(RouteProvider.WillIntake)]
public sealed class WillIntakeController : ControllerBase
{
    // RelationType ids seeded by RecoveryDemoLookupCatalog for the recovery demo environment.
    private const int SpouseRelationTypeId = 9021;
    private const int ChildRelationTypeId = 9022;

    private const int IntakeStatusDraft = (int)IntakeStatus.Draft;
    private const int IntakeStatusReadyForReview = (int)IntakeStatus.ReadyForReview;
    private const int IntakeStatusSubmitted = (int)IntakeStatus.Submitted;

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRecordAuthorizationService _recordAuthorization;
    private readonly Microsoft.Extensions.Logging.ILogger<WillIntakeController> _logger;

    public WillIntakeController(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IRecordAuthorizationService recordAuthorization,
        Microsoft.Extensions.Logging.ILogger<WillIntakeController> logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _recordAuthorization = recordAuthorization;
        _logger = logger;
    }

    [HttpPost(EndpointProvider.WillIntake.CreateDraft)]
    public async Task<IActionResult> CreateDraft(WillIntakeCreateRequest request, CancellationToken cancellationToken)
    {
        var draftErrors = WillIntakeValidator.ValidateDraft(request);
        if (draftErrors.Count > 0)
        {
            return ApiResponseHandler.BadRequest(draftErrors.ToArray());
        }

        var lookupResult = await LookupsAreValidAsync(request, cancellationToken);
        if (!lookupResult.IsValid)
        {
            return ApiResponseHandler.BadRequest(lookupResult.Error);
        }

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        await using var transaction = await ((ApplicationDbContext)_context).Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var customer = new Customer
            {
                AssignedTo = accountId,
                CreatedBy = accountId,
                Active = true,
                IntakeStatus = IntakeStatusDraft,
                RowVersion = 1,
                DateCreated = DateTime.Now,
                CountryId = request.CountryId > 0 ? request.CountryId : null,
                MartialStatusId = request.MartialStatusId
            };

            ApplyRequestToCustomer(customer, request);

            _context.Customer.Add(customer);
            await _context.SaveChangesAsync(cancellationToken);

            await UpsertChildRecordsAsync(customer.Id, request, accountId, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Ok(customer.Id);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Will intake draft creation failed for account {AccountId}; transaction will be rolled back", accountId);
            await transaction.RollbackAsync(CancellationToken.None);
            return ApiResponseHandler.ServerError("Unable to create will intake draft. Please retry using the request ID if the problem continues.", HttpContext.TraceIdentifier);
        }
    }

    [HttpGet(EndpointProvider.WillIntake.Get)]
    public async Task<IActionResult> Get(int intakeId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(intakeId, cancellationToken))
        {
            return Forbid();
        }

        var customer = await LoadCustomerAsync(intakeId, cancellationToken);
        if (customer is null)
        {
            return NotFound();
        }

        return Ok(BuildResponse(customer));
    }

    [HttpGet(EndpointProvider.WillIntake.List)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        var canManageAll = await _recordAuthorization.CanManageAllAsync(cancellationToken);

        var query = _context.Customer.Where(c => c.Active);

        if (!canManageAll)
        {
            query = query.Where(c => c.AssignedTo == accountId || c.CreatedBy == accountId);
        }

        var results = await query
            .OrderByDescending(c => c.DateCreated)
            .Select(c => new
            {
                c.Id,
                c.FirstName,
                c.LastName,
                c.IntakeStatus,
                c.DateCreated
            })
            .ToListAsync(cancellationToken);

        return Ok(results);
    }

    [HttpPut(EndpointProvider.WillIntake.UpdateDraft)]
    public async Task<IActionResult> UpdateDraft(int intakeId, WillIntakeCreateRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(intakeId, cancellationToken))
        {
            return Forbid();
        }

        var draftErrors = WillIntakeValidator.ValidateDraft(request);
        if (draftErrors.Count > 0)
        {
            return ApiResponseHandler.BadRequest(draftErrors.ToArray());
        }

        var lookupResult = await LookupsAreValidAsync(request, cancellationToken);
        if (!lookupResult.IsValid)
        {
            return ApiResponseHandler.BadRequest(lookupResult.Error);
        }

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        var customer = await _context.Customer.FirstOrDefaultAsync(c => c.Id == intakeId && c.Active, cancellationToken);
        if (customer is null)
        {
            return NotFound();
        }

        if (customer.IntakeStatus != IntakeStatusDraft && customer.IntakeStatus != IntakeStatusReadyForReview)
        {
            return ApiResponseHandler.BadRequest("Only draft will intakes can be updated. Reopen a submitted intake first.");
        }

        if (request.RowVersion is not null && request.RowVersion.Value != customer.RowVersion)
        {
            return Conflict(new ApiErrorMessage(409, ["The will intake was modified by another request. Reload and try again."]));
        }

        await using var transaction = await ((ApplicationDbContext)_context).Database.BeginTransactionAsync(cancellationToken);

        try
        {
            ApplyRequestToCustomer(customer, request);
            customer.MartialStatusId = request.MartialStatusId ?? customer.MartialStatusId;
            customer.IntakeStatus = IntakeStatusDraft;
            customer.UpdatedAt = DateTime.Now;
            customer.RowVersion += 1;

            await ReplaceChildRecordsAsync(customer.Id, request, accountId, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Ok(customer.RowVersion);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Will intake update failed for intake {IntakeId}; transaction will be rolled back", intakeId);
            await transaction.RollbackAsync(CancellationToken.None);
            return ApiResponseHandler.ServerError("Unable to update will intake. Please retry using the request ID if the problem continues.", HttpContext.TraceIdentifier);
        }
    }

    [HttpPost(EndpointProvider.WillIntake.ValidateForReview)]
    public async Task<IActionResult> ValidateForReview(int intakeId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(intakeId, cancellationToken))
        {
            return Forbid();
        }

        var customer = await LoadCustomerAsync(intakeId, cancellationToken);
        if (customer is null)
        {
            return NotFound();
        }

        var snapshot = BuildValidationSnapshot(customer);
        var errors = WillIntakeValidator.ValidateForSubmission(snapshot);

        if (errors.Count == 0 && customer.IntakeStatus == IntakeStatusDraft)
        {
            customer.IntakeStatus = IntakeStatusReadyForReview;
            customer.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Ok(new { IsValid = errors.Count == 0, Errors = errors });
    }

    [HttpPost(EndpointProvider.WillIntake.Submit)]
    public async Task<IActionResult> Submit(int intakeId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(intakeId, cancellationToken))
        {
            return Forbid();
        }

        var customer = await LoadCustomerAsync(intakeId, cancellationToken);
        if (customer is null)
        {
            return NotFound();
        }

        if (customer.IntakeStatus == IntakeStatusSubmitted)
        {
            return ApiResponseHandler.BadRequest("This will intake has already been submitted.");
        }

        var snapshot = BuildValidationSnapshot(customer);
        var errors = WillIntakeValidator.ValidateForSubmission(snapshot);

        if (errors.Count > 0)
        {
            return ApiResponseHandler.BadRequest(errors.ToArray());
        }

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        try
        {
            customer.IntakeStatus = IntakeStatusSubmitted;
            customer.SubmittedAt = DateTime.Now;
            customer.SubmittedBy = accountId;
            customer.UpdatedAt = DateTime.Now;
            customer.RowVersion += 1;

            await _context.SaveChangesAsync(cancellationToken);

            return Ok(BuildResponse(customer));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Will intake submission failed for intake {IntakeId}", intakeId);
            return ApiResponseHandler.ServerError("Unable to submit will intake. Please retry using the request ID if the problem continues.", HttpContext.TraceIdentifier);
        }
    }

    [HttpPost(EndpointProvider.WillIntake.Reopen)]
    public async Task<IActionResult> Reopen(int intakeId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(intakeId, cancellationToken))
        {
            return Forbid();
        }

        var customer = await _context.Customer.FirstOrDefaultAsync(c => c.Id == intakeId && c.Active, cancellationToken);
        if (customer is null)
        {
            return NotFound();
        }

        if (customer.IntakeStatus != IntakeStatusSubmitted)
        {
            return ApiResponseHandler.BadRequest("Only submitted will intakes can be reopened.");
        }

        customer.IntakeStatus = IntakeStatusDraft;
        customer.SubmittedAt = null;
        customer.SubmittedBy = null;
        customer.UpdatedAt = DateTime.Now;
        customer.RowVersion += 1;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(customer.RowVersion);
    }

    private async Task<(bool IsValid, string Error)> LookupsAreValidAsync(WillIntakeCreateRequest request, CancellationToken cancellationToken)
    {
        if (request.CountryId > 0 && !await _context.Country.AnyAsync(c => c.Id == request.CountryId, cancellationToken))
        {
            return (false, "CountryId is not configured for this environment.");
        }

        if (request.MartialStatusId is > 0 && !await _context.MartialStatus.AnyAsync(c => c.Id == request.MartialStatusId, cancellationToken))
        {
            return (false, "MartialStatusId is not configured for this environment.");
        }

        return (true, string.Empty);
    }

    private static void ApplyRequestToCustomer(Customer customer, WillIntakeCreateRequest request)
    {
        customer.Title = request.Title;
        customer.Initial = request.Initial;
        customer.FirstName = request.FirstName;
        customer.LastName = request.LastName;
        customer.MaidenName = request.MaidenName;
        customer.IDNumber = request.IDNumber;
        customer.ContactNumber = request.ContactNumber;
        customer.Email = request.Email;
        customer.CountryId = request.CountryId > 0 ? request.CountryId : customer.CountryId;
        customer.DateOfBirth = request.DateOfBirth ?? customer.DateOfBirth;
        customer.Language = request.Language;
        customer.IsSmoker = request.IsSmoker;
        customer.HighestEducation = request.HighestEducation;
        customer.Occupation = request.Occupation;
        customer.MonthlyIncome = request.MonthlyIncome;
        customer.RegisteredDonor = request.RegisteredDonor ?? customer.RegisteredDonor;
        customer.WillDonate = request.WillDonate ?? customer.WillDonate;
        customer.ElevateExecutorNominated = request.ElevateExecutorNominated;
        customer.OtherExecutorNominated = request.OtherExecutorNominated;
        customer.OtherExecutorName = request.OtherExecutorName;
        customer.OtherExecutorRelationship = request.OtherExecutorRelationship;
    }

    private async Task UpsertChildRecordsAsync(int customerId, WillIntakeCreateRequest request, string accountId, CancellationToken cancellationToken)
    {
        if (request.NextOfKin is not null)
        {
            _context.NextOfKin.Add(new NextOfKin
            {
                CustomerId = customerId,
                Name = request.NextOfKin.Name,
                CellNumber = request.NextOfKin.CellNumber,
                EmailAddress = request.NextOfKin.EmailAddress,
                Relationship = request.NextOfKin.Relationship
            });
        }

        if (request.Wishes is not null)
        {
            _context.CustomerWishes.Add(new CustomerWishes
            {
                CustomerId = customerId,
                FuneralMethod = request.Wishes.FuneralMethod,
                LivingWill = request.Wishes.LivingWill,
                Memorial = request.Wishes.Memorial
            });
        }

        await AddFamilyRelationsAsync(customerId, request, accountId, cancellationToken);
    }

    private async Task ReplaceChildRecordsAsync(int customerId, WillIntakeCreateRequest request, string accountId, CancellationToken cancellationToken)
    {
        var existingNextOfKin = await _context.NextOfKin.FirstOrDefaultAsync(n => n.CustomerId == customerId, cancellationToken);
        if (request.NextOfKin is null)
        {
            if (existingNextOfKin is not null) _context.NextOfKin.Remove(existingNextOfKin);
        }
        else if (existingNextOfKin is null)
        {
            _context.NextOfKin.Add(new NextOfKin
            {
                CustomerId = customerId,
                Name = request.NextOfKin.Name,
                CellNumber = request.NextOfKin.CellNumber,
                EmailAddress = request.NextOfKin.EmailAddress,
                Relationship = request.NextOfKin.Relationship
            });
        }
        else
        {
            existingNextOfKin.Name = request.NextOfKin.Name;
            existingNextOfKin.CellNumber = request.NextOfKin.CellNumber;
            existingNextOfKin.EmailAddress = request.NextOfKin.EmailAddress;
            existingNextOfKin.Relationship = request.NextOfKin.Relationship;
        }

        var existingWishes = await _context.CustomerWishes.FirstOrDefaultAsync(w => w.CustomerId == customerId, cancellationToken);
        if (request.Wishes is null)
        {
            if (existingWishes is not null) _context.CustomerWishes.Remove(existingWishes);
        }
        else if (existingWishes is null)
        {
            _context.CustomerWishes.Add(new CustomerWishes
            {
                CustomerId = customerId,
                FuneralMethod = request.Wishes.FuneralMethod,
                LivingWill = request.Wishes.LivingWill,
                Memorial = request.Wishes.Memorial
            });
        }
        else
        {
            existingWishes.FuneralMethod = request.Wishes.FuneralMethod;
            existingWishes.LivingWill = request.Wishes.LivingWill;
            existingWishes.Memorial = request.Wishes.Memorial;
        }

        // Replace spouse/child relations entirely: remove existing links for these two relation
        // types then add fresh rows for whatever was supplied in this request.
        var existingLinks = await _context.CustomerRelation
            .Where(cr => cr.CustomerId == customerId
                && (cr.Relation.RelationTypeId == SpouseRelationTypeId || cr.Relation.RelationTypeId == ChildRelationTypeId))
            .Include(cr => cr.Relation)
            .ToListAsync(cancellationToken);

        foreach (var link in existingLinks)
        {
            _context.CustomerRelation.Remove(link);
            _context.Relation.Remove(link.Relation);
        }

        await AddFamilyRelationsAsync(customerId, request, accountId, cancellationToken);
    }

    private async Task AddFamilyRelationsAsync(int customerId, WillIntakeCreateRequest request, string accountId, CancellationToken cancellationToken)
    {
        if (request.Spouse is not null)
        {
            var spouseRelation = new Relation
            {
                RelationTypeId = SpouseRelationTypeId,
                Title = request.Spouse.Title,
                Initial = request.Spouse.Initial,
                FirstName = request.Spouse.FirstName,
                LastName = request.Spouse.LastName,
                MaidenName = request.Spouse.MaidenName,
                DateOfBirth = request.Spouse.DateOfBirth,
                IDNumber = request.Spouse.IDNumber,
                ContactNumber = request.Spouse.ContactNumber,
                Email = request.Spouse.Email,
                DateCreated = DateTime.Now,
                CreatedBy = accountId
            };

            _context.Relation.Add(spouseRelation);
            await _context.SaveChangesAsync(cancellationToken);

            _context.CustomerRelation.Add(new CustomerRelation { CustomerId = customerId, RelationId = spouseRelation.Id });
        }

        foreach (var child in request.Children)
        {
            var childRelation = new Relation
            {
                RelationTypeId = ChildRelationTypeId,
                Title = child.Title,
                Initial = child.Initial,
                FirstName = child.FirstName,
                LastName = child.LastName,
                MaidenName = child.MaidenName,
                DateOfBirth = child.DateOfBirth,
                DateCreated = DateTime.Now,
                CreatedBy = accountId
            };

            _context.Relation.Add(childRelation);
            await _context.SaveChangesAsync(cancellationToken);

            _context.CustomerRelation.Add(new CustomerRelation { CustomerId = customerId, RelationId = childRelation.Id });
        }
    }

    private Task<Customer?> LoadCustomerAsync(int intakeId, CancellationToken cancellationToken)
        => _context.Customer
            .Include(c => c.CountryOfOrigin)
            .Include(c => c.MaritalStatus)
            .Include(c => c.NextOfKin)
            .Include(c => c.CustomerWishes)
            .Include(c => c.CustomerRelations)
                .ThenInclude(cr => cr.Relation)
                    .ThenInclude(r => r.RelationType)
            .FirstOrDefaultAsync(c => c.Id == intakeId && c.Active, cancellationToken);

    private static WillIntakeCreateRequest BuildValidationSnapshot(Customer customer)
    {
        var spouseRelation = customer.CustomerRelations
            .Select(cr => cr.Relation)
            .FirstOrDefault(r => r.RelationTypeId == SpouseRelationTypeId);

        var childRelations = customer.CustomerRelations
            .Select(cr => cr.Relation)
            .Where(r => r.RelationTypeId == ChildRelationTypeId)
            .ToList();

        return new WillIntakeCreateRequest
        {
            Title = customer.Title,
            Initial = customer.Initial,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            MaidenName = customer.MaidenName,
            IDNumber = customer.IDNumber,
            ContactNumber = customer.ContactNumber,
            Email = customer.Email,
            CountryId = customer.CountryId ?? 0,
            DateOfBirth = customer.DateOfBirth,
            Language = customer.Language,
            MartialStatusId = customer.MartialStatusId,
            IsSmoker = customer.IsSmoker,
            HighestEducation = customer.HighestEducation,
            Occupation = customer.Occupation,
            MonthlyIncome = customer.MonthlyIncome,
            NextOfKin = customer.NextOfKin is null
                ? null
                : new NextOfKinRequest
                {
                    Name = customer.NextOfKin.Name,
                    CellNumber = customer.NextOfKin.CellNumber,
                    EmailAddress = customer.NextOfKin.EmailAddress,
                    Relationship = customer.NextOfKin.Relationship
                },
            Wishes = customer.CustomerWishes is null
                ? null
                : new CustomerWishesRequest
                {
                    FuneralMethod = customer.CustomerWishes.FuneralMethod,
                    LivingWill = customer.CustomerWishes.LivingWill,
                    Memorial = customer.CustomerWishes.Memorial
                },
            RegisteredDonor = customer.RegisteredDonor,
            WillDonate = customer.WillDonate,
            ElevateExecutorNominated = customer.ElevateExecutorNominated,
            OtherExecutorNominated = customer.OtherExecutorNominated,
            OtherExecutorName = customer.OtherExecutorName,
            OtherExecutorRelationship = customer.OtherExecutorRelationship,
            Spouse = spouseRelation is null
                ? null
                : new SpouseRequest
                {
                    IDNumber = spouseRelation.IDNumber,
                    DateOfBirth = spouseRelation.DateOfBirth,
                    Title = spouseRelation.Title,
                    Initial = spouseRelation.Initial,
                    FirstName = spouseRelation.FirstName,
                    LastName = spouseRelation.LastName,
                    MaidenName = spouseRelation.MaidenName,
                    ContactNumber = spouseRelation.ContactNumber,
                    Email = spouseRelation.Email
                },
            Children = childRelations.Select(r => new ChildRequest
            {
                DateOfBirth = r.DateOfBirth,
                Title = r.Title,
                Initial = r.Initial,
                FirstName = r.FirstName,
                LastName = r.LastName,
                MaidenName = r.MaidenName
            }).ToList()
        };
    }

    private static WillIntakeResponse BuildResponse(Customer customer)
    {
        var spouseRelation = customer.CustomerRelations
            .Select(cr => cr.Relation)
            .FirstOrDefault(r => r.RelationTypeId == SpouseRelationTypeId);

        var childRelations = customer.CustomerRelations
            .Select(cr => cr.Relation)
            .Where(r => r.RelationTypeId == ChildRelationTypeId)
            .ToList();

        return new WillIntakeResponse
        {
            Id = customer.Id,
            IntakeStatus = customer.IntakeStatus,
            Title = customer.Title,
            Initial = customer.Initial,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            MaidenName = customer.MaidenName,
            IDNumber = customer.IDNumber,
            ContactNumber = customer.ContactNumber,
            Email = customer.Email,
            CountryId = customer.CountryId ?? 0,
            Country = customer.CountryOfOrigin?.Description ?? string.Empty,
            DateOfBirth = customer.DateOfBirth,
            Language = customer.Language,
            MartialStatusId = customer.MartialStatusId,
            MaritalStatus = customer.MaritalStatus?.Description ?? string.Empty,
            IsSmoker = customer.IsSmoker,
            HighestEducation = customer.HighestEducation,
            Occupation = customer.Occupation,
            MonthlyIncome = customer.MonthlyIncome,
            NextOfKin = customer.NextOfKin is null
                ? null
                : new NextOfKinResponse
                {
                    Id = customer.NextOfKin.Id,
                    Name = customer.NextOfKin.Name,
                    CellNumber = customer.NextOfKin.CellNumber,
                    EmailAddress = customer.NextOfKin.EmailAddress,
                    Relationship = customer.NextOfKin.Relationship
                },
            Spouse = spouseRelation is null
                ? null
                : new SpouseResponse
                {
                    RelationId = spouseRelation.Id,
                    IDNumber = spouseRelation.IDNumber,
                    DateOfBirth = spouseRelation.DateOfBirth,
                    Title = spouseRelation.Title,
                    Initial = spouseRelation.Initial,
                    FirstName = spouseRelation.FirstName,
                    LastName = spouseRelation.LastName,
                    MaidenName = spouseRelation.MaidenName,
                    ContactNumber = spouseRelation.ContactNumber,
                    Email = spouseRelation.Email
                },
            Children = childRelations.Select(r => new ChildResponse
            {
                RelationId = r.Id,
                DateOfBirth = r.DateOfBirth,
                Title = r.Title,
                Initial = r.Initial,
                FirstName = r.FirstName,
                LastName = r.LastName,
                MaidenName = r.MaidenName
            }).ToList(),
            Wishes = customer.CustomerWishes is null
                ? null
                : new CustomerWishesResponse
                {
                    FuneralMethod = customer.CustomerWishes.FuneralMethod,
                    LivingWill = customer.CustomerWishes.LivingWill,
                    Memorial = customer.CustomerWishes.Memorial
                },
            RegisteredDonor = customer.RegisteredDonor,
            WillDonate = customer.WillDonate,
            ElevateExecutorNominated = customer.ElevateExecutorNominated,
            OtherExecutorNominated = customer.OtherExecutorNominated,
            OtherExecutorName = customer.OtherExecutorName,
            OtherExecutorRelationship = customer.OtherExecutorRelationship,
            DateCreated = customer.DateCreated,
            UpdatedAt = customer.UpdatedAt,
            SubmittedAt = customer.SubmittedAt,
            RowVersion = customer.RowVersion
        };
    }
}
