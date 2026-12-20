using Microsoft.AspNetCore.Server.Kestrel.Core;
using CreditsService.Data;
using CreditsService.Services;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5102, listen =>
    {
        listen.Protocols = HttpProtocols.Http1;
    });

    options.ListenLocalhost(5103, listen =>
    {
        listen.Protocols = HttpProtocols.Http2;
    });
});
builder.Services.AddSingleton<ResourceStore>();

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();
app.MapGet("/test-resources", (ResourceStore store) =>
{
    return Results.Ok(store.Resources);
});

// Configure the HTTP request pipeline.
app.MapGrpcService<CreditsGrpcService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
