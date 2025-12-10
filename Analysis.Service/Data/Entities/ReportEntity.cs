namespace Analysis.Service.Data.Entities;

public sealed class ReportEntity
{
    public Guid Id { get; set; }
    public Guid WorkId { get; set; }

    public string Type { get; set; } = "";
    public string Status { get; set; } = "Pending";

    public string Summary { get; set; } = "";
    public string ArtifactUri { get; set; } = "";
    public string PayloadJson { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; }

    public WorkSubmissionEntity? Work { get; set; }
}
