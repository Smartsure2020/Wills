using System.ComponentModel.DataAnnotations;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class UpdateAccountRequest
{
    public string Id { get; set; }

    [Required(ErrorMessage = "First Name is required")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Surname is required")]
    public string LastName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    public string Email { get; set; } = string.Empty;
    public bool ManageAll { get; set; }
}