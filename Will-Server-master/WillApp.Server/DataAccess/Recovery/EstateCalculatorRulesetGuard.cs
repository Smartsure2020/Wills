using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;

namespace WillApp.Server.DataAccess.Recovery;

// Gate 5B2C rule: an EstateCalculatorRuleset (code, version) row is immutable once seeded -- no
// admin endpoint mutates a ruleset's tariffs/plans/conveyance bands in this gate. Mirrors
// ChecklistTemplateGuard from Gate 5B2B. Any future workbook correction inserts a new version
// row; this guard defends against a code path attempting to edit an existing one in place.
public static class EstateCalculatorRulesetGuard
{
    public static Task<bool> HasBeenUsedAsync(
        ApplicationDbContext context,
        int rulesetId,
        CancellationToken cancellationToken = default)
    {
        if (rulesetId <= 0)
        {
            return Task.FromResult(false);
        }

        return context.EstateCalculationSnapshot
            .AnyAsync(s => s.RulesetId == rulesetId, cancellationToken);
    }

    public static async Task ThrowIfUsedAsync(
        ApplicationDbContext context,
        int rulesetId,
        CancellationToken cancellationToken = default)
    {
        if (await HasBeenUsedAsync(context, rulesetId, cancellationToken))
        {
            throw new InvalidOperationException(
                $"EstateCalculatorRuleset {rulesetId} has already been used by a saved calculation and cannot be mutated. "
                + "Insert a new ruleset version instead.");
        }
    }
}
