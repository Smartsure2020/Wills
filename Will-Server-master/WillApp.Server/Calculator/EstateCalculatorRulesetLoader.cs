using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;

namespace WillApp.Server.Calculator;

// Reconstructs an EstateCalculatorRulesetSnapshot from the database rows
// RecoveryDatabaseBootstrap seeded from EstateCalculatorRulesetV1Catalog. The controller always
// loads through here (never from the static catalog directly) so the calculation is provably
// driven by the versioned, persisted ruleset row -- the same row a saved snapshot references.
public static class EstateCalculatorRulesetLoader
{
    public static async Task<EstateCalculatorRulesetSnapshot?> LoadActiveAsync(
        IApplicationDbContext context, string code, CancellationToken cancellationToken)
    {
        var ruleset = await context.EstateCalculatorRuleset
            .Where(r => r.Code == code && r.RetiredAt == null)
            .OrderByDescending(r => r.Version)
            .FirstOrDefaultAsync(cancellationToken);

        if (ruleset is null) return null;

        return await LoadByIdAsync(context, ruleset.Id, cancellationToken);
    }

    public static async Task<EstateCalculatorRulesetSnapshot?> LoadByIdAsync(
        IApplicationDbContext context, int rulesetId, CancellationToken cancellationToken)
    {
        var ruleset = await context.EstateCalculatorRuleset
            .FirstOrDefaultAsync(r => r.Id == rulesetId, cancellationToken);

        if (ruleset is null) return null;

        var tariffs = await context.EstateCalculatorRulesetTariff
            .Where(t => t.RulesetId == rulesetId)
            .ToListAsync(cancellationToken);

        var plans = await context.EstateCalculatorRulesetPlan
            .Where(p => p.RulesetId == rulesetId)
            .ToListAsync(cancellationToken);

        var bands = await context.EstateCalculatorRulesetConveyanceBand
            .Where(b => b.RulesetId == rulesetId)
            .OrderBy(b => b.BandIndex)
            .ToListAsync(cancellationToken);

        return new EstateCalculatorRulesetSnapshot(
            Code: ruleset.Code,
            Version: ruleset.Version,
            WorkbookSha256: ruleset.WorkbookSha256,
            Tariffs: tariffs.ToDictionary(t => t.Code, t => t.Amount),
            Plans: plans.ToDictionary(p => (PlanCode)p.PlanCode, p => new EstateCalculatorPlanValues(p.Mib, p.Ilb, p.Eop, p.Gap)),
            ConveyanceBands: bands.Select(b => new ConveyanceBand(b.BandIndex, b.LowerBound, b.BaseFee, b.IncrementFee, b.IncrementValue)).ToList(),
            TrustAdminFeePercent: ruleset.TrustAdminFeePercent,
            TrustDiscountRate: ruleset.TrustDiscountRate);
    }
}
