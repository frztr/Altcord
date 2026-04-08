namespace ApplicationLayer.Files;

public sealed record StoredFile(
    string Src,
    long Size,
    string ContentType,
    StoredFileKind Kind
);