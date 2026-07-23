using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class EstateCalculatorRulesetConfig : IEntityTypeConfiguration<EstateCalculatorRuleset>
{
    public void Configure(EntityTypeBuilder<EstateCalculatorRuleset> builder)
    {
        builder.ToTable(NpgTable.EstateCalculatorRuleset);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName(NpgColumn.Id);
        builder.Property(c => c.Code).HasColumnName(NpgColumn.EstateCalculatorRuleset.Code);
        builder.Property(c => c.Version).HasColumnName(NpgColumn.EstateCalculatorRuleset.Version);
        builder.Property(c => c.Title).HasColumnName(NpgColumn.EstateCalculatorRuleset.Title);
        builder.Property(c => c.WorkbookFilename).HasColumnName(NpgColumn.EstateCalculatorRuleset.WorkbookFilename);
        builder.Property(c => c.WorkbookSha256).HasColumnName(NpgColumn.EstateCalculatorRuleset.WorkbookSha256);
        // -0.021143604168843876 (Data!I50) needs 18 fractional digits preserved verbatim --
        // quirk Q3 forbids rounding or truncating this constant.
        builder.Property(c => c.TrustAdminFeePercent).HasColumnName(NpgColumn.EstateCalculatorRuleset.TrustAdminFeePercent).HasPrecision(10, 4);
        builder.Property(c => c.TrustDiscountRate).HasColumnName(NpgColumn.EstateCalculatorRuleset.TrustDiscountRate).HasPrecision(19, 18);
        builder.Property(c => c.ApprovalStatus).HasColumnName(NpgColumn.EstateCalculatorRuleset.ApprovalStatus);
        builder.Property(c => c.EffectiveFrom).HasColumnName(NpgColumn.EstateCalculatorRuleset.EffectiveFrom);
        builder.Property(c => c.RetiredAt).HasColumnName(NpgColumn.EstateCalculatorRuleset.RetiredAt);
        builder.Property(c => c.DateCreated).HasColumnName(NpgColumn.DateCreated);

        builder.HasIndex(c => new { c.Code, c.Version }).IsUnique();

        builder.HasMany(c => c.Tariffs)
            .WithOne(c => c.Ruleset)
            .HasForeignKey(c => c.RulesetId);

        builder.HasMany(c => c.Plans)
            .WithOne(c => c.Ruleset)
            .HasForeignKey(c => c.RulesetId);

        builder.HasMany(c => c.ConveyanceBands)
            .WithOne(c => c.Ruleset)
            .HasForeignKey(c => c.RulesetId);

        builder.HasMany(c => c.Snapshots)
            .WithOne(c => c.Ruleset)
            .HasForeignKey(c => c.RulesetId);
    }
}

internal sealed class EstateCalculatorRulesetTariffConfig : IEntityTypeConfiguration<EstateCalculatorRulesetTariff>
{
    public void Configure(EntityTypeBuilder<EstateCalculatorRulesetTariff> builder)
    {
        builder.ToTable(NpgTable.EstateCalculatorRulesetTariff);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName(NpgColumn.Id);
        builder.Property(c => c.RulesetId).HasColumnName(NpgColumn.EstateCalculatorRuleset.RulesetId);
        builder.Property(c => c.Code).HasColumnName(NpgColumn.EstateCalculatorRulesetTariff.Code);
        builder.Property(c => c.Label).HasColumnName(NpgColumn.EstateCalculatorRulesetTariff.Label);
        builder.Property(c => c.SourceCell).HasColumnName(NpgColumn.EstateCalculatorRulesetTariff.SourceCell);
        builder.Property(c => c.Amount).HasColumnName(NpgColumn.EstateCalculatorRulesetTariff.Amount).HasPrecision(28, 8);

        builder.HasIndex(c => new { c.RulesetId, c.Code }).IsUnique();
    }
}

internal sealed class EstateCalculatorRulesetPlanConfig : IEntityTypeConfiguration<EstateCalculatorRulesetPlan>
{
    public void Configure(EntityTypeBuilder<EstateCalculatorRulesetPlan> builder)
    {
        builder.ToTable(NpgTable.EstateCalculatorRulesetPlan);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName(NpgColumn.Id);
        builder.Property(c => c.RulesetId).HasColumnName(NpgColumn.EstateCalculatorRuleset.RulesetId);
        builder.Property(c => c.PlanCode).HasColumnName(NpgColumn.EstateCalculatorRulesetPlan.PlanCode);
        // 9E+21 (Unlimited's MIB, quirk Q4) needs more than the app-wide default (18, 2)
        // decimal precision -- decimal.MaxValue-scale headroom is required for this one column.
        builder.Property(c => c.Mib).HasColumnName(NpgColumn.EstateCalculatorRulesetPlan.Mib).HasPrecision(29, 2);
        builder.Property(c => c.Ilb).HasColumnName(NpgColumn.EstateCalculatorRulesetPlan.Ilb);
        builder.Property(c => c.Eop).HasColumnName(NpgColumn.EstateCalculatorRulesetPlan.Eop);
        builder.Property(c => c.Gap).HasColumnName(NpgColumn.EstateCalculatorRulesetPlan.Gap);
        builder.Property(c => c.SourceRow).HasColumnName(NpgColumn.EstateCalculatorRulesetPlan.SourceRow);

        builder.HasIndex(c => new { c.RulesetId, c.PlanCode }).IsUnique();
    }
}

internal sealed class EstateCalculatorRulesetConveyanceBandConfig : IEntityTypeConfiguration<EstateCalculatorRulesetConveyanceBand>
{
    public void Configure(EntityTypeBuilder<EstateCalculatorRulesetConveyanceBand> builder)
    {
        builder.ToTable(NpgTable.EstateCalculatorRulesetConveyanceBand);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName(NpgColumn.Id);
        builder.Property(c => c.RulesetId).HasColumnName(NpgColumn.EstateCalculatorRuleset.RulesetId);
        builder.Property(c => c.BandIndex).HasColumnName(NpgColumn.EstateCalculatorRulesetConveyanceBand.BandIndex);
        builder.Property(c => c.LowerBound).HasColumnName(NpgColumn.EstateCalculatorRulesetConveyanceBand.LowerBound);
        builder.Property(c => c.BaseFee).HasColumnName(NpgColumn.EstateCalculatorRulesetConveyanceBand.BaseFee);
        builder.Property(c => c.IncrementFee).HasColumnName(NpgColumn.EstateCalculatorRulesetConveyanceBand.IncrementFee);
        builder.Property(c => c.IncrementValue).HasColumnName(NpgColumn.EstateCalculatorRulesetConveyanceBand.IncrementValue);

        builder.HasIndex(c => new { c.RulesetId, c.BandIndex }).IsUnique();
    }
}
