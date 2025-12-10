namespace Analysis.Service.Abstractions;

public interface IPlagiarismDetector
{
    Task<bool> IsPlagiarizedAsync(
        string assignmentId,
        string studentId,
        string fileSha256,
        CancellationToken ct);
}
