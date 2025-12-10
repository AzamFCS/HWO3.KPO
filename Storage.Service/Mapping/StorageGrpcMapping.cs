using Google.Protobuf.WellKnownTypes;
using Storage.Service.Domain;
using Storage.Service.Contracts;

namespace Storage.Service.Mapping;

public static class StorageGrpcMapping
{
    public static FileMeta ToGrpc(this FileDescriptor d)
    {
        return new FileMeta
        {
            FileId = d.FileId,
            FileName = d.FileName ?? "",
            ContentType = d.ContentType ?? "application/octet-stream",
            SizeBytes = d.SizeBytes,
            Sha256 = d.Sha256 ?? "",
            CreatedAt = Timestamp.FromDateTime(DateTime.SpecifyKind(d.CreatedAtUtc, DateTimeKind.Utc)),
            Bucket = d.Bucket ?? "",
            ObjectKey = d.ObjectKey ?? ""
        };
    }
}
