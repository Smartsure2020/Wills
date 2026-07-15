using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Recovery;

public static class RecoveryDatabaseBootstrap
{
    public static async Task EnsureCreatedAndSeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var context = (ApplicationDbContext)scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

        await context.Database.EnsureCreatedAsync();
        await SeedTechnicalRowsAsync(context, configuration);
    }

    private static async Task SeedTechnicalRowsAsync(ApplicationDbContext context, IConfiguration configuration)
    {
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
}
