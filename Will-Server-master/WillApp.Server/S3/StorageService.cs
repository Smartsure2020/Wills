using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;

namespace WillApp.Server.S3;

public sealed class StorageService : IStorageService
{
    private RegionEndpoint capeTown = RegionEndpoint.AFSouth1;

    public async Task<S3DocumentResponse> DownloadAsync(S3Object obj, AwsCredentials awsCredentials)
    {
        BasicAWSCredentials credentials = new(awsCredentials.AWSAccessKey, awsCredentials.AWSSecretKey);

        AmazonS3Config config = new()
        {
            RegionEndpoint = capeTown,
        };

        try
        {
            using var client = new AmazonS3Client(credentials, config);

            var request = new GetObjectRequest
            {
                BucketName = obj.BucketName,
                Key = obj.Name
            };

            using var response = await client.GetObjectAsync(request);
            await using var responseStream = response.ResponseStream;
            var memoryStream = new MemoryStream();
            await responseStream.CopyToAsync(memoryStream);

            memoryStream.Position = 0;

            S3DocumentResponse s3Response = new()
            {
                Stream = memoryStream,
                FileExt = "pdf",
            };

            return s3Response;
        }
        catch (Exception e)
        {
            return new();
        }
    }

    public async Task<S3ResponseDto> UploadAsync(S3Object obj, AwsCredentials awsCredentials)
    {
        BasicAWSCredentials credentials = new(awsCredentials.AWSAccessKey, awsCredentials.AWSSecretKey);

        AmazonS3Config config = new()
        {
            RegionEndpoint = capeTown,
        };

        S3ResponseDto responseDto = new();

        try
        {
            TransferUtilityUploadRequest uploadRequest = new()
            {
                InputStream = obj.InputStream,
                Key = obj.Name,
                BucketName = obj.BucketName,
                CannedACL = S3CannedACL.NoACL
            };

            using var client = new AmazonS3Client(credentials, config);
            using var transferUtility = new TransferUtility(client);

            await transferUtility.UploadAsync(uploadRequest);

            responseDto.StatusCode = 200;
            responseDto.Message = "Uploaded Successfully";
        }
        catch (AmazonS3Exception ex)
        {
            responseDto.StatusCode = (int)ex.StatusCode;
            responseDto.Message = ex.Message;
        }
        catch (Exception e)
        {
            responseDto.StatusCode = 500;
            responseDto.Message = "Failed to upload";
        }

        return responseDto;
    }
}