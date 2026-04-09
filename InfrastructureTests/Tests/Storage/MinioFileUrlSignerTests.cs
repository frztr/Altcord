using Amazon.S3;
using Amazon.S3.Model;
using ApplicationLayer.Files;
using Infrastructure.Storage;
using Microsoft.Extensions.Options;
using Moq;

namespace InfrastructureTests.Tests.Storage;

public sealed class MinioFileUrlSignerTests
{
    [Fact]
    public async Task GetReadUrlAsyncThrowsWhenKeyEmpty()
    {
        Mock<IAmazonS3> s3 = new();
        IFileUrlSigner signer = new MinioFileUrlSigner(
            s3.Object,
            Options.Create(new MinioStorageOptions
            {
                Endpoint = "http://localhost:9000",
                Bucket = "attachments"
            }));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            signer.GetReadUrlAsync("", CancellationToken.None));
    }
    
    [Fact]
    public async Task GetReadUrlAsyncBuildsPresignedRequestForObjectKey()
    {
        Mock<IAmazonS3> s3 = new();
        s3.Setup(x => x.GetPreSignedURL(It.IsAny<GetPreSignedUrlRequest>()))
            .Returns("http://localhost:9000/attachments/key.jpg?X-Amz-Signature=abc");
        IFileUrlSigner signer = new MinioFileUrlSigner(
            s3.Object,
            Options.Create(new MinioStorageOptions
            {
                Endpoint = "http://localhost:9000",
                Bucket = "attachments",
                PresignedTtlSeconds = 120
            }));
        string result = await signer.GetReadUrlAsync("key.jpg", CancellationToken.None);
        Assert.StartsWith("http://localhost:9000/attachments/key.jpg", result);
        s3.Verify(x => x.GetPreSignedURL(
            It.Is<GetPreSignedUrlRequest>(r =>
                r.BucketName == "attachments" &&
                r.Key == "key.jpg" &&
                r.Verb == HttpVerb.GET &&
                r.Protocol == Protocol.HTTP
            )), Times.Once);
    }
    
    [Fact]
    public async Task GetReadUrlAsyncUsesHttpsProtocolWhenEndpointIsHttps()
    {
        Mock<IAmazonS3> s3 = new();
        s3.Setup(x => x.GetPreSignedURL(It.IsAny<GetPreSignedUrlRequest>()))
            .Returns("https://files.example.com/attachments/key.jpg?sig=1");
        IFileUrlSigner signer = new MinioFileUrlSigner(
            s3.Object,
            Options.Create(new MinioStorageOptions
            {
                Endpoint = "https://files.example.com",
                Bucket = "attachments",
                PresignedTtlSeconds = 60
            }));
        _ = await signer.GetReadUrlAsync("key.jpg", CancellationToken.None);
        s3.Verify(x => x.GetPreSignedURL(
            It.Is<GetPreSignedUrlRequest>(r => r.Protocol == Protocol.HTTPS)
        ), Times.Once);
    }
}