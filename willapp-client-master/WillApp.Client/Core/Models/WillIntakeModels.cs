using System.ComponentModel.DataAnnotations;

namespace WillApp.Client.Core.Models;

public enum IntakeStatus
{
    Draft = 0,
    ReadyForReview = 1,
    Submitted = 2
}

public sealed class WillIntakeNextOfKinRequest
{
    public string Name { get; set; } = string.Empty;
    public string CellNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
}

public sealed class WillIntakeSpouseRequest
{
    public string IDNumber { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Initial { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MaidenName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public sealed class WillIntakeChildRequest
{
    public DateTime? DateOfBirth { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Initial { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MaidenName { get; set; } = string.Empty;
}

public sealed class WillIntakeWishesRequest
{
    /// <summary>"Burial" or "Cremation"</summary>
    public string? FuneralMethod { get; set; }
    public bool LivingWill { get; set; }
    public bool Memorial { get; set; }
}

public sealed class WillIntakeCreateRequest
{
    [Required(ErrorMessage = "Please supply a valid title"), StringLength(5)]
    public string Title { get; set; } = string.Empty;

    [StringLength(5)]
    public string Initial { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a first name"), StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a surname"), StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    public string MaidenName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a valid ID number"), StringLength(100)]
    public string IDNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a valid contact number"), StringLength(50)]
    public string ContactNumber { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid country.")]
    public int CountryId { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Please select a language")]
    public string Language { get; set; } = string.Empty;

    public int? MartialStatusId { get; set; }

    // Null = not answered yet. Must never be treated as Non-Smoker.
    public bool? IsSmoker { get; set; }

    public string HighestEducation { get; set; } = string.Empty;

    public string Occupation { get; set; } = string.Empty;

    public decimal MonthlyIncome { get; set; }

    public WillIntakeNextOfKinRequest? NextOfKin { get; set; }

    public WillIntakeSpouseRequest? Spouse { get; set; }

    public List<WillIntakeChildRequest> Children { get; set; } = [];

    public WillIntakeWishesRequest? Wishes { get; set; }

    public bool? RegisteredDonor { get; set; }

    public bool? WillDonate { get; set; }

    public bool? ElevateExecutorNominated { get; set; }

    public bool? OtherExecutorNominated { get; set; }

    public string? OtherExecutorName { get; set; }

    public string? OtherExecutorRelationship { get; set; }

    public int? RowVersion { get; set; }
}

public sealed class WillIntakeNextOfKinDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CellNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
}

public sealed class WillIntakeSpouseDto
{
    public int RelationId { get; set; }
    public string IDNumber { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Initial { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MaidenName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public sealed class WillIntakeChildDto
{
    public int RelationId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Initial { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MaidenName { get; set; } = string.Empty;
}

public sealed class WillIntakeWishesDto
{
    public string? FuneralMethod { get; set; }
    public bool LivingWill { get; set; }
    public bool Memorial { get; set; }
}

public sealed class WillIntakeResponse
{
    public int Id { get; set; }
    public IntakeStatus IntakeStatus { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Initial { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MaidenName { get; set; } = string.Empty;
    public string IDNumber { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public int CountryId { get; set; }
    public string Country { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }
    public string Language { get; set; } = string.Empty;

    public int? MartialStatusId { get; set; }
    public string MaritalStatus { get; set; } = string.Empty;

    public bool? IsSmoker { get; set; }
    public string HighestEducation { get; set; } = string.Empty;
    public string Occupation { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }

    public WillIntakeNextOfKinDto? NextOfKin { get; set; }
    public WillIntakeSpouseDto? Spouse { get; set; }
    public List<WillIntakeChildDto> Children { get; set; } = [];
    public WillIntakeWishesDto? Wishes { get; set; }

    public bool RegisteredDonor { get; set; }
    public bool WillDonate { get; set; }

    public bool? ElevateExecutorNominated { get; set; }
    public bool? OtherExecutorNominated { get; set; }
    public string? OtherExecutorName { get; set; }
    public string? OtherExecutorRelationship { get; set; }

    public DateTime DateCreated { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int RowVersion { get; set; }
}

public sealed class WillIntakeListItem
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public IntakeStatus IntakeStatus { get; set; }
    public DateTime DateCreated { get; set; }
}

public sealed class WillIntakeValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = [];
}
