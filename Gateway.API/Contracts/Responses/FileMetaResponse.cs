namespace Gateway.API.Contracts.Responses;

public sealed class FileMetaResponse
{
    public string FileId { get; set; } = "";
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long SizeBytes { get; set; }
    public string Sha256 { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }

    public string Bucket { get; set; } = "";
    public string ObjectKey { get; set; } = "";
}
