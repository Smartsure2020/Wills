namespace WillApp.Server.S3;

public sealed class RecoveryStorageService : IStorageService
{
    public Task<S3DocumentResponse> DownloadAsync(S3Object obj, AwsCredentials awsCredentials)
        => Task.FromResult(new S3DocumentResponse());

    public Task<S3ResponseDto> UploadAsync(S3Object obj, AwsCredentials awsCredentials)
        => Task.FromResult(new S3ResponseDto
        {
            StatusCode = StatusCodes.Status503ServiceUnavailable,
            Message = "Document storage is disabled in local recovery mode."
        });
}
