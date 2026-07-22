namespace WillApp.Server.DataAccess.Dtos;

public sealed class CustomerDto
{
    public int Id { get; init; }
    public int CountryId { get; set; }
    public string Country { get; set; } = string.Empty;
    public int MartialStatusId { get; set; }
    public string MaritalStatus { get; set; } = string.Empty;
    public int WishesId { get; set; }
    public string Wish { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string IDNumber { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Occupation { get; set; } = string.Empty;
    public string HighestEducation { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public bool IsSmoker { get; set; }
    public bool RegisteredDonor { get; set; }
    public bool WillDonate { get; set; }
    public bool Active { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime DateCreated { get; set; }
    public string Broker { get; set; } = string.Empty;
    public string BrokerName { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public int IntakeStatus { get; set; }
    public List<RelationDto> Relations { get; set; } = [];
}