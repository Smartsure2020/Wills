using Microsoft.AspNetCore.Authorization;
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

namespace WillApp.Server.Controllers.EstateMatters;

[Authorize]
[ApiController]
[Route(RouteProvider.EstateMatter)]
public sealed class EstateMatterController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRecordAuthorizationService _recordAuthorization;
    private readonly ILogger<EstateMatterController> _logger;

    public EstateMatterController(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IRecordAuthorizationService recordAuthorization,
        ILogger<EstateMatterController> logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _recordAuthorization = recordAuthorization;
        _logger = logger;
    }

    [HttpPost(EndpointProvider.EstateMatter.Create)]
    public async Task<IActionResult> Create(EstateMatterCreateRequest request, CancellationToken cancellationToken)
    {
        if (request.CustomerId <= 0)
        {
            return ApiResponseHandler.BadRequest("CustomerId is required.");
        }

        if (!await _recordAuthorization.CanAccessCustomerAsync(request.CustomerId, cancellationToken))
        {
            return Forbid();
        }

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        var activeTemplate = await _context.ChecklistTemplate
            .Where(t => t.Code == DataAccess.Recovery.ExecutorChecklistTemplateV1Catalog.TemplateCode && t.RetiredAt == null)
            .OrderByDescending(t => t.Version)
            .FirstOrDefaultAsync(cancellationToken);

        if (activeTemplate is null)
        {
            return ApiResponseHandler.ServerError("No active executor checklist template is configured for this environment.");
        }

        if (!request.ConfirmDuplicate)
        {
            var existingOpenMatter = await _context.EstateMatter
                .Where(m => m.CustomerId == request.CustomerId && m.Status == (int)EstateMatterStatus.Open)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingOpenMatter is not null)
            {
                return Conflict(new ApiErrorMessage(409,
                    [$"An open Estate Matter (#{existingOpenMatter.Id}) already exists for this customer. Resubmit with ConfirmDuplicate to create another."]));
            }
        }

        await using var transaction = await ((ApplicationDbContext)_context).Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var matter = new EstateMatter
            {
                CustomerId = request.CustomerId,
                MatterReference = request.MatterReference,
                Status = (int)EstateMatterStatus.Open,
                OpenedDate = DateTime.UtcNow,
                CreatedBy = accountId,
                DateCreated = DateTime.UtcNow,
                RowVersion = 1
            };

            _context.EstateMatter.Add(matter);
            await _context.SaveChangesAsync(cancellationToken);

            var instance = new ChecklistInstance
            {
                EstateMatterId = matter.Id,
                TemplateId = activeTemplate.Id,
                CreatedBy = accountId,
                DateCreated = DateTime.UtcNow
            };

            _context.ChecklistInstance.Add(instance);
            await _context.SaveChangesAsync(cancellationToken);

            var templateItems = await _context.ChecklistTemplateItem
                .Where(i => i.TemplateId == activeTemplate.Id && i.Active)
                .OrderBy(i => i.SequenceNumber)
                .ToListAsync(cancellationToken);

            foreach (var templateItem in templateItems)
            {
                _context.ChecklistInstanceItem.Add(new ChecklistInstanceItem
                {
                    ChecklistInstanceId = instance.Id,
                    TemplateItemId = templateItem.Id,
                    Status = (int)ChecklistItemStatus.ToDo,
                    RowVersion = 1
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Ok(matter.Id);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Estate Matter creation failed for customer {CustomerId}; transaction will be rolled back", request.CustomerId);
            await transaction.RollbackAsync(CancellationToken.None);
            return ApiResponseHandler.ServerError("Unable to create Estate Matter. Please retry using the request ID if the problem continues.", HttpContext.TraceIdentifier);
        }
    }

    [HttpGet(EndpointProvider.EstateMatter.Get)]
    public async Task<IActionResult> Get(int estateMatterId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessEstateMatterAsync(estateMatterId, cancellationToken))
        {
            return Forbid();
        }

        var matter = await LoadMatterAsync(estateMatterId, cancellationToken);
        if (matter is null)
        {
            return NotFound();
        }

        var accountIds = CollectAccountIds(matter);
        var accountNames = await ResolveAccountNamesAsync(accountIds, cancellationToken);

        return Ok(BuildResponse(matter, accountNames));
    }

    [HttpGet(EndpointProvider.EstateMatter.List)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        var canManageAll = await _recordAuthorization.CanManageAllAsync(cancellationToken);

        var query = _context.EstateMatter
            .Include(m => m.Customer)
            .Include(m => m.ChecklistInstances)
                .ThenInclude(i => i.Items)
            .AsQueryable();

        if (!canManageAll)
        {
            query = query.Where(m => m.AssignedOwner == accountId
                || m.CreatedBy == accountId
                || m.Customer.AssignedTo == accountId
                || m.Customer.CreatedBy == accountId);
        }

        var matters = await query.OrderByDescending(m => m.DateCreated).ToListAsync(cancellationToken);

        var accountIds = matters
            .SelectMany(m => new[] { m.AssignedOwner })
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id!)
            .Distinct()
            .ToList();

        var accountNames = await ResolveAccountNamesAsync(accountIds, cancellationToken);

        var results = matters.Select(m =>
        {
            var latestInstance = m.ChecklistInstances.OrderByDescending(i => i.Id).FirstOrDefault();
            var itemStatuses = latestInstance?.Items.Select(i => i.Status).ToList() ?? [];
            var progress = ChecklistProgressCalculator.Calculate(itemStatuses);
            var lastMovement = latestInstance?.Items
                .Where(i => i.StatusDate is not null)
                .OrderByDescending(i => i.StatusDate)
                .Select(i => i.StatusDate)
                .FirstOrDefault();

            return new EstateMatterListItem
            {
                Id = m.Id,
                MatterReference = m.MatterReference,
                CustomerId = m.CustomerId,
                Customer = $"{m.Customer.FirstName} {m.Customer.LastName}".Trim(),
                AssignedOwner = m.AssignedOwner,
                AssignedOwnerName = m.AssignedOwner is not null ? accountNames.GetValueOrDefault(m.AssignedOwner) : null,
                Status = m.Status,
                StatusText = StatusText((EstateMatterStatus)m.Status),
                ApplicableCompletionPercent = progress.ApplicableCompletionPercent,
                OpenedDate = m.OpenedDate,
                LastMovementAt = lastMovement
            };
        }).ToList();

        return Ok(results);
    }

    [HttpPost(EndpointProvider.EstateMatter.AssignOwner)]
    public async Task<IActionResult> AssignOwner(EstateMatterAssignRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.OwnerAccountId))
        {
            return ApiResponseHandler.BadRequest("OwnerAccountId is required.");
        }

        // Assignment changes require a privileged (manage-all) role -- TASK 8.
        if (!await _recordAuthorization.CanManageAllAsync(cancellationToken))
        {
            return Forbid();
        }

        var matter = await _context.EstateMatter.FirstOrDefaultAsync(m => m.Id == request.EstateMatterId, cancellationToken);
        if (matter is null)
        {
            return NotFound();
        }

        if (matter.RowVersion != request.RowVersion)
        {
            return Conflict(new ApiErrorMessage(409, ["This Estate Matter was modified by another request. Reload and try again."]));
        }

        matter.AssignedOwner = request.OwnerAccountId;
        matter.UpdatedAt = DateTime.UtcNow;
        matter.RowVersion += 1;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(matter.RowVersion);
    }

    [HttpPost(EndpointProvider.EstateMatter.Close)]
    public async Task<IActionResult> Close(EstateMatterCloseRequest request, CancellationToken cancellationToken)
        => await SetMatterStatusAsync(request, EstateMatterStatus.Closed, cancellationToken);

    [HttpPost(EndpointProvider.EstateMatter.Reopen)]
    public async Task<IActionResult> Reopen(EstateMatterCloseRequest request, CancellationToken cancellationToken)
        => await SetMatterStatusAsync(request, EstateMatterStatus.Open, cancellationToken);

    private async Task<IActionResult> SetMatterStatusAsync(EstateMatterCloseRequest request, EstateMatterStatus targetStatus, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessEstateMatterAsync(request.EstateMatterId, cancellationToken))
        {
            return Forbid();
        }

        var matter = await _context.EstateMatter.FirstOrDefaultAsync(m => m.Id == request.EstateMatterId, cancellationToken);
        if (matter is null)
        {
            return NotFound();
        }

        if (matter.RowVersion != request.RowVersion)
        {
            return Conflict(new ApiErrorMessage(409, ["This Estate Matter was modified by another request. Reload and try again."]));
        }

        matter.Status = (int)targetStatus;
        matter.ClosedDate = targetStatus == EstateMatterStatus.Closed ? DateTime.UtcNow : null;
        matter.UpdatedAt = DateTime.UtcNow;
        matter.RowVersion += 1;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(matter.RowVersion);
    }

    [HttpPost(EndpointProvider.EstateMatter.TransitionItem)]
    public async Task<IActionResult> TransitionItem(ChecklistItemTransitionRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessChecklistItemAsync(request.ChecklistInstanceItemId, cancellationToken))
        {
            return Forbid();
        }

        var validationErrors = ChecklistTransitionValidator.Validate(request.Status, request.NotApplicableReason);
        if (validationErrors.Count > 0)
        {
            return ApiResponseHandler.BadRequest(validationErrors.ToArray());
        }

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        var item = await _context.ChecklistInstanceItem
            .FirstOrDefaultAsync(i => i.Id == request.ChecklistInstanceItemId, cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        if (item.RowVersion != request.RowVersion)
        {
            return Conflict(new ApiErrorMessage(409, ["This checklist item was modified by another request. Reload and try again."]));
        }

        await using var transaction = await ((ApplicationDbContext)_context).Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var previousStatus = item.Status;
            var effectiveDate = request.EffectiveDate ?? DateTime.UtcNow;

            item.Status = request.Status;
            item.StatusDate = effectiveDate;
            // The actor is always the authenticated account, never a client-supplied display name.
            item.ActorAccountId = accountId;
            item.Notes = request.Notes;
            item.NotApplicableReason = request.Status == (int)ChecklistItemStatus.NotApplicable
                ? request.NotApplicableReason
                : null;
            item.CompletedAt = ChecklistTransitionValidator.ShouldStampCompletedAt(request.Status)
                ? effectiveDate
                : null;

            if (request.AssignedTo is not null)
            {
                item.AssignedTo = string.IsNullOrWhiteSpace(request.AssignedTo) ? null : request.AssignedTo;
            }

            item.RowVersion += 1;

            _context.ChecklistItemHistory.Add(new ChecklistItemHistory
            {
                ChecklistInstanceItemId = item.Id,
                PreviousStatus = previousStatus,
                NewStatus = request.Status,
                ActorAccountId = accountId,
                OccurredAt = DateTime.UtcNow,
                Notes = request.Notes,
                CorrelationId = HttpContext.TraceIdentifier
            });

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Ok(item.RowVersion);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Checklist item transition failed for item {ItemId}; transaction will be rolled back", request.ChecklistInstanceItemId);
            await transaction.RollbackAsync(CancellationToken.None);
            return ApiResponseHandler.ServerError("Unable to update checklist item. Please retry using the request ID if the problem continues.", HttpContext.TraceIdentifier);
        }
    }

    [HttpGet(EndpointProvider.EstateMatter.ItemHistory)]
    public async Task<IActionResult> ItemHistory(int checklistInstanceItemId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessChecklistItemAsync(checklistInstanceItemId, cancellationToken))
        {
            return Forbid();
        }

        var history = await _context.ChecklistItemHistory
            .Where(h => h.ChecklistInstanceItemId == checklistInstanceItemId)
            .OrderByDescending(h => h.OccurredAt)
            .ToListAsync(cancellationToken);

        var accountIds = history.Select(h => h.ActorAccountId).Distinct().ToList();
        var accountNames = await ResolveAccountNamesAsync(accountIds, cancellationToken);

        var results = history.Select(h => new ChecklistItemHistoryResponse
        {
            Id = h.Id,
            PreviousStatus = h.PreviousStatus,
            PreviousStatusText = h.PreviousStatus is null ? null : StatusText((ChecklistItemStatus)h.PreviousStatus.Value),
            NewStatus = h.NewStatus,
            NewStatusText = StatusText((ChecklistItemStatus)h.NewStatus),
            ActorAccountId = h.ActorAccountId,
            ActorDisplayName = accountNames.GetValueOrDefault(h.ActorAccountId, h.ActorAccountId),
            OccurredAt = h.OccurredAt,
            Notes = h.Notes
        }).ToList();

        return Ok(results);
    }

    [HttpPost(EndpointProvider.EstateMatter.LinkDocument)]
    public async Task<IActionResult> LinkDocument(LinkChecklistDocumentRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessChecklistItemAsync(request.ChecklistInstanceItemId, cancellationToken))
        {
            return Forbid();
        }

        if (!await _recordAuthorization.CanAccessDocumentAsync(request.DocumentId, cancellationToken))
        {
            return Forbid();
        }

        var item = await _context.ChecklistInstanceItem
            .Include(i => i.ChecklistInstance)
                .ThenInclude(ci => ci.EstateMatter)
            .FirstOrDefaultAsync(i => i.Id == request.ChecklistInstanceItemId, cancellationToken);

        var document = await _context.Document
            .FirstOrDefaultAsync(d => d.Id == request.DocumentId && d.Active, cancellationToken);

        if (item is null || document is null || document.CustomerId != item.ChecklistInstance.EstateMatter.CustomerId)
        {
            return ApiResponseHandler.BadRequest("Document does not belong to this Estate Matter's customer.");
        }

        var alreadyLinked = await _context.ChecklistItemDocument
            .AnyAsync(l => l.ChecklistInstanceItemId == request.ChecklistInstanceItemId && l.DocumentId == request.DocumentId, cancellationToken);

        if (!alreadyLinked)
        {
            _context.ChecklistItemDocument.Add(new ChecklistItemDocument
            {
                ChecklistInstanceItemId = request.ChecklistInstanceItemId,
                DocumentId = request.DocumentId
            });

            await _context.SaveChangesAsync(cancellationToken);
        }

        return Ok("Document linked");
    }

    private Task<EstateMatter?> LoadMatterAsync(int estateMatterId, CancellationToken cancellationToken)
        => _context.EstateMatter
            .Include(m => m.Customer)
            .Include(m => m.ChecklistInstances)
                .ThenInclude(i => i.Template)
            .Include(m => m.ChecklistInstances)
                .ThenInclude(i => i.Items)
                    .ThenInclude(item => item.TemplateItem)
            .FirstOrDefaultAsync(m => m.Id == estateMatterId, cancellationToken);

    private static List<string> CollectAccountIds(EstateMatter matter)
    {
        var ids = new List<string>();
        if (matter.AssignedOwner is not null) ids.Add(matter.AssignedOwner);

        var latestInstance = matter.ChecklistInstances.OrderByDescending(i => i.Id).FirstOrDefault();
        if (latestInstance is not null)
        {
            foreach (var item in latestInstance.Items)
            {
                if (item.AssignedTo is not null) ids.Add(item.AssignedTo);
                if (item.ActorAccountId is not null) ids.Add(item.ActorAccountId);
            }
        }

        return ids.Distinct().ToList();
    }

    private async Task<Dictionary<string, string>> ResolveAccountNamesAsync(IReadOnlyCollection<string> accountIds, CancellationToken cancellationToken)
    {
        if (accountIds.Count == 0)
        {
            return new Dictionary<string, string>();
        }

        return await _context.Account
            .Where(a => accountIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, a => string.IsNullOrWhiteSpace($"{a.FirstName} {a.LastName}".Trim())
                ? a.Email
                : $"{a.FirstName} {a.LastName}".Trim(), cancellationToken);
    }

    private static EstateMatterResponse BuildResponse(EstateMatter matter, IReadOnlyDictionary<string, string> accountNames)
    {
        var latestInstance = matter.ChecklistInstances.OrderByDescending(i => i.Id).FirstOrDefault();
        var orderedItems = latestInstance?.Items.OrderBy(i => i.TemplateItem.SequenceNumber).ToList() ?? [];
        var progress = ChecklistProgressCalculator.Calculate(orderedItems.Select(i => i.Status).ToList());

        return new EstateMatterResponse
        {
            Id = matter.Id,
            CustomerId = matter.CustomerId,
            Customer = $"{matter.Customer.FirstName} {matter.Customer.LastName}".Trim(),
            MatterReference = matter.MatterReference,
            Status = matter.Status,
            StatusText = StatusText((EstateMatterStatus)matter.Status),
            OpenedDate = matter.OpenedDate,
            ClosedDate = matter.ClosedDate,
            AssignedOwner = matter.AssignedOwner,
            AssignedOwnerName = matter.AssignedOwner is not null ? accountNames.GetValueOrDefault(matter.AssignedOwner, matter.AssignedOwner) : null,
            RowVersion = matter.RowVersion,
            ChecklistInstanceId = latestInstance?.Id ?? 0,
            TemplateCode = latestInstance?.Template.Code ?? string.Empty,
            TemplateVersion = latestInstance?.Template.Version ?? 0,
            Progress = new ChecklistProgressResponse
            {
                ToDoCount = progress.ToDoCount,
                DoneCount = progress.DoneCount,
                NotApplicableCount = progress.NotApplicableCount,
                ApplicableTotal = progress.ApplicableTotal,
                ApplicableCompletionPercent = progress.ApplicableCompletionPercent
            },
            Items = orderedItems.Select(item => new ChecklistItemResponse
            {
                Id = item.Id,
                SequenceNumber = item.TemplateItem.SequenceNumber,
                ActionVerb = item.TemplateItem.ActionVerb,
                Title = item.TemplateItem.Title,
                Note = item.TemplateItem.Note,
                LegalReviewStatus = item.TemplateItem.LegalReviewStatus,
                Status = item.Status,
                StatusText = StatusText((ChecklistItemStatus)item.Status),
                StatusDate = item.StatusDate,
                AssignedTo = item.AssignedTo,
                AssignedToName = item.AssignedTo is not null ? accountNames.GetValueOrDefault(item.AssignedTo, item.AssignedTo) : null,
                ActorAccountId = item.ActorAccountId,
                ActorDisplayName = item.ActorAccountId is not null ? accountNames.GetValueOrDefault(item.ActorAccountId, item.ActorAccountId) : null,
                Notes = item.Notes,
                NotApplicableReason = item.NotApplicableReason,
                CompletedAt = item.CompletedAt,
                RowVersion = item.RowVersion
            }).ToList()
        };
    }

    private static string StatusText(EstateMatterStatus status) => status.ToString();
    // Use the approved display labels ("Not Applicable", "To Do", "Done") rather than the raw
    // enum names ("NotApplicable", "ToDo"). The client currently maps status independently, but
    // any consumer of the API response body (history endpoint, list endpoint, audit consumers)
    // must never see the raw enum name.
    private static string StatusText(ChecklistItemStatus status) => ChecklistItemStatusText.For(status);
}
