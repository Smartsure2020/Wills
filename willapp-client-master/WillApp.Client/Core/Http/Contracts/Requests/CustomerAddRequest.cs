using System.ComponentModel.DataAnnotations;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class CustomerAddRequest
{
    [Required(ErrorMessage = "Please select a broker")]
    public string AssignedTo { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid country.")]
    public int CountryId { get; set; } = 160;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid marital status.")]
    public int MartialStatusId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid wish.")]
    public int WishesId { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a valid title"), StringLength(5)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a valid first name"), StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a valid surname"), StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a valid contact number"), StringLength(100)]
    public string ContactNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a valid ID Number"), StringLength(100)]
    public string IDNumber { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; } 

    public string Occupation { get; set; } = string.Empty;
    public string HighestEducation { get; set; } = string.Empty;

    [Required]
    [Range(1, double.MaxValue, ErrorMessage = "Please supply a monthly income.")]
    public decimal? MonthlyIncome { get; set; }

    [Required(ErrorMessage = "Please select the smoking option")]
    public bool IsSmoker { get; set; }

    public bool RegisteredDonor { get; set; }
    public bool WillDonate { get; set; }

    public List<RelationDto> Relations { get; set; } = [];
}

