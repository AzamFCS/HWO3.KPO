namespace Gateway.API.Contracts.Responses;

public sealed class WorkReportsResponse
{
    public string WorkId { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsPlagiarized { get; set; }

    public IReadOnlyList<ReportResponse> Reports { get; set; } = Array.Empty<ReportResponse>();
}

public sealed class ReportResponse
{
    public string ReportId { get; set; } = "";
    public string Type { get; set; } = "";
    public string Status { get; set; } = "";
    public string Summary { get; set; } = "";
    public string ArtifactUri { get; set; } = "";
    public string PayloadJson { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
}
