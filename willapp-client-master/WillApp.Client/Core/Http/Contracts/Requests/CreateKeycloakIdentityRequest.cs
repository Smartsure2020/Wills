using Newtonsoft.Json;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class CreateKeycloakIdentityRequest
{
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;
    [JsonProperty("firstName")]
    public string FirstName { get; set; } = string.Empty;
    [JsonProperty("lastName")]
    public string LastName { get; set; } = string.Empty;
    [JsonProperty("emailAddress")]
    public string EmailAddress { get; set; } = string.Empty;
    [JsonProperty("password")]
    public string Password { get; set; } = string.Empty;
}