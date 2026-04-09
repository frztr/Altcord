using Amazon.Runtime;
using Amazon.S3;

namespace Infrastructure.Storage;

public static class MinioS3ClientFactory
{
    public static AmazonS3Client Create(MinioStorageOptions opts, string serviceUrl)
    {
        var config = new AmazonS3Config
        {
            ServiceURL = serviceUrl,
            ForcePathStyle = opts.ForcePathStyle,
            AuthenticationRegion = opts.Region
        };
        var creds = new BasicAWSCredentials(opts.AccessKey, opts.SecretKey);
        return new AmazonS3Client(creds, config);
    }
}