using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using ApplicationLayer.Files;
using DotNetEnv;
using Infrastructure.Storage;
using Microsoft.Extensions.Options;

namespace InfrastructureTests.Tests.Storage;

public sealed class MinioFileStorageIntegrationTests
{
    [Fact]
    public async Task SaveAsyncUploadsToRealMinioAndObjectIsReadable()
    {
        if (!TryReadMinioConfig(out MinioConfig cfg, out string reason))
            Assert.Skip($"MinIO integration test skipped: {reason}");
        var s3Config = new AmazonS3Config
        {
            ServiceURL = cfg.Endpoint,
            ForcePathStyle = cfg.ForcePathStyle,
            AuthenticationRegion = cfg.Region
        };
        IAmazonS3 s3 = new AmazonS3Client(
            new BasicAWSCredentials(cfg.AccessKey, cfg.SecretKey),
            s3Config
        );
        var storage = new MinioFileStorage(
            s3,
            Options.Create(new MinioStorageOptions
            {
                Endpoint = cfg.Endpoint,
                AccessKey = cfg.AccessKey,
                SecretKey = cfg.SecretKey,
                Bucket = cfg.Bucket,
                Region = cfg.Region,
                ForcePathStyle = cfg.ForcePathStyle,
                PublicBaseUrl = string.Empty,
                MaxFileBytes = 10 * 1024 * 1024
            }));
        byte[] payload = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3, 4, 5];
        await using var stream = new MemoryStream(payload);
        StoredFile stored = await storage.SaveAsync(
            stream,
            "integration.png",
            "image/png",
            CancellationToken.None
        );
        Assert.False(string.IsNullOrWhiteSpace(stored.Src));
        Assert.Equal(payload.Length, stored.Size);
        Assert.Equal("image/png", stored.ContentType);
        Assert.Equal(StoredFileKind.Image, stored.Kind);
        string objectKey = stored.Src;
        GetObjectMetadataResponse meta = await s3.GetObjectMetadataAsync(
            new GetObjectMetadataRequest
            {
                BucketName = cfg.Bucket,
                Key = objectKey
            },
            CancellationToken.None
        );
        Assert.Equal(payload.Length, meta.ContentLength);
        using GetObjectResponse obj = await s3.GetObjectAsync(
            new Amazon.S3.Model.GetObjectRequest
            {
                BucketName = cfg.Bucket,
                Key = objectKey
            },
            CancellationToken.None
        );
        await using var downloaded = new MemoryStream();
        await obj.ResponseStream.CopyToAsync(downloaded);
        Assert.Equal(payload, downloaded.ToArray());
        await s3.DeleteObjectAsync(
            new Amazon.S3.Model.DeleteObjectRequest
            {
                BucketName = cfg.Bucket,
                Key = objectKey
            },
            CancellationToken.None
        );
    }
    private static bool TryReadMinioConfig(out MinioConfig config, out string reason)
    {
        LoadEnvFromClosestFile();
        string? endpoint = Environment.GetEnvironmentVariable("MINIO_ENDPOINT");
        string? accessKey = Environment.GetEnvironmentVariable("MINIO_ACCESS_KEY");
        string? secretKey = Environment.GetEnvironmentVariable("MINIO_SECRET_KEY");
        string bucket = Environment.GetEnvironmentVariable("MINIO_BUCKET") ?? "attachments";
        string region = Environment.GetEnvironmentVariable("MINIO_REGION") ?? "us-east-1";
        string forcePathStyleRaw = Environment.GetEnvironmentVariable("MINIO_FORCE_PATH_STYLE") ?? "true";
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            config = default;
            reason = "MINIO_ENDPOINT is missing.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(accessKey))
        {
            config = default;
            reason = "MINIO_ACCESS_KEY is missing.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(secretKey))
        {
            config = default;
            reason = "MINIO_SECRET_KEY is missing.";
            return false;
        }
        bool forcePathStyle = bool.TryParse(forcePathStyleRaw, out bool parsed) && parsed;
        config = new MinioConfig(
            endpoint,
            accessKey,
            secretKey,
            bucket,
            region,
            forcePathStyle
        );
        reason = string.Empty;
        return true;
    }
    private static void LoadEnvFromClosestFile()
    {
        Env.Load(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../WebApp/.env")));
        DirectoryInfo? dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir is not null)
        {
            string candidate = Path.Combine(dir.FullName, ".env");
            if (File.Exists(candidate))
            {
                Env.Load(candidate);
                return;
            }
            dir = dir.Parent;
        }
    }
    private sealed record MinioConfig(
        string Endpoint,
        string AccessKey,
        string SecretKey,
        string Bucket,
        string Region,
        bool ForcePathStyle
    );
}