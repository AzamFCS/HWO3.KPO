using Analysis.Service.Contracts;
using Gateway.API.Options;
using Storage.Service.Contracts;

namespace Gateway.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGatewayServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<GrpcEndpointsOptions>(configuration.GetSection(GrpcEndpointsOptions.SectionName));

        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        var grpc = configuration.GetSection(GrpcEndpointsOptions.SectionName).Get<GrpcEndpointsOptions>()
                   ?? new GrpcEndpointsOptions();

        services.AddGrpcClient<StorageService.StorageServiceClient>(o =>
        {
            o.Address = new Uri(grpc.Storage);
        })
        .ConfigureChannel(o =>
        {
            o.MaxReceiveMessageSize = 50 * 1024 * 1024; // 50 MB
            o.MaxSendMessageSize = 50 * 1024 * 1024;    // 50 MB
        });


        services.AddGrpcClient<AnalysisService.AnalysisServiceClient>(o =>
        {
            o.Address = new Uri(grpc.Analysis);
        });

        return services;
    }
}
