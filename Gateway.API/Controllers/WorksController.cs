using Analysis.Service.Contracts;
using Gateway.API.Contracts.Requests;
using Gateway.API.Contracts.Responses;
using Gateway.API.Mapping;
using Microsoft.AspNetCore.Mvc;
using Storage.Service.Contracts;

namespace Gateway.API.Controllers;

[ApiController]
[Route("api/v1/works")]
public sealed class WorksController : ControllerBase
{
    private readonly StorageService.StorageServiceClient _storage;
    private readonly AnalysisService.AnalysisServiceClient _analysis;

    public WorksController(
        StorageService.StorageServiceClient storage,
        AnalysisService.AnalysisServiceClient analysis)
    {
        _storage = storage;
        _analysis = analysis;
    }

    [HttpPost("submit")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<SubmitWorkHttpResponse>> Submit([FromForm] SubmitWorkHttpRequest req, CancellationToken ct)
    {
        if (req.File == null || req.File.Length == 0)
        {
            return BadRequest("File is required.");
        }
           
        await using var ms = new MemoryStream();
        await req.File.CopyToAsync(ms, ct);
        var bytes = ms.ToArray();

        var storeRes = await _storage.StoreFileAsync(new StoreFileRequest
        {
            Data = Google.Protobuf.ByteString.CopyFrom(bytes),
            FileName = req.File.FileName,
            ContentType = req.File.ContentType ?? "application/octet-stream"
        }, cancellationToken: ct);

        var submitRes = await _analysis.SubmitWorkAsync(new SubmitWorkRequest
        {
            Student = new StudentInfo
            {
                StudentId = req.StudentId,
                FullName = req.FullName,
                Group = req.Group
            },
            Assignment = new AssignmentInfo
            {
                AssignmentId = req.AssignmentId,
                Title = req.AssignmentTitle
            },
            FileId = storeRes.Meta.FileId,
            OriginalFileName = req.File.FileName,
            FileSha256 = storeRes.Meta.Sha256
        }, cancellationToken: ct);

        var http = new SubmitWorkHttpResponse
        {
            WorkId = submitRes.WorkId,
            Status = submitRes.Status.ToString(),
            IsPlagiarized = submitRes.IsPlagiarized,
            StoredFile = storeRes.Meta.ToHttp()
        };

        return Ok(http);
    }

    [HttpGet("{workId}/status")]
    public async Task<ActionResult<WorkStatusResponse>> Status(string workId, CancellationToken ct)
    {
        var res = await _analysis.GetWorkStatusAsync(new GetWorkStatusRequest { WorkId = workId }, cancellationToken: ct);
        return Ok(res.ToHttp());
    }

    [HttpGet("{workId}/reports")]
    public async Task<ActionResult<WorkReportsResponse>> Reports(string workId, CancellationToken ct)
    {
        var res = await _analysis.GetWorkReportsAsync(new GetWorkReportsRequest { WorkId = workId }, cancellationToken: ct);
        return Ok(res.ToHttp());
    }
}
