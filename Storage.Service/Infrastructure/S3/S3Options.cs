namespace Storage.Service.Infrastructure.S3;

public sealed class S3Options
{
    public string BucketName { get; set; } = "";
    public string? Prefix { get; set; }

    public string? ServiceUrl { get; set; }
    public bool ForcePathStyle { get; set; } = true;
}
