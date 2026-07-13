namespace WillApp.Server.S3;

public sealed class S3DocumentResponse
{
    public string FileExt { get; set; }
    public byte[] FileBytes { get; set; }
    public Stream Stream { get; set; }
}