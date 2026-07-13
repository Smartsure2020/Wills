namespace WillApp.Server.S3;

public sealed class AwsCredentials
{
    public string AWSAccessKey { get; set; } = string.Empty;
    public string AWSSecretKey { get; set; } = string.Empty;
}