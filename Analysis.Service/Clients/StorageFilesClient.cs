using Analysis.Service.Abstractions;
using Storage.Service.Contracts;

namespace Analysis.Service.Clients;

public sealed class StorageFilesClient : IStorageFilesClient
{
    private readonly StorageService.StorageServiceClient _client;

    public StorageFilesClient(StorageService.StorageServiceClient client)
    {
        _client = client;
    }

    public async Task<(byte[] Data, string FileName, string ContentType, string Sha256)> GetFileAsync(
        string fileId,
        CancellationToken ct)
    {
        var res = await _client.GetFileAsync(new GetFileRequest { FileId = fileId }, cancellationToken: ct);

        var meta = res.Meta;

        return (
            res.Data.ToByteArray(),
            meta?.FileName ?? "",
            meta?.ContentType ?? "application/octet-stream",
            meta?.Sha256 ?? ""
        );
    }
}
