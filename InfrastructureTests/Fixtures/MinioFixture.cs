using Amazon.Runtime;
using Amazon.S3;
using Testcontainers.Minio;

namespace InfrastructureTests.Fixtures;

public sealed class MinioFixture : IAsyncLifetime
{
    private const string AccessKeyConst = "minioadmin";
    private const string SecretKeyConst = "minioadmin";
    private const string RegionConst = "altcord";
    private readonly MinioContainer container;
    public string AccessKey => AccessKeyConst;
    public string SecretKey => SecretKeyConst;
    public string Region => RegionConst;
    public string Bucket => "attachments";
    
    public string Endpoint => container.GetConnectionString();
    public MinioFixture()
    {
        container = new MinioBuilder()
            .WithImage("minio/minio:latest")
            .WithUsername(AccessKeyConst)
            .WithPassword(SecretKeyConst)
            .Build();
    }
    public async ValueTask InitializeAsync()
    {
        await container.StartAsync();
    }
    public async ValueTask DisposeAsync()
    {
        await container.DisposeAsync();
    }
    public IAmazonS3 CreateS3Client()
    {
        var config = new AmazonS3Config
        {
            ServiceURL = Endpoint,
            ForcePathStyle = true,
            AuthenticationRegion = RegionConst
        };
        return new AmazonS3Client(
            new BasicAWSCredentials(AccessKeyConst, SecretKeyConst),
            config
        );
    }
}