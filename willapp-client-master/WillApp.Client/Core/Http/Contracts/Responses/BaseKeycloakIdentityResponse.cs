using Newtonsoft.Json;

namespace WillApp.Client.Core.Http.Contracts.Responses;

public sealed class BaseKeycloakIdentityResponse
{
    [JsonProperty("userId")]
    public string UserId { get; set; } = string.Empty;
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;
    [JsonProperty("firstName")]
    public string FirstName { get; set; } = string.Empty;
    [JsonProperty("lastName")]
    public string LastName { get; set; } = string.Empty;
    [JsonProperty("emailAddress")]
    public string EmailAddress { get; set; } = string.Empty;

    [JsonProperty("groupClientRoles")]
    public Dictionary<string, Dictionary<string, List<string>>> GroupClientRoles { get; set; } = new();
}