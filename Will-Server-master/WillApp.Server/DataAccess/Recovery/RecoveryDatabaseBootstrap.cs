using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Enums;

namespace WillApp.Server.DataAccess.Recovery;

public static class RecoveryDatabaseBootstrap
{
    public static async Task EnsureCreatedAndSeedAsync(IServiceProvider services, IConfiguration configuration, IHostEnvironment environment)
    {
        using var scope = services.CreateScope();
        var context = (ApplicationDbContext)scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

        await context.Database.EnsureCreatedAsync();
        await ApplyGate5B2AMigrationAsync(context);
        await ApplyGate5B2BMigrationAsync(context);
        await ApplyGate5B2ABMigrationAsync(context);
        await ApplyGate5B2CMigrationAsync(context);
        await SeedTechnicalRowsAsync(context, configuration);
        await SeedChecklistTemplateV1Async(context);
        await SeedChecklistTemplateV2Async(context);
        await SeedEstateCalculatorRulesetV1Async(context);

        if (environment.IsEnvironment("Recovery") && RecoveryDemoLookupCatalog.IsEnabled(configuration))
        {
            await SeedDemoLookupRowsAsync(context);
        }
    }

    /// <summary>
    /// Applies the Gate 5B2A will-intake schema additions (next_of_kin, customer_wishes tables and
    /// new customer/relation columns) to databases that were created before this gate. The script is
    /// additive and idempotent (IF NOT EXISTS / DROP NOT NULL), so it is safe to run against both a
    /// fresh database created moments earlier by EnsureCreatedAsync and an existing production database.
    /// </summary>
    private static async Task ApplyGate5B2AMigrationAsync(ApplicationDbContext context)
    {
        var scriptPath = Path.Combine(AppContext.BaseDirectory, "DataAccess", "Schema", "Migration_Gate5B2A.sql");

        if (!File.Exists(scriptPath))
        {
            // Fall back to the source-tree location for local/dev runs where the file may not have
            // been copied to the output directory yet.
            scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "DataAccess", "Schema", "Migration_Gate5B2A.sql");
        }

        if (!File.Exists(scriptPath))
        {
            return;
        }

        var script = await File.ReadAllTextAsync(scriptPath);

        if (string.IsNullOrWhiteSpace(script))
        {
            return;
        }

        await context.Database.ExecuteSqlRawAsync(script);
    }

    /// <summary>
    /// Applies the Gate 5B2B estate matter / executor checklist schema additions (new tables
    /// only). Additive and idempotent (CREATE TABLE/INDEX IF NOT EXISTS), safe to re-run against
    /// both a fresh database created moments earlier by EnsureCreatedAsync and an existing
    /// production database.
    /// </summary>
    private static async Task ApplyGate5B2BMigrationAsync(ApplicationDbContext context)
    {
        var scriptPath = Path.Combine(AppContext.BaseDirectory, "DataAccess", "Schema", "Migration_Gate5B2B.sql");

        if (!File.Exists(scriptPath))
        {
            scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "DataAccess", "Schema", "Migration_Gate5B2B.sql");
        }

        if (!File.Exists(scriptPath))
        {
            return;
        }

        var script = await File.ReadAllTextAsync(scriptPath);

        if (string.IsNullOrWhiteSpace(script))
        {
            return;
        }

        await context.Database.ExecuteSqlRawAsync(script);
    }

    /// <summary>
    /// Applies the Gate 5B2AB conformance-audit remediation (nullable is_smoker/effective_from,
    /// the customer_intake_history audit-trail table). Additive/relaxing and idempotent, safe to
    /// re-run against both a fresh database and an existing one.
    /// </summary>
    private static async Task ApplyGate5B2ABMigrationAsync(ApplicationDbContext context)
    {
        var scriptPath = Path.Combine(AppContext.BaseDirectory, "DataAccess", "Schema", "Migration_Gate5B2AB.sql");

        if (!File.Exists(scriptPath))
        {
            scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "DataAccess", "Schema", "Migration_Gate5B2AB.sql");
        }

        if (!File.Exists(scriptPath))
        {
            return;
        }

        var script = await File.ReadAllTextAsync(scriptPath);

        if (string.IsNullOrWhiteSpace(script))
        {
            return;
        }

        await context.Database.ExecuteSqlRawAsync(script);
    }

    /// <summary>
    /// Applies the Gate 5B2C estate fees calculator schema additions (ruleset header/tariff/plan/
    /// conveyance-band tables, calculation snapshot table). Additive and idempotent, safe to
    /// re-run against both a fresh database and an existing one.
    /// </summary>
    private static async Task ApplyGate5B2CMigrationAsync(ApplicationDbContext context)
    {
        var scriptPath = Path.Combine(AppContext.BaseDirectory, "DataAccess", "Schema", "Migration_Gate5B2C.sql");

        if (!File.Exists(scriptPath))
        {
            scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "DataAccess", "Schema", "Migration_Gate5B2C.sql");
        }

        if (!File.Exists(scriptPath))
        {
            return;
        }

        var script = await File.ReadAllTextAsync(scriptPath);

        if (string.IsNullOrWhiteSpace(script))
        {
            return;
        }

        await context.Database.ExecuteSqlRawAsync(script);
    }

    /// <summary>
    /// Seeds the approved version-1, 28-step executor checklist template. Guarded on
    /// (code, version) so restarts never duplicate rows; never mutates a template version that
    /// already exists (later corrections require a new version).
    /// </summary>
    private static async Task SeedChecklistTemplateV1Async(ApplicationDbContext context)
    {
        var existingTemplate = await context.ChecklistTemplate.FirstOrDefaultAsync(t =>
            t.Code == ExecutorChecklistTemplateV1Catalog.TemplateCode
            && t.Version == ExecutorChecklistTemplateV1Catalog.TemplateVersion);

        if (existingTemplate is not null)
        {
            return;
        }

        var template = new ChecklistTemplate
        {
            Code = ExecutorChecklistTemplateV1Catalog.TemplateCode,
            Version = ExecutorChecklistTemplateV1Catalog.TemplateVersion,
            Title = ExecutorChecklistTemplateV1Catalog.TemplateTitle,
            // Management did not supply an effective date. Do not invent one from the seed
            // timestamp -- that would falsely imply legal/management approval as of install time.
            EffectiveFrom = null,
            ApprovalStatus = (int)ChecklistTemplateApprovalStatus.ManagementSupplied,
            DateCreated = DateTime.UtcNow,
            CreatedBy = null
        };

        context.ChecklistTemplate.Add(template);
        await context.SaveChangesAsync();

        foreach (var step in ExecutorChecklistTemplateV1Catalog.Steps)
        {
            context.ChecklistTemplateItem.Add(new ChecklistTemplateItem
            {
                TemplateId = template.Id,
                SequenceNumber = step.SequenceNumber,
                ActionVerb = step.ActionVerb,
                Title = step.Title,
                Note = step.Note,
                LegalReviewStatus = (int)ChecklistLegalReviewStatus.ManagementSuppliedUnverified,
                Active = true
            });
        }

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Gate 5B2AB.2: seeds the corrected version-2, 28-step executor checklist template and
    /// retires version 1 so new Estate Matters stop selecting it. Guarded on (code, version), so
    /// restarts never duplicate rows. Never mutates version 1's template or item rows -- at least
    /// one Estate Matter is expected to already reference it, and ChecklistTemplateGuard treats
    /// any instantiated template as immutable. Existing ChecklistInstance rows keep pointing at
    /// version 1's TemplateId and are completely unaffected by this method.
    /// </summary>
    private static async Task SeedChecklistTemplateV2Async(ApplicationDbContext context)
    {
        var existingV2 = await context.ChecklistTemplate.FirstOrDefaultAsync(t =>
            t.Code == ExecutorChecklistTemplateV2Catalog.TemplateCode
            && t.Version == ExecutorChecklistTemplateV2Catalog.TemplateVersion);

        if (existingV2 is not null)
        {
            return;
        }

        var template = new ChecklistTemplate
        {
            Code = ExecutorChecklistTemplateV2Catalog.TemplateCode,
            Version = ExecutorChecklistTemplateV2Catalog.TemplateVersion,
            Title = ExecutorChecklistTemplateV2Catalog.TemplateTitle,
            // Management did not supply an effective date. Do not invent one from the seed
            // timestamp -- that would falsely imply legal/management approval as of install time.
            EffectiveFrom = null,
            ApprovalStatus = (int)ChecklistTemplateApprovalStatus.ManagementSupplied,
            DateCreated = DateTime.UtcNow,
            CreatedBy = null
        };

        context.ChecklistTemplate.Add(template);
        await context.SaveChangesAsync();

        foreach (var step in ExecutorChecklistTemplateV2Catalog.Steps)
        {
            context.ChecklistTemplateItem.Add(new ChecklistTemplateItem
            {
                TemplateId = template.Id,
                SequenceNumber = step.SequenceNumber,
                ActionVerb = step.ActionVerb,
                Title = step.Title,
                Note = step.Note,
                LegalReviewStatus = (int)ChecklistLegalReviewStatus.ManagementSuppliedUnverified,
                Active = true
            });
        }

        await context.SaveChangesAsync();

        // Retire version 1 only now that version 2 exists to replace it, and only on this
        // first-ever creation of version 2 (the early return above makes this idempotent).
        // EstateMatterController.Create already selects the highest-Version, non-retired
        // template, so this is what makes new Estate Matters pick version 2 -- it does not
        // touch version 1's template_item rows, so existing checklist instances are unaffected.
        var v1Template = await context.ChecklistTemplate.FirstOrDefaultAsync(t =>
            t.Code == ExecutorChecklistTemplateV1Catalog.TemplateCode
            && t.Version == ExecutorChecklistTemplateV1Catalog.TemplateVersion);

        if (v1Template is not null && v1Template.RetiredAt is null)
        {
            v1Template.RetiredAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedTechnicalRowsAsync(ApplicationDbContext context, IConfiguration configuration)
    {
        if (!await context.FlowType.AnyAsync(c => c.Id == 1))
        {
            context.FlowType.Add(new FlowType { Id = 1, Description = "Recovery customer setup" });
        }
        if (!await context.AccountType.AnyAsync(c => c.Id == 2))
        {
            context.AccountType.Add(new AccountType { Id = 2, Description = "Administrator" });
        }

        var adminId = configuration["Recovery:AdminAccountId"]
            ?? configuration["WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID"];

        if (string.IsNullOrWhiteSpace(adminId))
        {
            await context.SaveChangesAsync();
            return;
        }

        if (!await context.Account.AnyAsync(c => c.Id == adminId))
        {
            context.Account.Add(new Account
            {
                Id = adminId,
                AccountTypeId = 2,
                Email = configuration["Recovery:AdminEmail"] ?? "juan-paul@recovery.local",
                FirstName = configuration["Recovery:AdminFirstName"] ?? "Juan-Paul",
                LastName = configuration["Recovery:AdminLastName"] ?? "Recovery",
                ContactNumber = configuration["Recovery:AdminContactNumber"] ?? "",
                Active = true,
                ManageAll = true,
                DateCreated = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Seeds the Gate 5B2C workbook-parity ruleset (ESTATE_FEE_V1) from
    /// EstateCalculatorRulesetV1Catalog. Guarded on (code, version) so restarts never duplicate
    /// rows; never mutates a ruleset that already exists (EstateCalculatorRulesetGuard is the
    /// runtime defence for any future code path that might attempt it -- a workbook correction
    /// requires a new version row).
    /// </summary>
    private static async Task SeedEstateCalculatorRulesetV1Async(ApplicationDbContext context)
    {
        var existing = await context.EstateCalculatorRuleset.FirstOrDefaultAsync(r =>
            r.Code == EstateCalculatorRulesetV1Catalog.RulesetCode
            && r.Version == EstateCalculatorRulesetV1Catalog.RulesetVersion);

        if (existing is not null)
        {
            return;
        }

        var ruleset = new EstateCalculatorRuleset
        {
            Code = EstateCalculatorRulesetV1Catalog.RulesetCode,
            Version = EstateCalculatorRulesetV1Catalog.RulesetVersion,
            Title = EstateCalculatorRulesetV1Catalog.Title,
            WorkbookFilename = EstateCalculatorRulesetV1Catalog.WorkbookFilename,
            WorkbookSha256 = EstateCalculatorRulesetV1Catalog.WorkbookSha256,
            TrustAdminFeePercent = EstateCalculatorRulesetV1Catalog.TrustAdminFeePercent,
            TrustDiscountRate = EstateCalculatorRulesetV1Catalog.TrustDiscountRate,
            ApprovalStatus = (int)EstateCalculatorRulesetApprovalStatus.ManagementWorkbookParity,
            // Management did not supply an effective date for the workbook -- do not invent one
            // from the seed timestamp (same convention as ChecklistTemplate, Gate 5B2B).
            EffectiveFrom = null,
            DateCreated = DateTime.UtcNow
        };

        context.EstateCalculatorRuleset.Add(ruleset);
        await context.SaveChangesAsync();

        foreach (var tariff in EstateCalculatorRulesetV1Catalog.Tariffs)
        {
            context.EstateCalculatorRulesetTariff.Add(new EstateCalculatorRulesetTariff
            {
                RulesetId = ruleset.Id,
                Code = tariff.Code,
                Label = tariff.Label,
                SourceCell = tariff.SourceCell,
                Amount = tariff.Amount
            });
        }

        foreach (var plan in EstateCalculatorRulesetV1Catalog.Plans)
        {
            context.EstateCalculatorRulesetPlan.Add(new EstateCalculatorRulesetPlan
            {
                RulesetId = ruleset.Id,
                PlanCode = (int)plan.Plan,
                Mib = plan.Mib,
                Ilb = plan.Ilb,
                Eop = plan.Eop,
                Gap = plan.Gap,
                SourceRow = plan.SourceRow
            });
        }

        foreach (var band in EstateCalculatorRulesetV1Catalog.ConveyanceBands)
        {
            context.EstateCalculatorRulesetConveyanceBand.Add(new EstateCalculatorRulesetConveyanceBand
            {
                RulesetId = ruleset.Id,
                BandIndex = band.BandIndex,
                LowerBound = band.LowerBound,
                BaseFee = band.BaseFee,
                IncrementFee = band.IncrementFee,
                IncrementValue = band.IncrementValue
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedDemoLookupRowsAsync(ApplicationDbContext context)
    {
        foreach (var item in RecoveryDemoLookupCatalog.Countries)
        {
            if (!await context.Country.AnyAsync(c => c.Id == item.Id || c.Description == item.Description))
            {
                context.Country.Add(new Country { Id = item.Id, Description = item.Description });
            }
        }

        foreach (var item in RecoveryDemoLookupCatalog.MaritalStatuses)
        {
            if (!await context.MartialStatus.AnyAsync(c => c.Id == item.Id || c.Description == item.Description))
            {
                context.MartialStatus.Add(new MaritalStatus { Id = item.Id, Description = item.Description });
            }
        }

        foreach (var item in RecoveryDemoLookupCatalog.RelationTypes)
        {
            if (!await context.RelationType.AnyAsync(c => c.Id == item.Id || c.Description == item.Description))
            {
                context.RelationType.Add(new RelationType { Id = item.Id, Description = item.Description });
            }
        }

        foreach (var item in RecoveryDemoLookupCatalog.Wishes)
        {
            if (!await context.Wishes.AnyAsync(c => c.Id == item.Id || c.Description == item.Description))
            {
                context.Wishes.Add(new Wishes { Id = item.Id, Description = item.Description });
            }
        }

        await context.SaveChangesAsync();
    }
}
