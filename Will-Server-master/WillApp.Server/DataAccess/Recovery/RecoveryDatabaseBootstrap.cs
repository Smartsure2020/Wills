using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Recovery;

public static class RecoveryDatabaseBootstrap
{
    public static async Task EnsureCreatedAndSeedAsync(IServiceProvider services, IConfiguration configuration, IHostEnvironment environment)
    {
        using var scope = services.CreateScope();
        var context = (ApplicationDbContext)scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

        await context.Database.EnsureCreatedAsync();
        await SeedTechnicalRowsAsync(context, configuration);

        if (environment.IsEnvironment("Recovery") && RecoveryDemoLookupCatalog.IsEnabled(configuration))
        {
            await SeedDemoLookupRowsAsync(context);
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
