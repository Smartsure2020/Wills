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

            _context.CustomerIntakeHistory.Add(new CustomerIntakeHistory
            {
                CustomerId = customer.Id,
                PreviousStatus = null,
                NewStatus = IntakeStatusDraft,
                ActorAccountId = accountId,
                OccurredAt = customer.DateCreated,
                ChangeSummary = "Draft created."
            });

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
            // Post-submission edits (a reopened intake being edited again) need an audit trail,
            // not just a bumped UpdatedAt -- capture what will change before it's overwritten.
            // Note: customer.SubmittedAt is NOT a reliable signal here -- Reopen() clears it back
            // to null, so by the time an edit after a reopen reaches this action, SubmittedAt is
            // already null again. Whether this record has ever been submitted has to be answered
            // from the append-only history instead, since that's never cleared. Must filter on
            // NewStatus == IntakeStatusSubmitted specifically, not just "any history row exists"
            // -- CreateDraft now also writes a DraftCreated row, so a bare AnyAsync(CustomerId)
            // would treat every pre-submission edit as a post-submission one.
            var hasEverBeenSubmitted = await _context.CustomerIntakeHistory
                .AnyAsync(h => h.CustomerId == customer.Id && h.NewStatus == IntakeStatusSubmitted, cancellationToken);
            var beforeSnapshot = hasEverBeenSubmitted ? CaptureIntakeSnapshot(customer) : null;
            var previousStatus = customer.IntakeStatus;

            ApplyRequestToCustomer(customer, request);
            customer.MartialStatusId = request.MartialStatusId ?? customer.MartialStatusId;
            customer.IntakeStatus = IntakeStatusDraft;
            customer.UpdatedAt = DateTime.Now;
            customer.RowVersion += 1;

            await ReplaceChildRecordsAsync(customer.Id, request, accountId, cancellationToken);

            if (beforeSnapshot is not null)
            {
                var changedFields = DiffIntakeSnapshot(beforeSnapshot, customer);
                _context.CustomerIntakeHistory.Add(new CustomerIntakeHistory
                {
                    CustomerId = customer.Id,
                    PreviousStatus = previousStatus,
                    NewStatus = customer.IntakeStatus,
                    ActorAccountId = accountId,
                    OccurredAt = DateTime.Now,
                    ChangeSummary = changedFields.Count == 0
                        ? "Post-submission edit saved with no field changes detected."
                        : $"Fields changed: {string.Join(", ", changedFields)}."
                });
            }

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
            var accountId = _currentUserService.AccountId;
            if (string.IsNullOrWhiteSpace(accountId))
            {
                return Unauthorized();
            }

            var previousStatus = customer.IntakeStatus;

            customer.IntakeStatus = IntakeStatusReadyForReview;
            customer.UpdatedAt = DateTime.Now;

            _context.CustomerIntakeHistory.Add(new CustomerIntakeHistory
            {
                CustomerId = customer.Id,
                PreviousStatus = previousStatus,
                NewStatus = IntakeStatusReadyForReview,
                ActorAccountId = accountId,
                OccurredAt = customer.UpdatedAt.Value,
                ChangeSummary = "Moved to Ready for Review."
            });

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
            var previousStatus = customer.IntakeStatus;

            // Distinguish the first submission from a resubmission (Submit called again after a
            // Reopen) in the append-only history, per the Gate 5B2AB.2 intake-history lifecycle
            // requirement -- both write a new row here regardless, this only changes the label.
            var hasBeenSubmittedBefore = await _context.CustomerIntakeHistory
                .AnyAsync(h => h.CustomerId == customer.Id && h.NewStatus == IntakeStatusSubmitted, cancellationToken);

            customer.IntakeStatus = IntakeStatusSubmitted;
            customer.SubmittedAt = DateTime.Now;
            customer.SubmittedBy = accountId;
            customer.UpdatedAt = DateTime.Now;
            customer.RowVersion += 1;

            _context.CustomerIntakeHistory.Add(new CustomerIntakeHistory
            {
                CustomerId = customer.Id,
                PreviousStatus = previousStatus,
                NewStatus = IntakeStatusSubmitted,
                ActorAccountId = accountId,
                OccurredAt = customer.SubmittedAt.Value,
                ChangeSummary = hasBeenSubmittedBefore ? "Resubmitted." : "Submitted."
            });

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

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        var previousStatus = customer.IntakeStatus;

        customer.IntakeStatus = IntakeStatusDraft;
        customer.SubmittedAt = null;
        customer.SubmittedBy = null;
        customer.UpdatedAt = DateTime.Now;
        customer.RowVersion += 1;

        _context.CustomerIntakeHistory.Add(new CustomerIntakeHistory
        {
            CustomerId = customer.Id,
            PreviousStatus = previousStatus,
            NewStatus = IntakeStatusDraft,
            ActorAccountId = accountId,
            OccurredAt = DateTime.Now,
            ChangeSummary = "Reopened for editing."
        });

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(customer.RowVersion);
    }

    [HttpGet(EndpointProvider.WillIntake.History)]
    public async Task<IActionResult> History(int intakeId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(intakeId, cancellationToken))
        {
            return Forbid();
        }

        var history = await _context.CustomerIntakeHistory
            .Where(h => h.CustomerId == intakeId)
            .OrderByDescending(h => h.OccurredAt)
            .ToListAsync(cancellationToken);

        var accountIds = history.Select(h => h.ActorAccountId).Distinct().ToList();
        var accountNames = await _context.Account
            .Where(a => accountIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, a => $"{a.FirstName} {a.LastName}".Trim(), cancellationToken);

        var results = history.Select(h => new WillIntakeHistoryEntryResponse
        {
            Id = h.Id,
            PreviousStatus = h.PreviousStatus,
            PreviousStatusText = h.PreviousStatus is null ? null : ((IntakeStatus)h.PreviousStatus.Value).ToString(),
            NewStatus = h.NewStatus,
            NewStatusText = ((IntakeStatus)h.NewStatus).ToString(),
            ActorAccountId = h.ActorAccountId,
            ActorDisplayName = accountNames.GetValueOrDefault(h.ActorAccountId, h.ActorAccountId),
            OccurredAt = h.OccurredAt,
            ChangeSummary = h.ChangeSummary
        }).ToList();

        return Ok(results);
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

    // Scalar-field snapshot used to build a change summary for post-submission edits. Deliberately
    // covers the fields ApplyRequestToCustomer can change, not the nested NextOfKin/Wishes/Spouse/
    // Children records -- a named change summary is an approved alternative to a full field-level
    // previous/new value audit trail.
    private sealed record IntakeFieldSnapshot(
        string Title, string Initial, string FirstName, string LastName, string MaidenName,
        string IDNumber, string ContactNumber, string Email, int? CountryId, DateTime DateOfBirth,
        string Language, int? MartialStatusId, bool? IsSmoker, string HighestEducation,
        string Occupation, decimal MonthlyIncome, bool? RegisteredDonor, bool? WillDonate,
        bool? ElevateExecutorNominated, bool? OtherExecutorNominated, string? OtherExecutorName,
        string? OtherExecutorRelationship);

    private static IntakeFieldSnapshot CaptureIntakeSnapshot(Customer customer) => new(
        customer.Title, customer.Initial, customer.FirstName, customer.LastName, customer.MaidenName,
        customer.IDNumber, customer.ContactNumber, customer.Email, customer.CountryId, customer.DateOfBirth,
        customer.Language, customer.MartialStatusId, customer.IsSmoker, customer.HighestEducation,
        customer.Occupation, customer.MonthlyIncome, customer.RegisteredDonor, customer.WillDonate,
        customer.ElevateExecutorNominated, customer.OtherExecutorNominated, customer.OtherExecutorName,
        customer.OtherExecutorRelationship);

    private static List<string> DiffIntakeSnapshot(IntakeFieldSnapshot before, Customer after)
    {
        var changed = new List<string>();
        void Check(string label, object? beforeValue, object? afterValue)
        {
            if (!Equals(beforeValue, afterValue))
            {
                changed.Add(label);
            }
        }

        Check(nameof(Customer.Title), before.Title, after.Title);
        Check(nameof(Customer.Initial), before.Initial, after.Initial);
        Check(nameof(Customer.FirstName), before.FirstName, after.FirstName);
        Check(nameof(Customer.LastName), before.LastName, after.LastName);
        Check(nameof(Customer.MaidenName), before.MaidenName, after.MaidenName);
        Check(nameof(Customer.IDNumber), before.IDNumber, after.IDNumber);
        Check(nameof(Customer.ContactNumber), before.ContactNumber, after.ContactNumber);
        Check(nameof(Customer.Email), before.Email, after.Email);
        Check(nameof(Customer.CountryId), before.CountryId, after.CountryId);
        Check(nameof(Customer.DateOfBirth), before.DateOfBirth, after.DateOfBirth);
        Check(nameof(Customer.Language), before.Language, after.Language);
        Check(nameof(Customer.MartialStatusId), before.MartialStatusId, after.MartialStatusId);
        Check(nameof(Customer.IsSmoker), before.IsSmoker, after.IsSmoker);
        Check(nameof(Customer.HighestEducation), before.HighestEducation, after.HighestEducation);
        Check(nameof(Customer.Occupation), before.Occupation, after.Occupation);
        Check(nameof(Customer.MonthlyIncome), before.MonthlyIncome, after.MonthlyIncome);
        Check(nameof(Customer.RegisteredDonor), before.RegisteredDonor, after.RegisteredDonor);
        Check(nameof(Customer.WillDonate), before.WillDonate, after.WillDonate);
        Check(nameof(Customer.ElevateExecutorNominated), before.ElevateExecutorNominated, after.ElevateExecutorNominated);
        Check(nameof(Customer.OtherExecutorNominated), before.OtherExecutorNominated, after.OtherExecutorNominated);
        Check(nameof(Customer.OtherExecutorName), before.OtherExecutorName, after.OtherExecutorName);
        Check(nameof(Customer.OtherExecutorRelationship), before.OtherExecutorRelationship, after.OtherExecutorRelationship);

        return changed;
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

        // Authoritative on the server: never persist stale name/relationship once the "other
        // executor" nomination is anything but Yes, regardless of what the request body carries.
        // A well-behaved client already clears these before sending, but the server must not
        // depend on that -- a permissive validator alone is not enough to prevent stale data.
        if (request.OtherExecutorNominated == true)
        {
            customer.OtherExecutorName = request.OtherExecutorName;
            customer.OtherExecutorRelationship = request.OtherExecutorRelationship;
        }
        else
        {
            customer.OtherExecutorName = null;
            customer.OtherExecutorRelationship = null;
        }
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
