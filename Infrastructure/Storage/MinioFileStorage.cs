using Amazon.S3;
using Amazon.S3.Model;
using ApplicationLayer.Files;
using Microsoft.Extensions.Options;
using PutObjectRequest = Amazon.S3.Model.PutObjectRequest;

namespace Infrastructure.Storage;

public sealed class MinioFileStorage(IAmazonS3 s3, IOptions<MinioStorageOptions> options) : IFileStorage
{
    private readonly MinioStorageOptions options = options.Value;

    public async Task<StoredFile> SaveAsync(
        Stream content,
        string originalFileName,
        string contentType,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (string.IsNullOrWhiteSpace(originalFileName))
            throw new ArgumentException("File name is required.", nameof(originalFileName));
        if (string.IsNullOrWhiteSpace(contentType))
            contentType = "application/octet-stream";
        long size = content.CanSeek ? content.Length : 0;
        if (size > 0 && size > options.MaxFileBytes)
            throw new InvalidOperationException($"File is too large. Max allowed is {options.MaxFileBytes} bytes.");
        await EnsureBucketExists(ct);
        string ext = Path.GetExtension(originalFileName);
        string objectKey = $"{Guid.NewGuid():N}{ext}";
        if (content.CanSeek)
            content.Position = 0;
        var put = new PutObjectRequest
        {
            BucketName = options.Bucket,
            Key = objectKey,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false
        };
        await s3.PutObjectAsync(put, ct);

        if (size == 0)
        {
            var meta = await s3.GetObjectMetadataAsync(new GetObjectMetadataRequest
            {
                BucketName = options.Bucket,
                Key = objectKey
            }, ct);
            size = meta.ContentLength;
            if (size > options.MaxFileBytes)
                throw new InvalidOperationException($"File is too large. Max allowed is {options.MaxFileBytes} bytes.");
        }
        StoredFileKind kind = ResolveKind(contentType, originalFileName);
        string src = string.IsNullOrWhiteSpace(options.PublicBaseUrl)
            ? objectKey
            : $"{options.PublicBaseUrl.TrimEnd('/')}/{objectKey}";
        return new StoredFile(src, size, contentType, kind);
    }
    private async Task EnsureBucketExists(CancellationToken ct)
    {
        try
        {
            await s3.HeadBucketAsync(new HeadBucketRequest
            {
                BucketName = options.Bucket
            }, ct);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            await s3.PutBucketAsync(new PutBucketRequest
            {
                BucketName = options.Bucket,
                UseClientRegion = true
            }, ct);
        }
    }
    private static StoredFileKind ResolveKind(string contentType, string originalFileName)
    {
        if (contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            return StoredFileKind.Image;
        string ext = Path.GetExtension(originalFileName).ToLowerInvariant();
        return ext is ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp" or ".bmp"
            ? StoredFileKind.Image
            : StoredFileKind.File;
    }
}