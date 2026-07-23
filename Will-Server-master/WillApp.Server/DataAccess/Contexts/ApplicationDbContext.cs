using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.DataAccess.Contexts;

public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext()
    {
        ChangeTracker.LazyLoadingEnabled = false;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseNpgsql(ConnectionStringProvider.Connection);

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        => configurationBuilder.Properties<decimal>()
            .HavePrecision(18, 2);

    public DbSet<Account> Account { get; set; }
    public DbSet<AccountType> AccountType { get; set; }
    public DbSet<CalculationItem> CalculationItem { get; set; }
    public DbSet<CalculationItemType> CalculationItemType { get; set; }
    public DbSet<Country> Country { get; set; }
    public DbSet<Customer> Customer { get; set; }
    public DbSet<Entities.NextOfKin> NextOfKin { get; set; }
    public DbSet<Entities.CustomerWishes> CustomerWishes { get; set; }
    public DbSet<CustomerRelation> CustomerRelation { get; set; }
    public DbSet<Document> Document { get; set; }
    public DbSet<DocumentTemplate> DocumentTemplate { get; set; }
    public DbSet<DocumentVersion> DocumentVersion { get; set; }
    public DbSet<Flow> Flow { get; set; }
    public DbSet<FlowControl> FlowControl { get; set; }
    public DbSet<FlowControlItem> FlowControlItem { get; set; }
    public DbSet<FlowItem> FlowItem { get; set; }
    public DbSet<FlowItemDocument> FlowItemDocument { get; set; }
    public DbSet<FlowType> FlowType { get; set; }
    public DbSet<MailEntity> Mail { get; set; }
    public DbSet<MaritalStatus> MartialStatus { get; set; }
    public DbSet<Relation> Relation { get; set; }
    public DbSet<RelationType> RelationType { get; set; }
    public DbSet<Wishes> Wishes { get; set; }

    public DbSet<EstateMatter> EstateMatter { get; set; }
    public DbSet<ChecklistTemplate> ChecklistTemplate { get; set; }
    public DbSet<ChecklistTemplateItem> ChecklistTemplateItem { get; set; }
    public DbSet<ChecklistInstance> ChecklistInstance { get; set; }
    public DbSet<ChecklistInstanceItem> ChecklistInstanceItem { get; set; }
    public DbSet<ChecklistItemHistory> ChecklistItemHistory { get; set; }
    public DbSet<ChecklistItemDocument> ChecklistItemDocument { get; set; }
    public DbSet<CustomerIntakeHistory> CustomerIntakeHistory { get; set; }

    public DbSet<EstateCalculatorRuleset> EstateCalculatorRuleset { get; set; }
    public DbSet<EstateCalculatorRulesetTariff> EstateCalculatorRulesetTariff { get; set; }
    public DbSet<EstateCalculatorRulesetPlan> EstateCalculatorRulesetPlan { get; set; }
    public DbSet<EstateCalculatorRulesetConveyanceBand> EstateCalculatorRulesetConveyanceBand { get; set; }
    public DbSet<EstateCalculationSnapshot> EstateCalculationSnapshot { get; set; }
}