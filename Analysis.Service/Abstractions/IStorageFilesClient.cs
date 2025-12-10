namespace Analysis.Service.Abstractions;

public interface IStorageFilesClient
{
    Task<(byte[] Data, string FileName, string ContentType, string Sha256)> GetFileAsync(
        string fileId,
        CancellationToken ct);

}
