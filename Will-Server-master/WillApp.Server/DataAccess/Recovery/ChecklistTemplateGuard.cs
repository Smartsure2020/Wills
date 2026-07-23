using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;

namespace WillApp.Server.DataAccess.Recovery;

// Gate 5B2B rule: a ChecklistTemplate version becomes immutable the moment any ChecklistInstance
// references it. There is no admin endpoint that mutates templates in this gate, so this guard is
// a defensive helper for code paths that later attempt to update template text (e.g. a re-run of
// the recovery bootstrap after the seed wording changed, or an offline template correction). Any
// caller intending to change ChecklistTemplateItem wording MUST consult this guard first; if it
// returns true, the correct action is to insert a new template version, never modify the
// existing rows.
public static class ChecklistTemplateGuard
{
    public static Task<bool> HasBeenInstantiatedAsync(
        ApplicationDbContext context,
        int templateId,
        CancellationToken cancellationToken = default)
    {
        if (templateId <= 0)
        {
            return Task.FromResult(false);
        }

        return context.ChecklistInstance
            .AnyAsync(i => i.TemplateId == templateId, cancellationToken);
    }

    public static async Task ThrowIfInstantiatedAsync(
        ApplicationDbContext context,
        int templateId,
        CancellationToken cancellationToken = default)
    {
        if (await HasBeenInstantiatedAsync(context, templateId, cancellationToken))
        {
            throw new InvalidOperationException(
                $"ChecklistTemplate {templateId} has already been instantiated and cannot be mutated. "
                + "Insert a new template version instead.");
        }
    }
}
