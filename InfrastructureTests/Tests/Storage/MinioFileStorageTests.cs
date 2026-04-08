using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using ApplicationLayer.Files;
using Infrastructure.Storage;
using Microsoft.Extensions.Options;
using Moq;

namespace InfrastructureTests.Tests.Storage;

public sealed class MinioFileStorageTests
{
    [Fact]
    public async Task SaveAsyncUploadsObjectAndReturnsImageWhenBucketExists()
    {
        Mock<IAmazonS3> s3 = new();
        s3.Setup(x => x.HeadBucketAsync(It.IsAny<HeadBucketRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HeadBucketResponse());
        s3.Setup(x => x.PutObjectAsync(It.IsAny<Amazon.S3.Model.PutObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PutObjectResponse());
        MinioFileStorage storage = new(
            s3.Object,
            Options.Create(new MinioStorageOptions
            {
                Bucket = "attachments",
                MaxFileBytes = 10_000_000,
                PublicBaseUrl = ""
            }));
        await using MemoryStream stream = new([1, 2, 3, 4]);
        StoredFile result = await storage.SaveAsync(
            stream,
            "photo.png",
            "image/png",
            CancellationToken.None);
        Assert.Equal(StoredFileKind.Image, result.Kind);
        Assert.Equal(4, result.Size);
        Assert.Equal("image/png", result.ContentType);
        Assert.False(string.IsNullOrWhiteSpace(result.Src));
        s3.Verify(x => x.PutObjectAsync(
            It.Is<Amazon.S3.Model.PutObjectRequest>(r =>
                r.BucketName == "attachments" &&
                r.ContentType == "image/png" &&
                r.InputStream == stream),
            It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [Fact]
    public async Task SaveAsyncCreatesBucketWhenHeadReturnsNotFound()
    {
        Mock<IAmazonS3> s3 = new();
        s3.Setup(x => x.HeadBucketAsync(It.IsAny<HeadBucketRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AmazonS3Exception("bucket not found")
            {
                StatusCode = HttpStatusCode.NotFound
            });
        s3.Setup(x => x.PutBucketAsync(It.IsAny<PutBucketRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PutBucketResponse());
        s3.Setup(x => x.PutObjectAsync(It.IsAny<Amazon.S3.Model.PutObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PutObjectResponse());
        MinioFileStorage storage = new(
            s3.Object,
            Options.Create(new MinioStorageOptions
            {
                Bucket = "attachments",
                MaxFileBytes = 10_000_000
            }));
        await using MemoryStream stream = new([1, 2, 3]);
        _ = await storage.SaveAsync(
            stream,
            "doc.txt",
            "text/plain",
            CancellationToken.None);
        s3.Verify(x => x.PutBucketAsync(
            It.Is<PutBucketRequest>(r => r.BucketName == "attachments" && r.UseClientRegion),
            It.IsAny<CancellationToken>()), Times.Once);
        s3.Verify(x => x.PutObjectAsync(It.IsAny<Amazon.S3.Model.PutObjectRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [Fact]
    public async Task SaveAsyncThrowsWhenFileNameIsEmpty()
    {
        Mock<IAmazonS3> s3 = new();
        MinioFileStorage storage = new(
            s3.Object,
            Options.Create(new MinioStorageOptions()));
        await using MemoryStream stream = new([1]);
        await Assert.ThrowsAsync<ArgumentException>(() =>
            storage.SaveAsync(stream, "", "application/octet-stream", CancellationToken.None));
    }
    
    [Fact]
    public async Task SaveAsyncThrowsWhenSeekableFileTooLarge()
    {
        Mock<IAmazonS3> s3 = new();
        MinioFileStorage storage = new(
            s3.Object,
            Options.Create(new MinioStorageOptions
            {
                MaxFileBytes = 2
            }));
        await using MemoryStream stream = new([1, 2, 3]);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            storage.SaveAsync(stream, "big.bin", "application/octet-stream", CancellationToken.None));
    }
    
    [Fact]
    public async Task SaveAsyncUsesMetadataSizeForNonSeekableStream()
    {
        Mock<IAmazonS3> s3 = new();
        s3.Setup(x => x.HeadBucketAsync(It.IsAny<HeadBucketRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HeadBucketResponse());
        s3.Setup(x => x.PutObjectAsync(It.IsAny<Amazon.S3.Model.PutObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PutObjectResponse());
        s3.Setup(x => x.GetObjectMetadataAsync(It.IsAny<GetObjectMetadataRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetObjectMetadataResponse
            {
                ContentLength = 7
            });
        MinioFileStorage storage = new(
            s3.Object,
            Options.Create(new MinioStorageOptions
            {
                Bucket = "attachments",
                MaxFileBytes = 100
            }));
        await using Stream stream = new NonSeekableReadStream([1, 2, 3, 4, 5, 6, 7]);
        StoredFile result = await storage.SaveAsync(
            stream,
            "archive.zip",
            "application/zip",
            CancellationToken.None);
        Assert.Equal(7, result.Size);
        Assert.Equal(StoredFileKind.File, result.Kind);
        s3.Verify(x => x.GetObjectMetadataAsync(
            It.Is<GetObjectMetadataRequest>(r => r.BucketName == "attachments"),
            It.IsAny<CancellationToken>()), Times.Once);
    }
    
    private sealed class NonSeekableReadStream(byte[] data) : Stream
    {
        private readonly MemoryStream inner = new(data);
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }
        public override void Flush() => inner.Flush();
        public override int Read(byte[] buffer, int offset, int count) =>
            inner.Read(buffer, offset, count);
        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();
        public override void SetLength(long value) =>
            throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                inner.Dispose();
            base.Dispose(disposing);
        }
    }
}