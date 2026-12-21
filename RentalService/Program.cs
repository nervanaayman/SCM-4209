
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using RentalService.Security;
using RentalService.WebSockets;
using SoapCore;
using RentalService.Soap;
using Grpc.Net.Client;
using CreditsService;
using RentalService.Data;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new Exception("JWT Key is missing.");

builder.Services.AddSingleton<JwtService>();

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSoapCore();

builder.Services.AddSingleton<
    IAvailabilitySoapService,
    AvailabilitySoapService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<TransactionStore>();

// Read CreditsService address from configuration
var creditsAddress = builder.Configuration["CreditsService:Address"]
    ?? "http://localhost:5103";

builder.Services.AddSingleton<GrpcChannel>(_ =>
    GrpcChannel.ForAddress(creditsAddress)
);

builder.Services.AddSingleton<Credits.CreditsClient>(provider =>
{
    var channel = provider.GetRequiredService<GrpcChannel>();
    return new Credits.CreditsClient(channel);
});

builder.Services.AddSingleton<RentalService.WebSockets.WebSocketManager>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseWebSockets();

app.Map("/ws", async context =>
{
    if (context.WebSockets.IsWebSocketRequest)
    {
        var socket = await context.WebSockets.AcceptWebSocketAsync();

        var manager = context.RequestServices
            .GetRequiredService<RentalService.WebSockets.WebSocketManager>();

        await manager.HandleClientAsync(socket);
    }
    else
    {
        context.Response.StatusCode = 400;
    }
});

SoapCore.SoapEndpointExtensions.UseSoapEndpoint<IAvailabilitySoapService>(
    (Microsoft.AspNetCore.Builder.IApplicationBuilder)app,
    "/AvailabilityService.svc",
    new SoapEncoderOptions(),
    SoapSerializer.XmlSerializer);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Rental API v1"
        );
    });
}

app.MapControllers();

app.Run();
