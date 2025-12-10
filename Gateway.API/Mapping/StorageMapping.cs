using Gateway.API.Contracts.Responses;
using Storage.Service.Contracts;

namespace Gateway.API.Mapping;

public static class StorageMapping
{
    public static FileMetaResponse ToHttp(this FileMeta meta)
    {
        var created = meta.CreatedAt?.ToDateTime().ToUniversalTime() ?? DateTime.UtcNow;

        return new FileMetaResponse
        {
            FileId = meta.FileId,
            FileName = meta.FileName,
            ContentType = meta.ContentType,
            SizeBytes = meta.SizeBytes,
            Sha256 = meta.Sha256,
            CreatedAtUtc = created,
            Bucket = meta.Bucket,
            ObjectKey = meta.ObjectKey
        };
    }
}
