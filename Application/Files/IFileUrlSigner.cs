namespace ApplicationLayer.Files;

public interface IFileUrlSigner
{
    Task<string> GetReadUrlAsync(string objectKey, CancellationToken ct);
}