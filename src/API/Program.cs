using API.Tools;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using ModelContextProtocol.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(options =>
{
    options.DefaultChallengeScheme = McpAuthenticationDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    builder.Configuration.Bind("Authentication", options);
})
.AddMcp(options =>
{
    options.ResourceMetadata = new ModelContextProtocol.Authentication.ProtectedResourceMetadata
    {
        Resource = new Uri(builder.Configuration["Service:Address"]!),
        AuthorizationServers = [
            new Uri(builder.Configuration["Authentication:Authority"]!)
        ],
        ScopesSupported = ["mcp"]
    };
});

builder.Services.AddAuthorization();

builder.Services
    .AddMcpServer()
    .WithTools<UserTools>()
    .WithHttpTransport();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.UseAuthentication();
app.UseAuthorization();

app.MapMcp("mcp").RequireAuthorization();

app.Run();
