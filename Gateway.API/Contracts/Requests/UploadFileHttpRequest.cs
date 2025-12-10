using Microsoft.AspNetCore.Mvc;

namespace Gateway.API.Contracts.Requests;

public sealed class UploadFileHttpRequest
{
    [FromForm(Name = "file")]
    public IFormFile File { get; set; } = default!;
}
