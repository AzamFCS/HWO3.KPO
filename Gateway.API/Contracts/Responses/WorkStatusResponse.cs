namespace Gateway.API.Contracts.Responses;

public sealed class WorkStatusResponse
{
    public string WorkId { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsPlagiarized { get; set; }
}
