using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class CreateInternalIdentityRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CustomerId { get; set; }
    public int AccountTypeId { get; set; }
    public string KeycloakId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public bool ManageAll { get; set; }

    [Required(ErrorMessage = "First Name is required")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Surname is required")]
    public string LastName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    public string Email { get; set; } = string.Empty;
}