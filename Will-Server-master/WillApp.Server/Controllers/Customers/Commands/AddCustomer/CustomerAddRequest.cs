namespace WillApp.Server.Controllers.Customers.Commands.AddCustomer;

public sealed class CustomerAddRequest
{
    public string AssignedTo { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public int MartialStatusId { get; set; }
    public int WishesId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Occupation { get; set; } = string.Empty;
    public string HighestEducation { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public string IDNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public bool IsSmoker { get; set; }
    public bool RegisteredDonor { get; set; }
    public bool WillDonate { get; set; }
    public List<AttachedRelation> Relations { get; set; } = [];
}

public sealed class AttachedRelation
{
    public int RelationTypeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
}