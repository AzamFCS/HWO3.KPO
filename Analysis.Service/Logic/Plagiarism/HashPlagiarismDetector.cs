using Analysis.Service.Abstractions;
using Analysis.Service.Data;
using Microsoft.EntityFrameworkCore;

namespace Analysis.Service.Logic.Plagiarism;

public sealed class HashPlagiarismDetector : IPlagiarismDetector
{
    private readonly AnalysisDbContext _db;

    public HashPlagiarismDetector(AnalysisDbContext db)
    {
        _db = db;
    }

    public Task<bool> IsPlagiarizedAsync(string assignmentId, string studentId, string fileSha256, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(fileSha256))
        {
            return Task.FromResult(false);
        } 

        return _db.WorkSubmissions.AnyAsync(x => x.AssignmentId == assignmentId && x.FileSha256 == fileSha256 && x.StudentId != studentId, ct);
    }
}
