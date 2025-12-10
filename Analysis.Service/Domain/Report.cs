using Analysis.Service.Domain.Enums;

namespace Analysis.Service.Domain;

public sealed class Report
{
    public Guid Id { get; init; }
    public Guid WorkId { get; init; }

    public ReportType Type { get; init; }
    public ReportStatus Status { get; set; }

    public string Summary { get; set; } = "";
    public string ArtifactUri { get; set; } = "";
    public string PayloadJson { get; set; } = "";

    public DateTime CreatedAtUtc { get; init; }
}
