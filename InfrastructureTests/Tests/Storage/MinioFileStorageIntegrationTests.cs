using Amazon.S3;
using Amazon.S3.Model;
using ApplicationLayer.Files;
using Infrastructure.Storage;
using InfrastructureTests.Fixtures;
using Microsoft.Extensions.Options;

namespace InfrastructureTests.Tests.Storage;

[Collection("Minio collection")]
public sealed class MinioFileStorageIntegrationTests(MinioFixture fixture)
{
    [Fact]
    public async Task SaveAsyncUploadsToContainerMinioAndObjectIsReadable()
    {
        using IAmazonS3 s3 = fixture.CreateS3Client();
        var storage = new MinioFileStorage(
            s3,
            Options.Create(new MinioStorageOptions
            {
                Endpoint = fixture.Endpoint,
                AccessKey = fixture.AccessKey,
                SecretKey = fixture.SecretKey,
                Bucket = fixture.Bucket,
                Region = fixture.Region,
                ForcePathStyle = true,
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
                BucketName = fixture.Bucket,
                Key = objectKey
            },
            CancellationToken.None);
        Assert.Equal(payload.Length, meta.ContentLength);
        using GetObjectResponse obj = await s3.GetObjectAsync(
            new Amazon.S3.Model.GetObjectRequest
            {
                BucketName = fixture.Bucket,
                Key = objectKey
            },
            CancellationToken.None);
        await using var downloaded = new MemoryStream();
        await obj.ResponseStream.CopyToAsync(downloaded);
        Assert.Equal(payload, downloaded.ToArray());
        await s3.DeleteObjectAsync(
            new Amazon.S3.Model.DeleteObjectRequest
            {
                BucketName = fixture.Bucket,
                Key = objectKey
            },
            CancellationToken.None);
    }
}