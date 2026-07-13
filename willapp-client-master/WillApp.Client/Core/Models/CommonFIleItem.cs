namespace WillApp.Client.Core.Models;

public sealed class CommonFileItem
{
    public byte[] FileBytes { get; set; } = [];
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}
