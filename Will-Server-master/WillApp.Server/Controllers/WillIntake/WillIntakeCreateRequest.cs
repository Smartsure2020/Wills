namespace WillApp.Server.Controllers.WillIntake;

public sealed class WillIntakeCreateRequest
{
    // Personal
    public string Title { get; set; } = "";
    public string Initial { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string MaidenName { get; set; } = "";
    public string IDNumber { get; set; } = "";
    public string ContactNumber { get; set; } = "";
    public string Email { get; set; } = "";
    public int CountryId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string Language { get; set; } = "";

    // Other
    public int? MartialStatusId { get; set; }

    // Null = not answered yet. Must never be inferred as Non-Smoker.
    public bool? IsSmoker { get; set; }
    public string HighestEducation { get; set; } = "";
    public string Occupation { get; set; } = "";
    public decimal MonthlyIncome { get; set; }

    // NextOfKin
    public NextOfKinRequest? NextOfKin { get; set; }

    // Spouse
    public SpouseRequest? Spouse { get; set; }

    // Children
    public List<ChildRequest> Children { get; set; } = [];

    // Wishes
    public CustomerWishesRequest? Wishes { get; set; }

    // Organ
    public bool? RegisteredDonor { get; set; }
    public bool? WillDonate { get; set; }

    // Executor
    public bool? ElevateExecutorNominated { get; set; }
    public bool? OtherExecutorNominated { get; set; }
    public string? OtherExecutorName { get; set; }
    public string? OtherExecutorRelationship { get; set; }

    // Concurrency
    public int? RowVersion { get; set; }
}

public sealed class NextOfKinRequest
{
    public string Name { get; set; } = "";
    public string CellNumber { get; set; } = "";
    public string EmailAddress { get; set; } = "";
    public string Relationship { get; set; } = "";
}

public sealed class SpouseRequest
{
    public string IDNumber { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
    public string Title { get; set; } = "";
    public string Initial { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string MaidenName { get; set; } = "";
    public string ContactNumber { get; set; } = "";
    public string Email { get; set; } = "";
}

public sealed class ChildRequest
{
    public DateTime? DateOfBirth { get; set; }
    public string Title { get; set; } = "";
    public string Initial { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string MaidenName { get; set; } = "";
}

public sealed class CustomerWishesRequest
{
    public string FuneralMethod { get; set; } = "";
    public bool LivingWill { get; set; }
    public bool Memorial { get; set; }
}
