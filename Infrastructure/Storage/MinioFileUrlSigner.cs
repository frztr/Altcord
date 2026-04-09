using Amazon.S3;
using Amazon.S3.Model;
using ApplicationLayer.Files;
using Microsoft.Extensions.Options;

namespace Infrastructure.Storage;

public sealed class MinioFileUrlSigner(
    IAmazonS3 s3,
    IOptions<MinioStorageOptions> options
) : IFileUrlSigner
{
    private readonly MinioStorageOptions _options = options.Value;

    public Task<string> GetReadUrlAsync(string objectKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(objectKey))
            throw new ArgumentException("Object key is required.", nameof(objectKey));
        
        var endpointUri = new Uri(_options.EffectiveSigningEndpoint);
        
        var req = new GetPreSignedUrlRequest
        {
            BucketName = _options.Bucket,
            Key = objectKey,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddSeconds(_options.PresignedTtlSeconds),
            Protocol = endpointUri.Scheme == Uri.UriSchemeHttps ? Protocol.HTTPS : Protocol.HTTP
        };
        string url = s3.GetPreSignedURL(req);
        return Task.FromResult(url);
    }
}