using Grpc.Core;
using Storage.Service.Abstractions;
using Storage.Service.Abtractions;
using Storage.Service.Contracts;
using Storage.Service.Mapping;

namespace Storage.Service.Services;

public sealed class StorageGrpcService : StorageService.StorageServiceBase
{
    private readonly IStorageProvider _provider;

    public StorageGrpcService(IStorageProvider provider)
    {
        _provider = provider;
    }

    public override async Task<StoreFileResponse> StoreFile(StoreFileRequest request, ServerCallContext context)
    {
        if (request.Data == null || request.Data.Length == 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "File data is empty."));
        }
            

        var meta = await _provider.StoreAsync(
            request.Data.ToByteArray(),
            request.FileName ?? "",
            request.ContentType ?? "application/octet-stream",
            context.CancellationToken);

        return new StoreFileResponse
        {
            Meta = meta.ToGrpc()
        };
    }

    public override async Task<GetFileResponse> GetFile(GetFileRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.FileId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "FileId is required."));
        }
            

        try
        {
            var (data, meta) = await _provider.GetAsync(request.FileId, context.CancellationToken);

            return new GetFileResponse
            {
                Data = Google.Protobuf.ByteString.CopyFrom(data),
                Meta = meta.ToGrpc()
            };
        }
        catch (FileNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "File not found."));
        }
    }

    public override async Task<FileMeta> GetFileMeta(GetFileMetaRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.FileId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "FileId is required."));
        }
            
        try
        {
            var meta = await _provider.GetMetaAsync(request.FileId, context.CancellationToken);
            return meta.ToGrpc();
        }
        catch (FileNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "File meta not found."));
        }
    }

    public override async Task<DeleteFileResponse> DeleteFile(DeleteFileRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.FileId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "FileId is required."));
        }
            

        var deleted = await _provider.DeleteAsync(request.FileId, context.CancellationToken);
        return new DeleteFileResponse { Deleted = deleted };
    }
}
