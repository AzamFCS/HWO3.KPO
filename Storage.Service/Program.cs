using Amazon.S3;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Options;
using Storage.Service.Abstractions;
using Storage.Service.Abtractions;
using Storage.Service.Infrastructure;
using Storage.Service.Infrastructure.Local;
using Storage.Service.Infrastructure.S3;
using Storage.Service.Options;
using Storage.Service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5002, listen => listen.Protocols = HttpProtocols.Http2);

});

builder.Services.AddGrpc(o =>
{
    o.MaxReceiveMessageSize = 50 * 1024 * 1024; // 50 MB
    o.MaxSendMessageSize = 50 * 1024 * 1024;    // 50 MB
});


builder.Services.AddHealthChecks();


builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));
builder.Services.Configure<LocalOptions>(builder.Configuration.GetSection("Local"));
builder.Services.Configure<S3Options>(builder.Configuration.GetSection("S3"));

builder.Services.AddSingleton<IHashService, Sha256HashService>();

builder.Services.AddSingleton<IAmazonS3>(sp =>
{
    var s3Opts = sp.GetRequiredService<IOptions<S3Options>>().Value;

    var config = new AmazonS3Config();

    if (!string.IsNullOrWhiteSpace(s3Opts.ServiceUrl))
    {
        config.ServiceURL = s3Opts.ServiceUrl;
        config.ForcePathStyle = s3Opts.ForcePathStyle;
        config.UseHttp = s3Opts.ServiceUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase);
    }

    return new AmazonS3Client(config);
});

builder.Services.AddSingleton<IStorageProvider>(sp =>
{
    var storage = sp.GetRequiredService<IOptions<StorageOptions>>().Value;
    var hash = sp.GetRequiredService<IHashService>();

    if (string.Equals(storage.Provider, "S3", StringComparison.OrdinalIgnoreCase))
    {
        var s3 = sp.GetRequiredService<IAmazonS3>();
        var s3Opts = sp.GetRequiredService<IOptions<S3Options>>().Value;
        return new S3StorageProvider(s3, s3Opts, hash);
    }

    var localOpts = sp.GetRequiredService<IOptions<LocalOptions>>().Value;
    return new LocalStorageProvider(localOpts, hash);
});

var app = builder.Build();

app.MapHealthChecks("/health");

app.MapGrpcService<StorageGrpcService>();

app.MapGet("/", () => "Storage gRPC service is running.");

app.Run();
