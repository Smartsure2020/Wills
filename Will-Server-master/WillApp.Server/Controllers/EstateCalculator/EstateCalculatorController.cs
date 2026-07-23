using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.Calculator;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Recovery;
using WillApp.Server.Security;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.EstateCalculator;

// Gate 5B2C. Server-side authoritative estate fees calculator -- the Blazor client is
// presentation only, it never computes a fee itself (Task boundary #4). Calculate() is a pure
// compute endpoint (no persistence, no record authorization beyond being authenticated); Save()
// persists an insert-only snapshot linked to a Customer and/or Estate Matter and requires the
// same record-authorization chain as the rest of the app.
[Authorize]
[ApiController]
[Route(RouteProvider.EstateCalculator)]
public sealed class EstateCalculatorController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRecordAuthorizationService _recordAuthorization;
    private readonly ILogger<EstateCalculatorController> _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public EstateCalculatorController(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IRecordAuthorizationService recordAuthorization,
        ILogger<EstateCalculatorController> logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _recordAuthorization = recordAuthorization;
        _logger = logger;
    }

    [HttpPost(EndpointProvider.EstateCalculator.Calculate)]
    public async Task<IActionResult> Calculate(EstateCalculatorInput input, CancellationToken cancellationToken)
    {
        var ruleset = await EstateCalculatorRulesetLoader.LoadActiveAsync(
            _context, EstateCalculatorRulesetV1Catalog.RulesetCode, cancellationToken);

        if (ruleset is null)
        {
            return ApiResponseHandler.ServerError("No active estate calculator ruleset is configured for this environment.");
        }

        var output = EstateCalculatorEngine.Calculate(input, ruleset);
        return Ok(output);
    }

    [HttpPost(EndpointProvider.EstateCalculator.Save)]
    public async Task<IActionResult> Save(EstateCalculatorSaveRequest request, CancellationToken cancellationToken)
    {
        if (request.CustomerId is null && request.EstateMatterId is null)
        {
            return ApiResponseHandler.BadRequest("Either CustomerId or EstateMatterId is required.");
        }

        if (request.CustomerId is int customerId && !await _recordAuthorization.CanAccessCustomerAsync(customerId, cancellationToken))
        {
            return Forbid();
        }

        if (request.EstateMatterId is int estateMatterId && !await _recordAuthorization.CanAccessEstateMatterAsync(estateMatterId, cancellationToken))
        {
            return Forbid();
        }

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return Unauthorized();
        }

        var ruleset = await _context.EstateCalculatorRuleset
            .Where(r => r.Code == EstateCalculatorRulesetV1Catalog.RulesetCode && r.RetiredAt == null)
            .OrderByDescending(r => r.Version)
            .FirstOrDefaultAsync(cancellationToken);

        if (ruleset is null)
        {
            return ApiResponseHandler.ServerError("No active estate calculator ruleset is configured for this environment.");
        }

        var snapshot = await EstateCalculatorRulesetLoader.LoadByIdAsync(_context, ruleset.Id, cancellationToken);
        if (snapshot is null)
        {
            return ApiResponseHandler.ServerError("Estate calculator ruleset could not be loaded.");
        }

        // Recompute server-side rather than trust a client-supplied output -- the client is
        // presentation only (Task boundary #4).
        var output = EstateCalculatorEngine.Calculate(request.Input, snapshot);

        var record = new EstateCalculationSnapshot
        {
            RulesetId = ruleset.Id,
            CustomerId = request.CustomerId,
            EstateMatterId = request.EstateMatterId,
            // The actor is always the authenticated account, never a client-supplied value.
            CreatedBy = accountId,
            DateCreated = DateTime.UtcNow,
            Label = request.Label,
            InputJson = JsonSerializer.Serialize(request.Input, _jsonOptions),
            OutputJson = JsonSerializer.Serialize(output, _jsonOptions),
            WorkbookSha256 = ruleset.WorkbookSha256
        };

        _context.EstateCalculationSnapshot.Add(record);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok(BuildResponse(record, request.Input, output, ruleset));
    }

    [HttpGet(EndpointProvider.EstateCalculator.Get)]
    public async Task<IActionResult> Get(long snapshotId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessEstateCalculationSnapshotAsync(snapshotId, cancellationToken))
        {
            return Forbid();
        }

        var record = await _context.EstateCalculationSnapshot
            .Include(s => s.Ruleset)
            .FirstOrDefaultAsync(s => s.Id == snapshotId, cancellationToken);

        if (record is null)
        {
            return NotFound();
        }

        var input = JsonSerializer.Deserialize<EstateCalculatorInput>(record.InputJson, _jsonOptions);
        var output = JsonSerializer.Deserialize<EstateCalculatorOutput>(record.OutputJson, _jsonOptions);

        return Ok(BuildResponse(record, input, output, record.Ruleset));
    }

    [HttpGet(EndpointProvider.EstateCalculator.List)]
    public async Task<IActionResult> List(int? customerId, int? estateMatterId, CancellationToken cancellationToken)
    {
        if (customerId is null && estateMatterId is null)
        {
            return ApiResponseHandler.BadRequest("Either customerId or estateMatterId is required.");
        }

        if (customerId is int cid && !await _recordAuthorization.CanAccessCustomerAsync(cid, cancellationToken))
        {
            return Forbid();
        }

        if (estateMatterId is int emid && !await _recordAuthorization.CanAccessEstateMatterAsync(emid, cancellationToken))
        {
            return Forbid();
        }

        var query = _context.EstateCalculationSnapshot.AsQueryable();
        if (customerId is not null) query = query.Where(s => s.CustomerId == customerId);
        if (estateMatterId is not null) query = query.Where(s => s.EstateMatterId == estateMatterId);

        var records = await query.OrderByDescending(s => s.DateCreated).ToListAsync(cancellationToken);

        var results = records.Select(r =>
        {
            var output = JsonSerializer.Deserialize<EstateCalculatorOutput>(r.OutputJson, _jsonOptions);
            return new EstateCalculatorSnapshotListItem
            {
                Id = r.Id,
                CustomerId = r.CustomerId,
                EstateMatterId = r.EstateMatterId,
                CreatedBy = r.CreatedBy,
                DateCreated = r.DateCreated,
                Label = r.Label,
                TotalFees = output?.TotalFees_F63 ?? 0m,
                TotalDisbursements = output?.TotalDisbursements_G63 ?? 0m,
                LifeCoverNeed = output?.LifeCoverNeed_J17 ?? 0m
            };
        }).ToList();

        return Ok(results);
    }

    private static EstateCalculatorSnapshotResponse BuildResponse(
        EstateCalculationSnapshot record,
        EstateCalculatorInput? input,
        EstateCalculatorOutput? output,
        EstateCalculatorRuleset ruleset)
        => new()
        {
            Id = record.Id,
            RulesetId = record.RulesetId,
            RulesetCode = ruleset.Code,
            RulesetVersion = ruleset.Version,
            CustomerId = record.CustomerId,
            EstateMatterId = record.EstateMatterId,
            CreatedBy = record.CreatedBy,
            DateCreated = record.DateCreated,
            Label = record.Label,
            Input = input!,
            Output = output!
        };
}
