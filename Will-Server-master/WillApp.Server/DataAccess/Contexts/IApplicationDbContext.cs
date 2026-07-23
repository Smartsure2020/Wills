using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Contexts;

public interface IApplicationDbContext
{
    DbSet<Account> Account { get; }
    DbSet<AccountType> AccountType { get; }
    DbSet<CalculationItem> CalculationItem { get; }
    DbSet<CalculationItemType> CalculationItemType { get; }
    DbSet<Country> Country { get; }
    DbSet<Customer> Customer { get; }
    DbSet<Entities.NextOfKin> NextOfKin { get; }
    DbSet<Entities.CustomerWishes> CustomerWishes { get; }
    DbSet<CustomerRelation> CustomerRelation { get; }
    DbSet<Document> Document { get; }
    DbSet<DocumentTemplate> DocumentTemplate { get; }
    DbSet<DocumentVersion> DocumentVersion { get; }
    DbSet<Flow> Flow { get; }
    DbSet<FlowControl> FlowControl { get; }
    DbSet<FlowControlItem> FlowControlItem { get; }
    DbSet<FlowItem> FlowItem { get; }
    DbSet<FlowItemDocument> FlowItemDocument { get; }
    DbSet<FlowType> FlowType { get; }
    DbSet<MaritalStatus> MartialStatus { get; }
    DbSet<MailEntity> Mail { get; }
    DbSet<Relation> Relation { get; }
    DbSet<RelationType> RelationType { get; }
    DbSet<Wishes> Wishes { get;  }

    DbSet<EstateMatter> EstateMatter { get; }
    DbSet<ChecklistTemplate> ChecklistTemplate { get; }
    DbSet<ChecklistTemplateItem> ChecklistTemplateItem { get; }
    DbSet<ChecklistInstance> ChecklistInstance { get; }
    DbSet<ChecklistInstanceItem> ChecklistInstanceItem { get; }
    DbSet<ChecklistItemHistory> ChecklistItemHistory { get; }
    DbSet<ChecklistItemDocument> ChecklistItemDocument { get; }
    DbSet<CustomerIntakeHistory> CustomerIntakeHistory { get; }

    DbSet<EstateCalculatorRuleset> EstateCalculatorRuleset { get; }
    DbSet<EstateCalculatorRulesetTariff> EstateCalculatorRulesetTariff { get; }
    DbSet<EstateCalculatorRulesetPlan> EstateCalculatorRulesetPlan { get; }
    DbSet<EstateCalculatorRulesetConveyanceBand> EstateCalculatorRulesetConveyanceBand { get; }
    DbSet<EstateCalculationSnapshot> EstateCalculationSnapshot { get; }

    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}