using Microsoft.AspNetCore.Mvc;

namespace Gateway.API.Contracts.Requests;

public sealed class SubmitWorkHttpRequest
{
    [FromForm(Name = "studentId")]
    public string StudentId { get; set; } = "";

    [FromForm(Name = "fullName")]
    public string FullName { get; set; } = "";

    [FromForm(Name = "group")]
    public string Group { get; set; } = "";

    [FromForm(Name = "assignmentId")]
    public string AssignmentId { get; set; } = "";

    [FromForm(Name = "assignmentTitle")]
    public string AssignmentTitle { get; set; } = "";

    [FromForm(Name = "file")]
    public IFormFile File { get; set; } = default!;
}
