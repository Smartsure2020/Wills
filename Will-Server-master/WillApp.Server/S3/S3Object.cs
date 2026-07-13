namespace WillApp.Server.S3;

public sealed class S3Object
{
    public string Name { get; set; } = null!;
    public MemoryStream InputStream { get; set; } = null!;
    public string BucketName { get; set; } = null!;
    public string FileExt { get; set; } = string.Empty;
}