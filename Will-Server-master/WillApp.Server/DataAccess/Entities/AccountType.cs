namespace WillApp.Server.DataAccess.Entities;

public sealed class AccountType
{
    public int Id { get; init; }
    public string Description { get; set; } = string.Empty;

    public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();
}