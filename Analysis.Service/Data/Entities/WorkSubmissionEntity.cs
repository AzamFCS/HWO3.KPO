namespace Analysis.Service.Data.Entities;

public sealed class WorkSubmissionEntity
{
    public Guid Id { get; set; }

    public string StudentId { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string Group { get; set; } = "";

    public string AssignmentId { get; set; } = "";
    public string AssignmentTitle { get; set; } = "";

    public string FileId { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    public string FileSha256 { get; set; } = "";

    public DateTime SubmittedAtUtc { get; set; }

    public string Status { get; set; } = "Analyzing";
    public bool IsPlagiarized { get; set; }

    public ICollection<ReportEntity> Reports { get; set; } = new List<ReportEntity>();
}
