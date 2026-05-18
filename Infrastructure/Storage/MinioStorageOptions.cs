namespace Infrastructure.Storage;

public sealed class MinioStorageOptions
{
    public string Endpoint { get; set; }
    public string AccessKey { get; set; }
    public string SecretKey { get; set; }
    public string Bucket { get; set; }
    public string Region { get; set; }
    public bool ForcePathStyle { get; set; }
    public string PublicBaseUrl { get; set; }
    public long MaxFileBytes { get; set; }  = 2147483648;
    public int PresignedTtlSeconds { get; set; } = 86400;
    public string EffectiveSigningEndpoint =>
        string.IsNullOrWhiteSpace(PublicBaseUrl) ? Endpoint : PublicBaseUrl.TrimEnd('/');
}