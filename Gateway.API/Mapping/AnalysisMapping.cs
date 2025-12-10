using Analysis.Service.Contracts;
using Gateway.API.Contracts.Responses;

namespace Gateway.API.Mapping;

public static class AnalysisMapping
{
    public static string ToHttpStatus(this WorkStatus status) => status.ToString();

    public static WorkStatusResponse ToHttp(this GetWorkStatusResponse res)
    {
        return new WorkStatusResponse
        {
            WorkId = res.WorkId,
            Status = res.Status.ToHttpStatus(),
            IsPlagiarized = res.IsPlagiarized
        };
    }

    public static WorkReportsResponse ToHttp(this GetWorkReportsResponse res)
    {
        var reports = res.Reports.Select(r =>
        {
            var created = r.CreatedAt?.ToDateTime().ToUniversalTime() ?? DateTime.UtcNow;

            return new ReportResponse
            {
                ReportId = r.ReportId,
                Type = r.Type.ToString(),
                Status = r.Status.ToString(),
                Summary = r.Summary,
                ArtifactUri = r.ArtifactUri,
                PayloadJson = r.PayloadJson,
                CreatedAtUtc = created
            };
        }).ToList();

        return new WorkReportsResponse
        {
            WorkId = res.WorkId,
            Status = res.Status.ToString(),
            IsPlagiarized = res.IsPlagiarized,
            Reports = reports
        };
    }
}
