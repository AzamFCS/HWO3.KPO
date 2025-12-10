using Amazon.S3;
using Amazon.S3.Model;
using Storage.Service.Abstractions;
using Storage.Service.Abtractions;
using Storage.Service.Domain;

namespace Storage.Service.Infrastructure.S3;

public sealed class S3StorageProvider : IStorageProvider
{
    private readonly IAmazonS3 _s3;
    private readonly S3Options _options;
    private readonly IHashService _hash;

    public S3StorageProvider(IAmazonS3 s3, S3Options options, IHashService hash)
    {
        _s3 = s3;
        _options = options;
        _hash = hash;
    }

    public async Task<FileDescriptor> StoreAsync(byte[] data, string fileName, string contentType, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.BucketName))
        {
            throw new InvalidOperationException("S3 bucket is not configured.");
        }
            

        var fileId = Guid.NewGuid().ToString("N");

        var objectKey = string.IsNullOrWhiteSpace(_options.Prefix) ? fileId : $"{_options.Prefix.TrimEnd('/')}/{fileId}";

        var sha256 = _hash.ComputeSha256(data);

        await using var ms = new MemoryStream(data);

        var request = new PutObjectRequest
        {
            BucketName = _options.BucketName,
            Key = objectKey,
            InputStream = ms,
            ContentType = string.IsNullOrWhiteSpace(contentType)
                ? "application/octet-stream"
                : contentType
        };

        await _s3.PutObjectAsync(request, ct);

        return new FileDescriptor
        {
            FileId = fileId,
            FileName = fileName,
            ContentType = string.IsNullOrWhiteSpace(contentType)
                ? "application/octet-stream"
                : contentType,
            SizeBytes = data.LongLength,
            Sha256 = sha256,
            CreatedAtUtc = DateTime.UtcNow,
            Bucket = _options.BucketName,
            ObjectKey = objectKey
        };
    }

    public async Task<(byte[] Data, FileDescriptor Meta)> GetAsync(string fileId, CancellationToken ct)
    {
        var meta = await GetMetaAsync(fileId, ct);
        var objectKey = meta.ObjectKey ?? BuildObjectKey(fileId);

        var get = new GetObjectRequest
        {
            BucketName = _options.BucketName,
            Key = objectKey
        };

        using var res = await _s3.GetObjectAsync(get, ct);
        using var ms = new MemoryStream();
        await res.ResponseStream.CopyToAsync(ms, ct);

        var data = ms.ToArray();

        meta = meta.withSize(data.LongLength);

        return (data, meta);
    }

    public async Task<FileDescriptor> GetMetaAsync(string fileId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.BucketName))
        {
            throw new InvalidOperationException("S3 bucket is not configured.");
        }
            

        var objectKey = BuildObjectKey(fileId);

        var req = new GetObjectMetadataRequest
        {
            BucketName = _options.BucketName,
            Key = objectKey
        };

        var res = await _s3.GetObjectMetadataAsync(req, ct);

        return new FileDescriptor
        {
            FileId = fileId,
            FileName = fileId,
            ContentType = res.Headers.ContentType ?? "application/octet-stream",
            SizeBytes = res.ContentLength,
            Sha256 = string.Empty,
            CreatedAtUtc = res.LastModified.ToUniversalTime(),
            Bucket = _options.BucketName,
            ObjectKey = objectKey
        };
    }

    public async Task<bool> DeleteAsync(string fileId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.BucketName))
        {
            throw new InvalidOperationException("S3 bucket is not configured.");
        }
        var objectKey = BuildObjectKey(fileId);

        var del = new DeleteObjectRequest
        {
            BucketName = _options.BucketName,
            Key = objectKey
        };

        await _s3.DeleteObjectAsync(del, ct);
        return true;
    }

    private string BuildObjectKey(string fileId)
    {
        var prefix = _options.Prefix?.Trim('/');
        return string.IsNullOrWhiteSpace(prefix) ? fileId : $"{prefix}/{fileId}";
    }
}

internal static class FileDescriptorExtensions
{
    public static FileDescriptor withSize(this FileDescriptor meta, long size) =>
        new()
        {
            FileId = meta.FileId,
            FileName = meta.FileName,
            ContentType = meta.ContentType,
            SizeBytes = size,
            Sha256 = meta.Sha256,
            CreatedAtUtc = meta.CreatedAtUtc,
            Bucket = meta.Bucket,
            ObjectKey = meta.ObjectKey
        };
}
