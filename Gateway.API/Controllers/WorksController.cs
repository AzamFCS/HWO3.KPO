using Analysis.Service.Contracts;
using Gateway.API.Contracts.Requests;
using Gateway.API.Contracts.Responses;
using Gateway.API.Mapping;
using Microsoft.AspNetCore.Mvc;
using Storage.Service.Contracts;
using System.Text.Json;
using System.Text;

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

    [HttpGet("{workId}/wordcloud")]
    public async Task<IActionResult> GetWordCloud(string workId, CancellationToken ct)
    {
        var reportsResponse = await _analysis.GetWorkReportsAsync(
            new GetWorkReportsRequest { WorkId = workId },
            cancellationToken: ct);

        var wcReport = reportsResponse.Reports
            .FirstOrDefault(r => r.Type == ReportType.WordCloud);

        if (wcReport is null)
        {
            return NotFound($"Word cloud report for work '{workId}' not found");
        }

        if (wcReport.Status != ReportStatus.Ready)
        {
            return BadRequest($"Word cloud report status is '{wcReport.Status}'");
        }

        var payloadJson = wcReport.PayloadJson;

        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            return BadRequest("Word cloud payload is empty");
        }

        var payload = JsonSerializer.Deserialize<WordCloudPayload>(payloadJson);

        if (payload is null || payload.Words is null || payload.Words.Length == 0)
        {
            return BadRequest("Word cloud has no words");
        }

        var sb = new StringBuilder();
        for (int i = 0; i < payload.Words.Length; i++)
        {
            var w = payload.Words[i];

            if (i > 0)
            {
                sb.Append(',');
            }

            var safeWord = w.Word.Replace(",", " ").Replace(":", " ");

            sb.Append(safeWord);
            sb.Append(':');
            sb.Append(w.Weight);
        }

        var requestBody = new
        {
            format = "png",
            width = 1000,
            height = 800,
            fontScale = 15,
            scale = "linear",
            useWordList = true,
            text = sb.ToString()
        };

        using var http = new HttpClient();

        var httpResponse = await http.PostAsync(
            "https://quickchart.io/wordcloud",
            new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json"),
            ct);

        if (!httpResponse.IsSuccessStatusCode)
        {
            var error = await httpResponse.Content.ReadAsStringAsync(ct);
            return StatusCode(StatusCodes.Status502BadGateway, $"QuickChart error: {(int)httpResponse.StatusCode} {httpResponse.ReasonPhrase}: {error}");
        }

        var pngBytes = await httpResponse.Content.ReadAsByteArrayAsync(ct);

        return File(pngBytes, "image/png");
    }

    private sealed record WordCloudPayload(WordItem[] Words);
    private sealed record WordItem(string Word, int Weight); //такие же, как и в Analysis.Serivice 
}
