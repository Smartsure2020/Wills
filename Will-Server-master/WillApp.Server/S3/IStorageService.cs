namespace WillApp.Server.S3;

public interface IStorageService
{
    Task<S3DocumentResponse> DownloadAsync(S3Object obj, AwsCredentials awsCredentials);
    Task<S3ResponseDto> UploadAsync(S3Object obj, AwsCredentials awsCredentials);
}