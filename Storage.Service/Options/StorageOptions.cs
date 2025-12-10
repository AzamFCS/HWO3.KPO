namespace Storage.Service.Options;

public sealed class StorageOptions
{
    /// <summary>
    /// "Local" или "S3"
    /// </summary>
    public string Provider { get; set; } = "Local";
}
