namespace Gateway.API.Options;

public sealed class GrpcEndpointsOptions
{
    public const string SectionName = "Grpc";

    public string Storage { get; set; } = "";
    public string Analysis { get; set; } = "";
}
