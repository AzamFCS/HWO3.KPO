using Analysis.Service.Abstractions;
using Analysis.Service.Data;
using Analysis.Service.Data.Entities;
using Analysis.Service.Domain;
using Analysis.Service.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Analysis.Service.Logic.Reports;

public sealed class ReportService : IReportService
{
    private readonly AnalysisDbContext _db;

    public ReportService(AnalysisDbContext db)
    {
        _db = db;
    }

    public async Task<Report> CreateReportAsync(Guid workId, ReportType type, CancellationToken ct)
    {
        var entity = new ReportEntity
        {
            Id = Guid.NewGuid(),
            WorkId = workId,
            Type = type.ToString(),
            Status = ReportStatus.Pending.ToString(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Reports.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new Report
        {
            Id = entity.Id,
            WorkId = entity.WorkId,
            Type = type,
            Status = ReportStatus.Pending,
            CreatedAtUtc = entity.CreatedAtUtc
        };
    }

    public async Task SetReportReadyAsync(Guid reportId, string summary, string artifactUri, string payloadJson, CancellationToken ct)
    {
        var entity = await _db.Reports.FirstAsync(x => x.Id == reportId, ct);

        entity.Status = ReportStatus.Ready.ToString();
        entity.Summary = summary ?? "";
        entity.ArtifactUri = artifactUri ?? "";
        entity.PayloadJson = payloadJson ?? "";

        await _db.SaveChangesAsync(ct);
    }

    public async Task SetReportFailedAsync(Guid reportId, string summary, CancellationToken ct)
    {
        var entity = await _db.Reports.FirstAsync(x => x.Id == reportId, ct);

        entity.Status = ReportStatus.Failed.ToString();
        entity.Summary = summary ?? "Report generation failed.";

        await _db.SaveChangesAsync(ct);
    }
}
