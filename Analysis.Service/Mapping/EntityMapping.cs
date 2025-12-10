using Analysis.Service.Data.Entities;
using Analysis.Service.Domain;
using Analysis.Service.Domain.Enums;

namespace Analysis.Service.Mapping;

public static class EntityMapping
{
    public static WorkSubmissionEntity ToEntity(this WorkSubmission d)
    {
        return new WorkSubmissionEntity
        {
            Id = d.Id,
            StudentId = d.StudentId,
            StudentName = d.StudentName,
            Group = d.Group,
            AssignmentId = d.AssignmentId,
            AssignmentTitle = d.AssignmentTitle,
            FileId = d.FileId,
            OriginalFileName = d.OriginalFileName,
            FileSha256 = d.FileSha256,
            SubmittedAtUtc = d.SubmittedAtUtc,
            Status = d.Status.ToString(),
            IsPlagiarized = d.IsPlagiarized
        };
    }

    public static WorkSubmission ToDomain(this WorkSubmissionEntity e)
    {
        var status = Enum.TryParse<WorkStatus>(e.Status, out var s) ? s : WorkStatus.Analyzing;

        return new WorkSubmission
        {
            Id = e.Id,
            StudentId = e.StudentId,
            StudentName = e.StudentName,
            Group = e.Group,
            AssignmentId = e.AssignmentId,
            AssignmentTitle = e.AssignmentTitle,
            FileId = e.FileId,
            OriginalFileName = e.OriginalFileName,
            FileSha256 = e.FileSha256,
            SubmittedAtUtc = e.SubmittedAtUtc,
            Status = status,
            IsPlagiarized = e.IsPlagiarized
        };
    }
}
