using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;

using Analysis.Service.Abstractions;
using Analysis.Service.Clients;
using Analysis.Service.Data;
using Analysis.Service.Logic.Plagiarism;
using Analysis.Service.Logic.Reports;
using Analysis.Service.Logic.WordCloud;
using Analysis.Service.Services;

using Storage.Service.Contracts;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5003, listen =>
    {
        listen.Protocols = HttpProtocols.Http2;
    });
});

builder.Services.AddGrpc(o =>
{
    o.MaxReceiveMessageSize = 50 * 1024 * 1024; // 50 MB
    o.MaxSendMessageSize = 50 * 1024 * 1024;
});

builder.Services.AddScoped<IWordCloudService, WordCloudService>();

builder.Services.AddHealthChecks();

builder.Services.AddDbContext<AnalysisDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("AnalysisDb");
    opt.UseNpgsql(cs);
});

builder.Services.Configure<WordCloudOptions>(
    builder.Configuration.GetSection(WordCloudOptions.SectionName));

var storageAddr = builder.Configuration["Grpc:Storage"] ?? "http://localhost:5002";

builder.Services.AddGrpcClient<StorageService.StorageServiceClient>(o =>
{
    o.Address = new Uri(storageAddr);
})
.ConfigureChannel(o =>
{
    o.MaxReceiveMessageSize = 50 * 1024 * 1024;
    o.MaxSendMessageSize = 50 * 1024 * 1024;
});

builder.Services.AddScoped<IStorageFilesClient, StorageFilesClient>();
builder.Services.AddScoped<IPlagiarismDetector, HashPlagiarismDetector>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IWordCloudService, WordCloudService>(); 

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AnalysisDbContext>();
    db.Database.Migrate();
}

app.MapHealthChecks("/health");

app.MapGrpcService<AnalysisGrpcService>();

app.MapGet("/", () => "Analysis gRPC service is running.");

app.Run();
