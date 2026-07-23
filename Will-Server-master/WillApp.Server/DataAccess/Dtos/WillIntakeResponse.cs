namespace WillApp.Server.DataAccess.Dtos;

public sealed class WillIntakeResponse
{
    public int Id { get; set; }
    public int IntakeStatus { get; set; }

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
    public string Country { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Language { get; set; } = "";

    // Other details
    public int? MartialStatusId { get; set; }
    public string MaritalStatus { get; set; } = "";
    public bool? IsSmoker { get; set; }
    public string HighestEducation { get; set; } = "";
    public string Occupation { get; set; } = "";
    public decimal MonthlyIncome { get; set; }

    // Next of kin
    public NextOfKinResponse? NextOfKin { get; set; }

    // Family
    public SpouseResponse? Spouse { get; set; }
    public List<ChildResponse> Children { get; set; } = [];

    // Wishes
    public CustomerWishesResponse? Wishes { get; set; }

    // Organ donor
    public bool RegisteredDonor { get; set; }
    public bool WillDonate { get; set; }

    // Executor
    public bool? ElevateExecutorNominated { get; set; }
    public bool? OtherExecutorNominated { get; set; }
    public string? OtherExecutorName { get; set; }
    public string? OtherExecutorRelationship { get; set; }

    // Metadata
    public DateTime DateCreated { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int RowVersion { get; set; }
}

public sealed class NextOfKinResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string CellNumber { get; set; } = "";
    public string EmailAddress { get; set; } = "";
    public string Relationship { get; set; } = "";
}

public sealed class SpouseResponse
{
    public int RelationId { get; set; }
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

public sealed class ChildResponse
{
    public int RelationId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string Title { get; set; } = "";
    public string Initial { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string MaidenName { get; set; } = "";
}

public sealed class CustomerWishesResponse
{
    public string FuneralMethod { get; set; } = "";
    public bool LivingWill { get; set; }
    public bool Memorial { get; set; }
}

public sealed class WillIntakeHistoryEntryResponse
{
    public long Id { get; set; }
    public int? PreviousStatus { get; set; }
    public string? PreviousStatusText { get; set; }
    public int NewStatus { get; set; }
    public string NewStatusText { get; set; } = "";
    public string ActorAccountId { get; set; } = "";
    public string ActorDisplayName { get; set; } = "";
    public DateTime OccurredAt { get; set; }
    public string? ChangeSummary { get; set; }
}
