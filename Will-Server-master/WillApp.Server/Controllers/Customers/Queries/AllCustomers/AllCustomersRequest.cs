namespace WillApp.Server.Controllers.Customers.Queries.AllCustomers;

public sealed class AllCustomersRequest : PagedBase
{
    public int CountryId { get; init; }
    public int MaritalStatusId { get; init; }
    public int WishesId { get; init; }
    public decimal IncomeMin { get; init; }
    public decimal IncomeMax { get; init; }
    public string SearchText { get; init; } = string.Empty;
    public bool? IsSmoker { get; init; }
}