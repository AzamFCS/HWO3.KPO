using Analysis.Service.Domain;
using Analysis.Service.Domain.Enums;

namespace Analysis.Service.Abstractions;

public interface IReportService
{
    Task<Report> CreateReportAsync(Guid workId, ReportType type, CancellationToken ct);
    Task SetReportReadyAsync(Guid reportId, string summary, string artifactUri, string payloadJson, CancellationToken ct);
    Task SetReportFailedAsync(Guid reportId, string summary, CancellationToken ct);
}
