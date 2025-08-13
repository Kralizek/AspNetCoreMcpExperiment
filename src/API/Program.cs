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
        Resource = new Uri(""),
        AuthorizationServers = [
            new Uri("")
        ]
    };
});

builder.Services
    .AddMcpServer(options => { })
    .WithHttpTransport(options => { });

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapMcp("mcp");

app.Run();
