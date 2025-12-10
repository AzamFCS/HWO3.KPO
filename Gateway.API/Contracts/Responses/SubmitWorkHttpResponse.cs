namespace Gateway.API.Contracts.Responses;

public sealed class SubmitWorkHttpResponse
{
    public string WorkId { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsPlagiarized { get; set; }

    public FileMetaResponse StoredFile { get; set; } = new();
}
