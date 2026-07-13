namespace WillApp.Server.Shared.Primitives;

public sealed class CommonFileItem
{
    public byte[] FileBytes { get; set; } = Array.Empty<byte>();
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}