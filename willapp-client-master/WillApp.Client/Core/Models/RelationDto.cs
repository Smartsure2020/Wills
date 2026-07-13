using System.ComponentModel.DataAnnotations;

namespace WillApp.Client.Core.Models;

public sealed class RelationDto
{
    public int Id { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid relation.")]

    public int RelationTypeId { get; set; }
    public string RelationType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a valid title"), StringLength(5)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a first name"), StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a surname"), StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please supply a contact number"), StringLength(50)]
    public string ContactNumber { get; set; } = string.Empty;
}
