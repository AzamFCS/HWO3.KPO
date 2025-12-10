using System;
using Analysis.Service.Abstractions;
using Analysis.Service.Contracts;
using Analysis.Service.Data;
using Analysis.Service.Domain;
using Analysis.Service.Mapping;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

using DomainWorkStatus = Analysis.Service.Domain.Enums.WorkStatus;
using ReportType = Analysis.Service.Domain.Enums.ReportType;

namespace Analysis.Service.Services;

public sealed class AnalysisGrpcService : AnalysisService.AnalysisServiceBase
{
    private readonly AnalysisDbContext _db;
    private readonly IPlagiarismDetector _plagiarism;
    private readonly IReportService _reports;
    private readonly IWordCloudService _wordCloud;

    public AnalysisGrpcService(
        AnalysisDbContext db,
        IPlagiarismDetector plagiarism,
        IReportService reports,
        IWordCloudService wordCloud)
    {
        _db = db;
        _plagiarism = plagiarism;
        _reports = reports;
        _wordCloud = wordCloud;
    }

    public override async Task<SubmitWorkResponse> SubmitWork(SubmitWorkRequest request, ServerCallContext context)
    {
        if (request.Student == null || request.Assignment == null)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Student and Assignment are required."));
        }

        if (string.IsNullOrWhiteSpace(request.FileId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "FileId is required."));
        }

        var ct = context.CancellationToken;

        var workId = Guid.NewGuid();

        var isPlagiarized = await _plagiarism.IsPlagiarizedAsync(
            request.Assignment.AssignmentId ?? "",
            request.Student.StudentId ?? "",
            request.FileSha256 ?? "",
            ct);

        var submittedAt = DateTime.UtcNow;

        var domain = new WorkSubmission
        {
            Id = workId,

            StudentId = request.Student.StudentId ?? "",
            StudentName = request.Student.FullName ?? "",
            Group = request.Student.Group ?? "",

            AssignmentId = request.Assignment.AssignmentId ?? "",
            AssignmentTitle = request.Assignment.Title ?? "",

            FileId = request.FileId ?? "",
            OriginalFileName = request.OriginalFileName ?? "",
            FileSha256 = request.FileSha256 ?? "",

            SubmittedAtUtc = submittedAt,
            Status = DomainWorkStatus.Ready,
            IsPlagiarized = isPlagiarized
        };

        _db.WorkSubmissions.Add(domain.ToEntity());

        var plagiarismReport = await _reports.CreateReportAsync(workId, ReportType.Plagiarism, ct);

        await _reports.SetReportReadyAsync(
            plagiarismReport.Id,
            isPlagiarized ? "Plagiarism detected by hash match." : "No plagiarism by hash match.",
            artifactUri: "",
            payloadJson: "",
            ct);

        var wordCloudReport = await _reports.CreateReportAsync(workId, ReportType.WordCloud, ct);

        try
        {
            var payloadJson = await _wordCloud.GenerateWordCloudAsync(workId, ct);

            await _reports.SetReportReadyAsync(
                wordCloudReport.Id,
                "Word cloud generated.",
                artifactUri: "",
                payloadJson: payloadJson ?? "",
                ct);
        }
        catch (Exception ex)
        {
            await _reports.SetReportFailedAsync(
                wordCloudReport.Id,
                ex.Message,
                ct);
        }

        await _db.SaveChangesAsync(ct);

        return new SubmitWorkResponse
        {
            WorkId = workId.ToString(),
            Status = domain.Status.ToGrpc(),
            IsPlagiarized = isPlagiarized,
            SubmittedAt = Timestamp.FromDateTime(DateTime.SpecifyKind(submittedAt, DateTimeKind.Utc))
        };
    }

    public override async Task<GetWorkStatusResponse> GetWorkStatus(GetWorkStatusRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.WorkId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "WorkId is required."));
        }

        if (!Guid.TryParse(request.WorkId, out var id))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "WorkId is invalid."));
        }

        var ct = context.CancellationToken;

        var entity = await _db.WorkSubmissions.FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Work not found."));
        }

        var status = System.Enum.TryParse<DomainWorkStatus>(entity.Status, true, out var s) ? s : DomainWorkStatus.Analyzing;

        return new GetWorkStatusResponse
        {
            WorkId = entity.Id.ToString(),
            Status = status.ToGrpc(),
            IsPlagiarized = entity.IsPlagiarized
        };
    }

    public override async Task<GetWorkReportsResponse> GetWorkReports(GetWorkReportsRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.WorkId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "WorkId is required."));
        }

        if (!Guid.TryParse(request.WorkId, out var id))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "WorkId is invalid."));
        }

        var ct = context.CancellationToken;

        var work = await _db.WorkSubmissions.FirstOrDefaultAsync(x => x.Id == id, ct);

        if (work == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Work not found."));
        }

        var reports = await _db.Reports
            .Where(r => r.WorkId == id)
            .OrderBy(r => r.CreatedAtUtc)
            .ToListAsync(ct);

        var status = System.Enum.TryParse<DomainWorkStatus>(work.Status, true, out var s) ? s : DomainWorkStatus.Analyzing;

        var res = new GetWorkReportsResponse
        {
            WorkId = work.Id.ToString(),
            Status = status.ToGrpc(),
            IsPlagiarized = work.IsPlagiarized
        };

        res.Reports.AddRange(reports.Select(r => r.ToGrpc()));

        return res;
    }
}
