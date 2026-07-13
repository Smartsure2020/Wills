namespace WillApp.Server.S3;

public sealed class S3ResponseDto
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
}