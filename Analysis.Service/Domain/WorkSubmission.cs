using Analysis.Service.Domain.Enums;

namespace Analysis.Service.Domain;

public sealed class WorkSubmission
{
    public Guid Id { get; init; }

    public string StudentId { get; init; } = "";
    public string StudentName { get; init; } = "";
    public string Group { get; init; } = "";

    public string AssignmentId { get; init; } = "";
    public string AssignmentTitle { get; init; } = "";

    public string FileId { get; init; } = "";
    public string OriginalFileName { get; init; } = "";
    public string FileSha256 { get; init; } = "";

    public DateTime SubmittedAtUtc { get; init; }

    public WorkStatus Status { get; set; }
    public bool IsPlagiarized { get; set; }
}
