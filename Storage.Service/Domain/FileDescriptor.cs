namespace Storage.Service.Domain;

public sealed class FileDescriptor
{
    public string FileId { get; init; } = Guid.NewGuid().ToString("N");
    public string FileName { get; init; } = "";
    public string ContentType { get; init; } = "application/octet-stream";
    public long SizeBytes { get; init; }
    public string Sha256 { get; init; } = "";
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    public string? Bucket { get; init; }
    public string? ObjectKey { get; init; }
}
