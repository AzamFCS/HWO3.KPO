using Gateway.API.Contracts.Requests;
using Gateway.API.Mapping;
using Microsoft.AspNetCore.Mvc;
using Storage.Service.Contracts;

namespace Gateway.API.Controllers;

[ApiController]
[Route("api/v1/storage")]
public sealed class StorageController : ControllerBase
{
    private readonly StorageService.StorageServiceClient _storage;

    public StorageController(StorageService.StorageServiceClient storage)
    {
        _storage = storage;
    }

    [HttpPost("files")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] UploadFileHttpRequest req, CancellationToken ct)
    {
        if (req.File == null || req.File.Length == 0)
            return BadRequest("File is required.");

        await using var ms = new MemoryStream();
        await req.File.CopyToAsync(ms, ct);

        var storeRes = await _storage.StoreFileAsync(new StoreFileRequest
        {
            Data = Google.Protobuf.ByteString.CopyFrom(ms.ToArray()),
            FileName = req.File.FileName,
            ContentType = req.File.ContentType ?? "application/octet-stream"
        }, cancellationToken: ct);

        return Ok(storeRes.Meta.ToHttp());
    }

    [HttpGet("files/{fileId}/meta")]
    public async Task<IActionResult> GetMeta(string fileId, CancellationToken ct)
    {
        var meta = await _storage.GetFileMetaAsync(new GetFileMetaRequest { FileId = fileId }, cancellationToken: ct);
        return Ok(meta.ToHttp());
    }

    [HttpGet("files/{fileId}")]
    public async Task<IActionResult> Download(string fileId, CancellationToken ct)
    {
        var res = await _storage.GetFileAsync(new GetFileRequest { FileId = fileId }, cancellationToken: ct);

        var bytes = res.Data.ToByteArray();
        var fileName = res.Meta?.FileName ?? "file.bin";
        var contentType = res.Meta?.ContentType ?? "application/octet-stream";

        return File(bytes, contentType, fileName);
    }

    [HttpDelete("files/{fileId}")]
    public async Task<IActionResult> Delete(string fileId, CancellationToken ct)
    {
        var res = await _storage.DeleteFileAsync(new DeleteFileRequest { FileId = fileId }, cancellationToken: ct);
        return Ok(new { res.Deleted });
    }
}
