namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class DocumentUpdateRequest
{
    public string AccountId { get; set; } = string.Empty;
    public long DocumentId { get; set; }
    public string Password { get; set; } = string.Empty;
    public bool InVault { get; set; }
    public byte[] FileBytes { get; set; } = [];
}
