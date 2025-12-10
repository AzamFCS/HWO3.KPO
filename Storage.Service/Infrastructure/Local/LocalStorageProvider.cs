using System.Text.Json;
using Storage.Service.Abstractions;
using Storage.Service.Abtractions;
using Storage.Service.Domain;

namespace Storage.Service.Infrastructure.Local;

public sealed class LocalStorageProvider : IStorageProvider
{
    private readonly LocalOptions _options;
    private readonly IHashService _hash;

    public LocalStorageProvider(LocalOptions options, IHashService hash)
    {
        _options = options;
        _hash = hash;
    }

    private string FilesDir => Path.Combine(_options.RootPath, "files");
    private string MetaDir => Path.Combine(_options.RootPath, "meta");

    public async Task<FileDescriptor> StoreAsync(byte[] data, string fileName, string contentType, CancellationToken ct)
    {
        Directory.CreateDirectory(FilesDir);
        Directory.CreateDirectory(MetaDir);

        var fileId = Guid.NewGuid().ToString("N");
        var sha = _hash.ComputeSha256(data);

        var created = DateTime.UtcNow;

        var descriptor = new FileDescriptor
        {
            FileId = fileId,
            FileName = fileName,
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
            SizeBytes = data.LongLength,
            Sha256 = sha,
            CreatedAtUtc = created
        };

        var filePath = GetFilePath(fileId);
        var metaPath = GetMetaPath(fileId);

        await File.WriteAllBytesAsync(filePath, data, ct);

        var meta = new LocalMetaModel
        {
            FileId = descriptor.FileId,
            FileName = descriptor.FileName,
            ContentType = descriptor.ContentType,
            SizeBytes = descriptor.SizeBytes,
            Sha256 = descriptor.Sha256,
            CreatedAtUtc = descriptor.CreatedAtUtc
        };

        var json = JsonSerializer.Serialize(meta, LocalMetaJson.Options);
        await File.WriteAllTextAsync(metaPath, json, ct);

        return descriptor;
    }

    public async Task<(byte[] Data, FileDescriptor Meta)> GetAsync(string fileId, CancellationToken ct)
    {
        var meta = await GetMetaAsync(fileId, ct);
        var filePath = GetFilePath(fileId);

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"File content not found: {fileId}");

        var data = await File.ReadAllBytesAsync(filePath, ct);
        return (data, meta);
    }

    public async Task<FileDescriptor> GetMetaAsync(string fileId, CancellationToken ct)
    {
        var metaPath = GetMetaPath(fileId);
        if (!File.Exists(metaPath))
            throw new FileNotFoundException($"File meta not found: {fileId}");

        var json = await File.ReadAllTextAsync(metaPath, ct);
        var meta = JsonSerializer.Deserialize<LocalMetaModel>(json, LocalMetaJson.Options)
                   ?? throw new InvalidOperationException("Invalid meta json");

        return new FileDescriptor
        {
            FileId = meta.FileId,
            FileName = meta.FileName,
            ContentType = meta.ContentType,
            SizeBytes = meta.SizeBytes,
            Sha256 = meta.Sha256,
            CreatedAtUtc = meta.CreatedAtUtc
        };
    }

    public Task<bool> DeleteAsync(string fileId, CancellationToken ct)
    {
        var filePath = GetFilePath(fileId);
        var metaPath = GetMetaPath(fileId);

        var deleted = false;

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            deleted = true;
        }

        if (File.Exists(metaPath))
        {
            File.Delete(metaPath);
            deleted = true;
        }

        return Task.FromResult(deleted);
    }

    private string GetFilePath(string fileId) => Path.Combine(FilesDir, fileId + ".bin");
    private string GetMetaPath(string fileId) => Path.Combine(MetaDir, fileId + ".json");

    private sealed class LocalMetaModel
    {
        public string FileId { get; set; } = "";
        public string FileName { get; set; } = "";
        public string ContentType { get; set; } = "";
        public long SizeBytes { get; set; }
        public string Sha256 { get; set; } = "";
        public DateTime CreatedAtUtc { get; set; }
    }

    private static class LocalMetaJson
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }
}
